# Migration status

## Source inventory inspected
- Repository: `andresok130211-blip/Pilot-simulator-`
- Branch: `main`
- Inspected commit: `dcebd95f3a62aca86c7bbaea6c3d8757297cd350`
- Complete tree listing: 1,084 entries (1,001 files and 83 directories).
- Approximate tracked content: 309,766,095 bytes.
- Inventory includes 115 GDScript files, 273 Godot shader files, 40 GLB models, 82 PNGs, 103 JPGs, 13 WAV files, plus other data and web/app code.

## Completed in the Unity destination
- [x] Created a separate Unity repository and added package manifest/runtime bootstrap.
- [x] Added aircraft metadata and flight-session scaffolding.
- [x] Preserved all 115 original GDScript files as reference source.
- [x] Preserved all 82 airport OSM layout datasets.
- [x] Preserved airport profile, layout and marking profile data.
- [x] Preserved OSM airport data license/attribution, cockpit and ground-service asset documentation, original main scene reference, and shader-pack documentation.
- [x] Added Unity-side `AirportLayoutDefinition` ScriptableObject schema, including runway dimensions, surfaces, thresholds and headings.
- [x] Added `AirportGeometryRenderer` for visual-only runway bands, taxiway/taxilane/parking paths and apron/terminal/hangar outlines. It does not create colliders or alter flight physics, damage or destruction.
- [x] Added `Assets/Editor/AirportLayoutSourceImporter.cs`: an editor-only literal-data parser that reads the preserved 82 OSM layout files plus the runway table and creates Unity ScriptableObject assets. It never executes GDScript.
- [x] Added automatic geographic bounding-box origin calculation so longitude/latitude are projected around the airport rather than treated as metres.
- [x] Transferred two small aircraft thumbnail PNG files; destination blob hashes match source hashes.
- [x] Transferred and hash-verified seven original GLB models in `Assets/Models/Aircraft/`: B737, B787, A320, A350, A380, EVTOL and drone.
- [x] Added Unity glTFast 6.21.0 to `Packages/manifest.json` so Unity can import GLB/glTF assets.

## Remaining work
- [x] Preserved all 273 original Godot shader and shader-include source files in the reference archive; every source/destination Git blob SHA was compared and all 273 match exactly. These remain Godot-language references, not Unity-native shaders.
- [ ] Transfer the remaining 33 of 40 inventoried GLB models, including large cockpit assets, plus the remaining textures, audio and video. A 3.3 MB CRJ200 transfer attempt was interrupted by an HTTP/2 connection error and the file was confirmed absent from the destination; smaller GLBs transferred successfully.
- [ ] Recreate selected Godot shader effects as Unity ShaderLab shaders or Shader Graph assets; archived Godot shaders do not compile directly in Unity.
- [ ] Run the new airport importer in Unity Editor and verify its report across all 82 airport files; this environment has not run Unity Editor.
- [ ] Assign generated airport assets to a test scene and visually validate runway/taxiway alignment, scale and origin.
- [ ] Add detailed runway markings, pavement meshes/materials, terrain elevation, airport building meshes and complete airport scenes.
- [ ] Recreate remaining scenes and gameplay systems in C# and validate on Android.

## Transfer limitations and safeguards
The GitHub integration supports UTF-8 source files and base64 Git blobs. Two small PNGs transferred byte-identically, but large-file transfer limits are not yet validated. This is **not** a complete repository copy and the Unity project is not yet a playable port.
The source Godot repository remains untouched. Signing keystores, credentials, secrets and export configuration are not copied. The preserved Godot scripts are reference-only and do not execute in Unity.
No APK build or release is to be started without the user's explicit `заливай` approval.
