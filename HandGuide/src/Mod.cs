using BepInEx.Configuration;
using HalfGripTools;
using HarmonyLib;
using UnityEngine;

namespace HalfGripHandGuide
{
	/// <summary>Registers the guide once so its toggle carries across race scenes.</summary>
	public sealed class Mod : HalfGripMod
	{
		private static HandGuideOverlay overlay;

		public override void Load(ModContext ctx)
		{
			var mode = ctx.Config.Bind("Display", "Mode", GuideMode.Crosshair,
				"Use Crosshair, Ticks, or Off. Off starts hidden and the toggle brings back Crosshair.");
			MigrateMode(ctx.Config, mode);
			var color = ctx.Config.Bind("Display", "Color", "#BDEBFF",
				"Guide color in #RRGGBB format.");
			var opacity = ctx.Config.Bind("Display", "Opacity", 0.65f,
				new ConfigDescription("Guide opacity from 0 (invisible) to 1 (opaque).",
					new AcceptableValueRange<float>(0f, 1f)));
			var toggle = ctx.Keys.Add(KeyCode.H, "Toggle hand guide", Controls.Section.Hand);
			if (toggle == null)
			{
				ctx.Log.LogWarning("Hand Guide could not register H. Another mod may already use it.");
			}

			var root = new GameObject("Half Grip Hand Guide", typeof(RectTransform));
			Object.DontDestroyOnLoad(root);
			overlay = root.AddComponent<HandGuideOverlay>();
			overlay.Initialize(mode, color, opacity, toggle);
			ctx.PatchAll();
		}

		public override void Unload()
		{
			if (overlay != null)
			{
				overlay.gameObject.SetActive(false);
				Object.Destroy(overlay.gameObject);
				overlay = null;
			}
		}

		private static void MigrateMode(ConfigFile config, ConfigEntry<GuideMode> mode)
		{
			var version = config.Bind("Debug", "ConfigVersion", 0,
				"Internal version for updating defaults in existing configs.");
			if (version.Value < 1)
			{
				// BepInEx saves the old default as Ticks, even if the player never edited the file.
				if (mode.Value == GuideMode.Ticks)
				{
					mode.Value = GuideMode.Crosshair;
				}
				version.Value = 1;
			}
		}

		[HarmonyPatch(typeof(Grabber), "LateUpdate")]
		private static class GrabberLateUpdate
		{
			private static void Postfix(Grabber __instance)
			{
				if (overlay != null)
				{
					overlay.Sample(__instance);
				}
			}
		}
	}

	internal enum GuideMode
	{
		Off,
		Ticks,
		Crosshair
	}
}
