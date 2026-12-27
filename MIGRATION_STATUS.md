# Migration status

## Source inventory inspected
- Repository: `andresok130211-blip/Pilot-simulator-`
- Branch: `main`
- Inspected commit: `dcebd95f3a62aca86c7bbaea6c3d8757297cd350`
- Complete tree listing: 1,084 entries (1,001 files and 83 directories).
- Approximate tracked content: 309,766,095 bytes.
- Inventory by extension includes 115 GDScript files, 272 Godot shaders, 40 GLB models, 82 PNGs, 103 JPGs, 13 WAV files, plus web/app code and data.

## Completed in this destination
- [x] Initialized the separate Unity repository.
- [x] Added Unity package manifest and runtime bootstrap.
- [x] Added aircraft metadata ScriptableObject model.
- [x] Added high-level flight session/phase state model.
- [x] Copied these five original Godot files byte-for-byte into `OriginalGodotReference/`: `project.godot`, `main.gd`, `buildings.gd`, `cockpit.gd`, `world.gd`.
- [x] Verified the destination tree after the commits.

## Still incomplete
- [ ] Transfer remaining original source files and data.
- [ ] Transfer binary assets (GLB, PNG, JPG, WAV, OGV and other resources).
- [ ] Verify all copied file hashes and counts against the source inventory.
- [ ] Import compatible assets into Unity and reimplement scenes/systems in C#.
- [ ] Validate Android performance and packaging.

## Transfer limitations and safeguards
The GitHub integration can read UTF-8 repository files and Git metadata, but cannot download binary repository archives. A direct cross-repository commit reference failed because the destination does not contain the source Git objects. Therefore this is **not** a complete repository copy yet.

The source repository remains untouched. Signing keystores, credentials, and other secrets must not be copied. The original Godot scripts in `OriginalGodotReference/` are reference-only and are not executable Unity code.

No APK build or release is to be started without the user's explicit `заливай` approval.
