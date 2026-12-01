using BepInEx.Configuration;
using HalfGripTools;
using HarmonyLib;
using UnityEngine;

namespace HalfGripHandGuide
{
    public sealed class Mod : HalfGripMod
    {
        private static HandGuideOverlay overlay;

        public override void Load(ModContext ctx)
        {
            var mode = ctx.Config.Bind("Display", "Mode", GuideMode.Ticks,
                "Use Ticks, Crosshair, or Off. Off starts hidden and the toggle brings back Ticks.");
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

            var root = new GameObject("Half Grip Hand Guide");
            Object.DontDestroyOnLoad(root);
            overlay = root.AddComponent<HandGuideOverlay>();
            overlay.Initialize(mode, color, opacity, toggle);
            ctx.PatchAll();
        }

        public override void Unload()
        {
            if (overlay != null)
            {
                overlay.enabled = false;
                Object.Destroy(overlay.gameObject);
                overlay = null;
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
