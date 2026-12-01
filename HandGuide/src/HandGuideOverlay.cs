using BepInEx.Configuration;
using HalfGripTools;
using UnityEngine;
using UnityEngine.UI;

namespace HalfGripHandGuide
{
	/// <summary>Draws the guide at the rendered hand pose, including when it snaps to a cockpit control.</summary>
	internal sealed class HandGuideOverlay : MonoBehaviour
	{
		private readonly RawImage[] lines = new RawImage[4];
		private ConfigEntry<GuideMode> mode;
		private ConfigEntry<string> color;
		private ConfigEntry<float> opacity;
		private ModContext context;
		private ModKey toggle;
		private Canvas canvas;
		private bool visible;
		private Grabber trackedHand;
		private int sampleFrame = -2;
		private string colorText;
		private Color tint;

		internal void Initialize(ConfigEntry<GuideMode> mode, ConfigEntry<string> color,
			ConfigEntry<float> opacity, ModContext context)
		{
			this.mode = mode;
			this.color = color;
			this.opacity = opacity;
			this.context = context;
			visible = mode.Value != GuideMode.Off;

			// A render-only canvas keeps the guide out of Unity's immediate-mode input path.
			// There is no GraphicRaycaster and none of the graphics can receive pointer events.
			canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 40;
			canvas.pixelPerfect = true;
			canvas.enabled = false;
			var topLeft = new Vector2(0f, 1f);
			for (int index = 0; index < lines.Length; index++)
			{
				var line = new GameObject("Guide line", typeof(RectTransform)).AddComponent<RawImage>();
				line.raycastTarget = false;
				var rect = line.rectTransform;
				rect.SetParent(canvas.transform, false);
				rect.anchorMin = rect.anchorMax = rect.pivot = topLeft;
				lines[index] = line;
			}
			mode.SettingChanged += OnModeChanged;
		}

		// HalfGripTools loads all mods synchronously before Unity calls Start. Multiplayer
		// needs to register H first or its chat falls back to reading raw H forever.
		private void Start()
		{
			foreach (var key in new[] { KeyCode.H, KeyCode.U, KeyCode.B, KeyCode.F7 })
			{
				var physical = Controls.Physical(key);
				if (System.Array.Exists(ModKeys.Rows(), row =>
					row.key == key || Controls.Physical(row.key) == physical))
				{
					continue;
				}
				toggle = context.Keys.Add(key, "Toggle hand guide", Controls.Section.Hand);
				if (toggle != null)
				{
					return;
				}
			}
			context.Log.LogWarning("Hand Guide could not find a free toggle key.");
		}

		private void OnModeChanged(object sender, System.EventArgs args)
		{
			visible = mode.Value != GuideMode.Off;
		}

		private void Update()
		{
			// LateUpdate is skipped if the cockpit disappears or the grabber is disabled.
			if (canvas.enabled && (!trackedHand || !trackedHand.isActiveAndEnabled || GameInput.Muted ||
				!Application.isFocused || sampleFrame < Time.frameCount - 1))
			{
				canvas.enabled = false;
			}
		}

		internal void Sample(Grabber hand)
		{
			int frame = Time.frameCount;
			if (sampleFrame == frame || GameInput.Muted || !Application.isFocused)
			{
				return;
			}
			if (!TryGetPosition(hand, out var position))
			{
				if (trackedHand == hand)
				{
					canvas.enabled = false;
				}
				return;
			}

			trackedHand = hand;
			sampleFrame = frame;
			if (toggle != null && toggle.Down)
			{
				visible = !visible;
			}

			float alpha = opacity.Value;
			canvas.enabled = visible && alpha > 0f;
			if (canvas.enabled)
			{
				DrawGuide(position, alpha);
			}
		}

		private static bool TryGetPosition(Grabber hand, out Vector2 position)
		{
			position = default;
			var camera = hand.viewCamera;
			if (!hand.isActiveAndEnabled || !camera || !camera.isActiveAndEnabled)
			{
				return false;
			}

			// The game hides the hand in some views and while holding certain controls.
			var pose = VisiblePose(hand.idleSprite) ?? VisiblePose(hand.interactibleSprite) ??
				VisiblePose(hand.idleInteractibleSprite) ?? VisiblePose(hand.idleHeldSprite) ??
				VisiblePose(hand.interactibleHeldSprite);
			if (pose == null && hand.handIndicator && hand.handIndicator.gameObject.activeInHierarchy)
			{
				pose = hand.handIndicator;
			}
			if (pose == null)
			{
				return false;
			}

			Vector3 point = camera.WorldToScreenPoint(pose.position);
			if (!(point.z > 0f) || float.IsNaN(point.x) || float.IsNaN(point.y) ||
				float.IsInfinity(point.x) || float.IsInfinity(point.y))
			{
				return false;
			}

			// The guide measures rectangles down from the top-left canvas anchor.
			position = new Vector2(point.x, Screen.height - point.y);
			return true;
		}

		private static Transform VisiblePose(SpriteRenderer sprite)
		{
			return sprite && sprite.enabled && sprite.gameObject.activeInHierarchy ? sprite.transform : null;
		}

		private void DrawGuide(Vector2 position, float alpha)
		{
			if (colorText != color.Value || tint.a == 0f)
			{
				colorText = color.Value;
				tint = ColorUtility.TryParseHtmlString(colorText, out var parsed)
					? parsed
					: new Color32(189, 235, 255, 255);
			}
			tint.a = alpha;

			float w = Screen.width;
			float h = Screen.height;
			float scale = Mathf.Clamp(h / 1080f, 0.5f, 3f);
			float thickness = Mathf.Max(1f, Mathf.Round(3f * scale));
			float half = thickness * 0.5f;
			float x = Mathf.Clamp(position.x, half, w - half);
			float y = Mathf.Clamp(position.y, half, h - half);
			if (mode.Value == GuideMode.Ticks)
			{
				float tick = 22f * scale;
				Place(0, x - half, 0f, thickness, tick);
				Place(1, x - half, h - tick, thickness, tick);
				Place(2, 0f, y - half, tick, thickness);
				Place(3, w - tick, y - half, tick, thickness);
				return;
			}

			float gap = 20f * scale;
			float right = Mathf.Min(w, x + gap);
			float bottom = Mathf.Min(h, y + gap);
			Place(0, x - half, 0f, thickness, Mathf.Max(0f, y - gap));
			Place(1, x - half, bottom, thickness, h - bottom);
			Place(2, 0f, y - half, Mathf.Max(0f, x - gap), thickness);
			Place(3, right, y - half, w - right, thickness);
		}

		private void Place(int index, float x, float y, float width, float height)
		{
			var line = lines[index];
			line.color = tint;
			var rect = line.rectTransform;
			rect.anchoredPosition = new Vector2(x, -y);
			rect.sizeDelta = new Vector2(width, height);
		}

		private void OnDestroy()
		{
			if (mode != null)
			{
				mode.SettingChanged -= OnModeChanged;
			}
		}
	}
}
