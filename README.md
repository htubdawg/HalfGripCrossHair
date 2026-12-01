# Hand Guide for Half Grip

**Version 0.1.3** · for Half Grip Demo 0.419 · needs [HalfGripTools](https://github.com/4l3x4nd3r0/HalfGripTools) 1.0.6 or newer

Hand Guide helps you find the cockpit hand while watching the road. The crosshair follows the hand as it moves, hovers, and grabs, with a gap around the hand. Choose Ticks for four short marks at the edges of the screen.

![Hand Guide icon](HandGuide/icon.png)

## Controls

Press **H** to hide or show the guide. With Multiplayer installed, **H** opens chat and **U** toggles the guide by default. If U is also taken, the guide tries **B** and then **F7**. Rebind **Toggle hand guide** under **Settings → Controls → Hand**.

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
| `Display.Mode` | `Crosshair` | Use `Crosshair` or `Ticks`. `Off` starts hidden and the toggle brings back the crosshair. |
| `Display.Color` | `#BDEBFF` | Guide color in hex RGB. |
| `Display.Opacity` | `0.65` | Opacity from 0 to 1. |

On the first launch after upgrading to 0.1.2, an existing `Ticks` setting moves to `Crosshair`. To keep using edge ticks, set `Display.Mode` to `Ticks` after that launch.
