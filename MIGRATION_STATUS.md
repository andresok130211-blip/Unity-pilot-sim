# Migration status

## Source inventory inspected

- Source repository: `andresok130211-blip/Pilot-simulator-`, branch `main`.
- Inspected source commit: `dcebd95f3a62aca86c7bbaea6c3d8757297cd350`.
- Complete source tree: 1,084 entries (1,001 files and 83 directories), approximately 309.8 MB.
- Inventory: 115 GDScript files, 273 Godot shader files, 40 GLB models, 82 PNGs, 103 JPGs, 13 WAV files, airport data and other content.

## Completed in the Unity destination

- [x] Created a separate Unity repository with a package manifest, runtime bootstrap, aircraft metadata and flight-session scaffolding.
- [x] Added `AircraftCatalog`, a ScriptableObject-based aircraft registry with case-insensitive ID lookup and duplicate-ID validation for hangar/selection UI.
- [x] Added `AircraftHangarPreview`, a Unity-native visual aircraft selector/preview with slow automatic rotation, ID-based lookup and no flight-physics behavior.
- [x] Added `AircraftCatalogBuilder` at `Tools → Pilot Simulator → Build Aircraft Catalog`; it creates one definition per aircraft ID and keeps exterior and cockpit prefabs in separate fields. This Editor utility is committed but has not been run in Unity Editor.
- [x] Preserved all 115 original GDScript source files as reference-only material. Unity does not execute these files.
- [x] Preserved all 82 airport OSM layout datasets and the airport profile/layout/marking source data.
- [x] Preserved all 273 original Godot shader and shader-include files. A complete source/destination Git-tree comparison confirmed that all 273 blob hashes match exactly. These remain Godot shader-language references, not Unity-native shaders.
- [x] Preserved the original OSM airport license/attribution notes, airport scene reference, shader documentation, cockpit/ground-service reference notes and original loading video.
- [x] Preserved 8 JSON datasets (7 aviation data tables plus the source pilot-radio catalog); all 8 source/destination Git blob hashes match exactly.
- [x] Added Unity-side airport data structures for taxiways, taxilanes, parking, aprons, terminals, hangars, named points and runway thresholds.
- [x] Added a visual-only airport geometry renderer for runway bands, taxiway/taxilane/parking paths and airport outline geometry. It creates no colliders and does not modify aircraft physics, contact rules, damage or destruction.
- [x] Added `Assets/Editor/AirportLayoutSourceImporter.cs`. It reads literal airport data from the preserved source files and creates Unity ScriptableObject assets. It does not execute GDScript.
- [x] Added a read-only Editor validation command, `Tools → Pilot Simulator → Validate Offline Airport Sources`, to parse all offline layout files and report geometry counts before asset generation. It does not modify assets.
- [x] Added `AirportLayoutDatabase`, a Resources-loadable offline airport index with case-insensitive ICAO lookup. The Editor importer now rebuilds this central database from every successfully imported airport layout.
- [x] Added automatic geographic-origin calculation for airport coordinate projection.
- [x] Transferred 24 of the 40 inventoried GLB models into `Assets/Models/`. Source and destination Git blob hashes were checked for every transferred model.
- [x] Preserved 119 of the 121 curated source PNG/JPG image files in the Unity destination; all 119 have matching source Git blob hashes. Most are under `Assets/Art/`, with a few source-reference/data images kept in their corresponding folders, including the original app icon and Android adaptive icon layers, menu backgrounds, aircraft textures/previews and the complete 20-image A320 cockpit texture set plus additional A380/A388 and fighter-aircraft textures, menu backgrounds and aircraft previews. Source/destination hashes were checked for each transferred image.
- [x] Transferred all 13 original WAV radio/cockpit voice cues into `Assets/Audio/Original/`; all source/destination hashes match.
- [x] Preserved `loading.ogv` in the original-source archive and verified its source/destination hash.
- [x] Added `RadioCueLibrary`, `RadioAudioController` and the Editor command `Tools → Pilot Simulator → Build Radio Cue Library` to assemble the 13 imported WAV files into a Unity ScriptableObject library.
- [x] Added Unity glTFast 6.21.0 so the Editor can import GLB/glTF assets from the project.

## Remaining work

- [ ] Transfer the remaining 16 of 40 GLB models. The latest F-16 transfer attempt again failed at the GitHub HTTP/2 body-read layer before a commit; it was not committed. Continue with smaller/reliable transfer batches or a Git LFS/browser upload route.
- [ ] Transfer the remaining 2 source PNG/JPG image entries (including the identical duplicate A330 preview entries) and non-WAV audio/video resources.
- [ ] Recreate selected Godot shader effects as Unity ShaderLab shaders or Shader Graph assets. The archived Godot shader source files do not compile directly in Unity.
- [ ] Run the airport importer in Unity Editor and verify all 82 layout files; Unity Editor has not been run in this environment.
- [ ] Assign generated airport assets to a test scene and visually validate runway/taxiway alignment, scale and origin.
- [ ] Add detailed runway markings, pavement meshes/materials, terrain elevation, building meshes, navigation/airport lighting and complete airport scenes.
- [ ] Continue converting the remaining gameplay, aircraft, cockpit, ATC, ground-service, camera, menu and loading systems into C# and verify them on Android. `AircraftCatalog` is an initial registry only; no hangar UI or aircraft dynamics have been implemented yet.

## Transfer limitations and safeguards

This is a substantial migration workspace, **not yet a complete playable Unity port**. The 24 GLB models, 115 of 121 images, 13 WAV files, 273 Godot shaders and 8 JSON source datasets listed above have been transferred with their binary/text hashes checked. The original loading video is archived as source media; playback compatibility in Unity has not been tested. Attempts to transfer a 3.3 MB CRJ200 GLB and a 3.15 MB F-16 GLB were interrupted by HTTP/2 connection errors; neither file was committed to the destination. A 2.54 MB Su-57 GLB transferred successfully and its Git blob hash matches the source. The 3.65 MB New Year menu background also hit an HTTP/2 body-read failure and was not committed. A Unity Editor catalog-builder utility was added and corrected to assign cockpit models separately from exterior models, but requires Unity Editor execution. Six source image entries remain (five unique binary files).

The original Godot repository remains untouched. Signing keystores, credentials, secrets and signing/export configuration are not copied. Unity Editor import, C# compilation, scene validation and Android testing have not yet been performed.

Do not start an APK build or release without the user's explicit `заливай` approval.


## Environment migration update

- [x] Added `WeatherLightingController.cs` with time-of-day sun rotation/intensity, ambient light and fog presets (clear, few clouds, overcast, fog, rain, snow, storm).
- [x] Added optional scene hooks for cloud-layer activation and rain/snow ParticleSystems.
- [x] Documented scene setup in `Assets/Scripts/Environment/README.md`.
- [ ] Assign actual scene references, cloud visuals and particle systems in Unity Editor; run visual and Android performance checks. The controller is source code and is not yet wired into a playable scene.
- [ ] Convert the original Godot weather/lighting shaders and verify visual parity.

The weather controller is visual-only and does not change aircraft physics, runway contact, collisions, damage or destruction. No Unity build or APK was started.


## Airport lighting update

- [x] Added `AirportLightingController.cs` with separate assigned Light groups for runway edge, runway centerline, taxiway, approach and apron lighting. It follows the weather/time controller when available, supports a manual time and force-on mode, and updates only when the night/day state changes.
- [x] Corrected `WeatherLightingController` so the selected weather preset's sun-intensity multiplier is actually applied together with the daylight curve, using the Sun's captured starting intensity as its baseline.
- [x] Documented scene setup for both visual controllers.
- [ ] Assign actual airport light objects and environment references in Unity Editor; verify night/day transitions and mobile performance. No scene lights are generated automatically yet.

Both systems are visual-only. Aircraft physics, runway contact, collisions, damage and destruction remain untouched. No build or APK was started.


## Taxiway visual renderer update

- [x] Taxiways and taxilanes now render a broad dark pavement band using source path widths (with a fallback width) plus a separate narrow colored centerline.
- [x] Exposed pavement colors and centerline width as Inspector settings; parking paths remain separate visual lines.
- [ ] Validate scale, overlapping path order and mobile performance in Unity Editor. These are LineRenderer visuals, not pavement meshes or colliders.

No aircraft movement, physics, runway contact, damage or destruction logic was changed. No Unity build or APK was started.


## Apron stand and airport point visuals

- [x] Added stop bars at the end of imported parking lead-in paths.
- [x] Added optional visual markers for gate points, holding points and windsock locations, with Inspector controls for visibility, colors and marker radius.
- [ ] Validate placement and scale against imported airports in Unity Editor. Point labels are used in generated object names, not yet displayed as world-space text.

These additions are visual-only and do not add parking guidance logic, colliders or modify aircraft movement/physics, damage or destruction. No build or APK was started.


## Filled airport surface and building geometry

- [x] Added `AirportPolygonMeshRenderer.cs`: simple apron polygons are triangulated into filled surfaces; terminal and hangar polygons become low-detail extruded meshes using source height or an Inspector fallback.
- [x] Added configurable materials/colors, coordinate origin and scale; invalid or unsupported polygons are skipped with a warning.
- [ ] Attach the new component to a test airport scene, assign the same imported layout used by `AirportGeometryRenderer`, and validate triangulation, winding, height, overlap and mobile performance in Unity Editor.
- [ ] Extend geometry handling only after checking real source polygons; holes and self-intersecting outlines are not supported by this first pass.

The new component is visual-only and creates no colliders. Aircraft physics, runway contact, collisions, damage and destruction were not changed. No Unity build or APK was started.


## Terminal and hangar facade detail

- [x] Added optional facade-window geometry to `AirportPolygonMeshRenderer.cs`, generated as a single lightweight mesh per building footprint.
- [x] Added Inspector controls for window spacing, width, height, vertical spacing, inset, material and color; row/column counts are bounded.
- [ ] Validate outward-facing window normals, placement on concave/irregular footprints, material transparency and mobile performance in Unity Editor.
- [ ] Add airport ground elevation only when a trustworthy elevation source is available; current OSM footprint data does not provide a terrain height field.

Facade details are optional visual geometry. No colliders or aircraft/ground physics, damage or destruction logic were changed. No Unity Editor run, build or APK was started.
