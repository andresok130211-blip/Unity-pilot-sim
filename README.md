# Pilot Simulator — Unity migration

This repository is the separate Unity successor to the original Godot project.

## Source project
- Original repository: https://github.com/andresok130211-blip/Pilot-simulator-
- Source branch inspected: `main`
- Source commit inspected: `dcebd95f3a62aca86c7bbaea6c3d8757297cd350`
- Source tree inspected: 1,084 entries (1,001 files and 83 directories)
- Approximate total tracked file content: 309.8 MB

## Preservation rule
The original Godot repository is the untouched reference. Do not edit, delete, rename, or replace files in it as part of this migration.

## Migration status
The source tree has been inspected, but the complete file transfer has **not** yet been completed. In particular, binary assets (GLB, PNG, audio, archives) must be transferred and verified before this repository can be described as a full copy. The GitHub integration available to this workspace cannot copy cross-repository Git objects directly, and its fetch interface does not download binary archives.

## Planned stages
1. Transfer and verify every source file without modifying the source repository.
2. Keep the original Godot project as a reference snapshot inside this repository.
3. Create a clean Unity project alongside the snapshot.
4. Reuse compatible models, textures, audio, airport data, and other assets.
5. Reimplement Godot scenes and scripts in Unity/C# in staged, testable systems.
6. Validate Android performance and packaging. Do not start an APK build without explicit user approval.

## Important development constraints
- Preserve the existing flight-simulator feature set as the migration target.
- Do not silently omit assets or claim an incomplete transfer is complete.
- Do not run or publish APK builds until explicitly authorized.

## Unity Editor utilities

After opening the project in a compatible Unity Editor and allowing GLB imports to finish:

- Use **Tools → Pilot Simulator → Build Aircraft Catalog** to generate aircraft metadata assets from GLB models Unity exposes as GameObjects.
- The catalog builder assigns exterior and cockpit models independently. It deliberately leaves aircraft dimensions and performance values unset until those values are verified.
- Use **Tools → Pilot Simulator → Validate Offline Airport Sources** to check preserved airport-layout inputs before importing them.
- Use **Tools → Pilot Simulator → Build Radio Cue Library** to assemble the preserved WAV cues into a Unity audio catalog.

These are Editor utilities and have not yet been executed or validated in Unity Editor in this workspace. Their presence does not mean the game is already playable.
