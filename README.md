# Hand Guide for Half Grip

**Version 0.1.1** · for Half Grip Demo 0.419 · needs [HalfGripTools](https://github.com/4l3x4nd3r0/HalfGripTools) 1.0.6 or newer

Hand Guide helps you find the cockpit hand while watching the road. Four short ticks at the edges of the screen follow the hand as it moves, hovers, and grabs. A brief ring marks it when it moves after a pause. Crosshair mode draws lines toward the edges with a gap around the hand.

![Hand Guide icon](HandGuide/icon.png)

## Controls

Press **H** to hide or show the guide for the current session. Rebind **Toggle hand guide** under **Settings → Controls → Hand**.

## Install

### Easy way: the HalfGripMods installer

1. Download `HalfGrip-Mods-Installer.exe` from the [HalfGripMods releases](https://github.com/4l3x4nd3r0/HalfGripMods/releases).
2. Close Half Grip and run the installer. Install **BepInEx** and **HalfGripTools** if needed.
3. Click **+ ADD**, paste `https://github.com/htubdawg/HalfGripCrossHair/tree/main/HandGuide`, then click **INSTALL** on the Hand Guide card.
4. Start the game through Steam. Use **CHECK NOW** in the installer to look for updates.

### By hand

Install BepInEx 5 and [HalfGripTools 1.0.6 or newer](https://github.com/4l3x4nd3r0/HalfGripTools/releases). Copy the `HandGuide` folder into `<game>\BepInEx\HalfGripMods\` so its manifest is at `<game>\BepInEx\HalfGripMods\HandGuide\mod.json`.

## Settings

Edit `BepInEx\config\halfgrip.handguide.cfg` after the first launch.

| Setting | Default | What it does |
|---|---|---|
| `Display.Mode` | `Ticks` | Use `Ticks` or `Crosshair`. `Off` starts hidden and **H** brings back the ticks. |
| `Display.Color` | `#BDEBFF` | Guide color in hex RGB. |
| `Display.Opacity` | `0.65` | Opacity from 0 to 1. |
