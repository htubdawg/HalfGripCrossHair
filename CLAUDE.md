# HalfGripCrossHair

Hand Guide adds a local screen overlay for the cockpit hand. HalfGripTools compiles the source in `HandGuide/src/` at game startup. The installable folder is `HandGuide/`. The active mod ID is `handguide` and determines the config filename.

## Source

- `HandGuide/src/Mod.cs` binds the display settings, registers H in the game's Hand controls, and manages the overlay and its Harmony patch.
- `HandGuide/src/HandGuideOverlay.cs` samples the visible hand pose after `Grabber.LateUpdate`, projects it through the cockpit camera, and draws the guide. Sampling the visible pose follows the hand when it snaps to an object.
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

The check uses the game and BepInEx assemblies from the private HalfGripRefs repository. The public source repo ships only the mod files. For an in-game check, test both modes, H and a rebound key, hovering and gripping, pausing, and returning to a new race.

## Status

- **0.1.1** targets Half Grip 0.419 and HalfGripTools 1.0.6. Adds installer metadata, the mod icon, a compile check, and release packaging. The display settings and default H binding carry over from 0.1.0.
- Compile and package checks passed locally. In-game rendering and rebinding still need a playtest.
