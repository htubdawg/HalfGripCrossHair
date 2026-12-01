# HalfGripCrossHair

Hand Guide adds a local screen overlay for the cockpit hand. HalfGripTools compiles the source in `HandGuide/src/` at game startup. The installable folder is `HandGuide/`. The active mod ID is `handguide` and determines the config filename.

## Source

- `HandGuide/src/Mod.cs` binds the display settings, and manages the overlay and its Harmony patch.
- `HandGuide/src/HandGuideOverlay.cs` samples the visible hand pose after `Grabber.LateUpdate`, projects it through the cockpit camera, and draws four lines on a screen-space canvas with pointer hits disabled. Sampling the visible pose follows the hand when it snaps to an object.
- `HandGuide/mod.json` records compatibility and the current version. `HandGuide/icon.png` is the mod manager and installer icon.

## Changes and releases

- Use C# 10, netstandard2.1, tabs, and comments that explain why game hooks or timing decisions are needed.
- Preserve the mod ID and config keys for existing installs. If changing a saved default, account for the value BepInEx already stored.
- Check compatibility against the current Half Grip references and released HalfGripTools. Bump the manifest version for release changes and keep the README header and install instructions in step.
- Update Status in the same commit, push a branch, and open a pull request. After review, run the manual **Release** workflow on `main` to publish the versioned `HandGuide` ZIP. To include Hand Guide in jMods, add its source repo to the collection’s sync workflow after the first published release.

## Checking changes

Build HalfGripTools for the current game references, then run:

```bash
bash tools/check.sh /path/to/HalfGripRefs/game /path/to/HalfGripTools.dll
```

The check uses the game and BepInEx assemblies from the private HalfGripRefs repository. The public source repo ships only the mod files. For an in-game check, test both modes, H and a rebound key, hovering and gripping, pausing, and returning to a new race. Keep moving the hand while toggling the guide in each direction and check that it keeps tracking without opening the pause menu.

## Status

- **0.1.3** registers the toggle in the overlay’s Start after all mods load. Multiplayer registers H for chat during Load and reads raw H if registration fails. Chat mutes GameInput until closed. Hand Guide now checks logical and physical bindings before choosing H, U, B, or F7. Test pressing the guide key while moving in a multiplayer race and opening and closing chat separately.
- **0.1.2** targets Half Grip 0.419 and HalfGripTools 1.0.6. Removes the hand ring and makes Crosshair the default. `Debug.ConfigVersion` moves the old saved `Ticks` value to `Crosshair` once and keeps `Off`.
- The owner reported that toggling froze the cursor until opening and closing the Esc menu. The game's pause controller relocks the hardware cursor on resume. The guide now uses a render-only canvas in place of its IMGUI draw callback. Its hotkey polls the game binding and flips the guide's visibility.
- The compile, release ZIP, and BepInEx migration checks passed locally. The migration check covers a fresh config, old display values, and selecting Ticks again after upgrading. The Windows cursor-lock behavior, in-game rendering, and rebinding still need a playtest.
