using BepInEx.Configuration;
using HalfGripTools;
using UnityEngine;

namespace HalfGripHandGuide
{
    internal sealed class HandGuideOverlay : MonoBehaviour
    {
        private const float StillSeconds = 0.45f;
        private const float PulseSeconds = 0.45f;

        private ConfigEntry<GuideMode> mode;
        private ConfigEntry<string> color;
        private ConfigEntry<float> opacity;
        private ModKey toggle;
        private bool visible;
        private Grabber trackedHand;
        private int sampleFrame = -2;
        private Vector2 position;
        private Vector2 movementOrigin;
        private Vector2Int screenSize;
        private float lastMovement;
        private float pulseUntil;
        private string colorText;
        private Color tint;
        private Texture2D ring;

        internal void Initialize(ConfigEntry<GuideMode> mode, ConfigEntry<string> color,
            ConfigEntry<float> opacity, ModKey toggle)
        {
            this.mode = mode;
            this.color = color;
            this.opacity = opacity;
            this.toggle = toggle;
            visible = mode.Value != GuideMode.Off;
            mode.SettingChanged += OnModeChanged;
        }

        private void OnModeChanged(object sender, System.EventArgs args)
        {
            visible = mode.Value != GuideMode.Off;
            pulseUntil = 0f;
        }

        internal void Sample(Grabber hand)
        {
            int frame = Time.frameCount;
            if (sampleFrame == frame || GameInput.Muted || !Application.isFocused ||
                !TryGetPosition(hand, out var screenPosition))
            {
                return;
            }

            var size = new Vector2Int(Screen.width, Screen.height);
            float now = Time.unscaledTime;
            if (trackedHand != hand || sampleFrame != frame - 1 || screenSize != size)
            {
                movementOrigin = screenPosition;
                lastMovement = now;
                pulseUntil = 0f;
            }
            trackedHand = hand;
            sampleFrame = frame;
            screenSize = size;
            position = screenPosition;

            if (toggle != null && toggle.Down)
            {
                visible = !visible;
                pulseUntil = visible ? now + PulseSeconds : 0f;
            }

            float threshold = 5f * Scale;
            if ((position - movementOrigin).sqrMagnitude >= threshold * threshold)
            {
                if (visible && now - lastMovement >= StillSeconds)
                {
                    pulseUntil = now + PulseSeconds;
                }
                movementOrigin = position;
                lastMovement = now;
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

            // Unity screen coordinates start at the bottom. IMGUI starts at the top.
            position = new Vector2(point.x, Screen.height - point.y);
            return true;
        }

        private static Transform VisiblePose(SpriteRenderer sprite)
        {
            return sprite && sprite.enabled && sprite.gameObject.activeInHierarchy ? sprite.transform : null;
        }

        private float Scale => Mathf.Clamp(screenSize.y / 1080f, 0.5f, 3f);

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !visible || sampleFrame != Time.frameCount ||
                GameInput.Muted || !trackedHand || !trackedHand.isActiveAndEnabled)
            {
                return;
            }

            float alpha = opacity.Value;
            if (!(alpha > 0f))
            {
                return;
            }
            if (tint.a == 0f || colorText != color.Value)
            {
                colorText = color.Value;
                tint = ColorUtility.TryParseHtmlString(colorText, out var parsed)
                    ? parsed
                    : new Color32(189, 235, 255, 255);
                tint.a = 1f;
            }

            Color previous = GUI.color;
            GUI.color = new Color(tint.r, tint.g, tint.b, alpha);
            try
            {
                DrawGuide();
                float remaining = pulseUntil - Time.unscaledTime;
                if (remaining > 0f && position.x >= 0f && position.x <= screenSize.x &&
                    position.y >= 0f && position.y <= screenSize.y)
                {
                    float progress = 1f - Mathf.Clamp01(remaining / PulseSeconds);
                    float radius = Mathf.Lerp(23f, 34f, progress) * Scale;
                    GUI.color = new Color(tint.r, tint.g, tint.b, alpha * (1f - progress));
                    if (!ring)
                    {
                        ring = MakeRing();
                    }
                    GUI.DrawTexture(new Rect(position.x - radius, position.y - radius,
                        radius * 2f, radius * 2f), ring);
                }
            }
            finally
            {
                GUI.color = previous;
            }
        }

        private void DrawGuide()
        {
            float w = screenSize.x;
            float h = screenSize.y;
            float thickness = Mathf.Max(1f, Mathf.Round(3f * Scale));
            float half = thickness * 0.5f;
            float x = Mathf.Clamp(position.x, half, w - half);
            float y = Mathf.Clamp(position.y, half, h - half);
            if (mode.Value == GuideMode.Crosshair)
            {
                float gap = 20f * Scale;
                float right = Mathf.Min(w, x + gap);
                float bottom = Mathf.Min(h, y + gap);
                Fill(0f, y - half, Mathf.Max(0f, x - gap), thickness);
                Fill(right, y - half, w - right, thickness);
                Fill(x - half, 0f, thickness, Mathf.Max(0f, y - gap));
                Fill(x - half, bottom, thickness, h - bottom);
                return;
            }

            float tick = 22f * Scale;
            Fill(x - half, 0f, thickness, tick);
            Fill(x - half, h - tick, thickness, tick);
            Fill(0f, y - half, tick, thickness);
            Fill(w - tick, y - half, tick, thickness);
        }

        private static void Fill(float x, float y, float width, float height)
        {
            if (width > 0f && height > 0f)
            {
                GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
            }
        }

        private static Texture2D MakeRing()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "Hand guide ring";
            texture.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - size * 0.5f;
                    float dy = y + 0.5f - size * 0.5f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    byte alpha = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(2.5f - Mathf.Abs(distance - 60f)));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private void OnDestroy()
        {
            if (mode != null)
            {
                mode.SettingChanged -= OnModeChanged;
            }
            if (ring)
            {
                Destroy(ring);
            }
        }
    }
}
