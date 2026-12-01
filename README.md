# HalfGripCrossHair
Hand Guide helps you keep track of the cockpit hand while watching the road. Edge ticks follow the hand by default. A brief ring appears when the hand starts moving after a pause. Crosshair mode draws lines from the hand toward the screen edges.

## Install

1. Install [HalfGripTools 1.0.6](https://github.com/4l3x4nd3r0/HalfGripTools/releases/tag/v1.0.6).
2. Copy the `HandGuide` folder into the game's `BepInEx/HalfGripMods/` folder and launch Half Grip.

Press **H** to toggle the guide. Rebind **Toggle hand guide** under **Settings → Controls → Hand**.

The mod creates `BepInEx/config/halfgrip.handguide.cfg` on first launch. Under `[Display]`, set `Mode` to `Ticks`, `Crosshair`, or `Off`. `Color` takes a hex RGB value such as `#BDEBFF`, and `Opacity` ranges from 0 to 1.
