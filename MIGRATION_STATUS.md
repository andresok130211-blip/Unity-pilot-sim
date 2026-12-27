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
- [x] Copied these five original Godot files into `OriginalGodotReference/`: `project.godot`, `main.gd`, `buildings.gd`, `cockpit.gd`, `world.gd`.
- [x] Copied `godot/airport_profiles.gd` as a reference source file.
- [x] Copied 35 of 82 original airport layout GDScript files into `OriginalGodotReference/godot/airport_osm_layouts/` (including MAD, SVO, LHR, JFK, AMS and other airport datasets).
- [x] Transferred two small original aircraft thumbnail PNG files through base64 Git blobs; their destination blob hashes match the source hashes.
- [x] Verified the destination Git tree after the latest transfer.

## Still incomplete
- [ ] Transfer the remaining original source files, airport layouts, data and binary assets.
- [ ] Verify all copied file hashes and counts against the source inventory.
- [ ] Import compatible assets into Unity and reimplement scenes/systems in C#.
- [ ] Validate Android performance and packaging.

## Transfer limitations and safeguards
The GitHub integration supports UTF-8 files and base64 Git blobs. Small binary files can therefore be transferred without changing their bytes; the size limits for large GLB models, textures and archives have not yet been validated. This is **not** a complete repository copy yet.
The source repository remains untouched. Signing keystores, credentials, and other secrets must not be copied. Original Godot scripts in `OriginalGodotReference/` are reference-only and are not executable Unity code.
No APK build or release is to be started without the user's explicit `заливай` approval.
