# Airport data migration

The original Godot project contains offline airport geometry under
`OriginalGodotReference/godot/airport_osm_layouts/`. The 82 source files are
preserved unchanged as reference data. The importer reads their literal data
only; it never executes GDScript.

## Unity-side schema and renderer

`AirportLayoutDefinition.cs` is the Unity ScriptableObject schema. It keeps
geographic coordinates and supports:

- taxiways and taxilanes, including source widths and surface labels;
- apron, terminal and hangar outlines;
- parking paths;
- named gates, holding points and windsocks;
- runway designations, dimensions, surfaces, both thresholds and headings;
- source timestamps and a calculated default projection origin.

`AirportGeometryRenderer.cs` draws visual-only runway bands, paths and
polygon outlines. Longitude/latitude are projected to local metres around the
generated airport origin. This renderer does not create colliders and does not
change aircraft movement, flight physics, contact rules, damage or destruction.

## Importing and validating the offline datasets

The editor utility is in `Assets/Editor/AirportLayoutSourceImporter.cs`.

1. Open the Unity project with the preserved `OriginalGodotReference` folder
   still located at the repository root.
2. Run **Tools → Pilot Simulator → Validate Offline Airport Sources**. This
   read-only check parses all source layout files, reports valid/failed files
   and geometry counts, and does not create or modify assets.
3. If validation succeeds, run **Tools → Pilot Simulator → Import Offline
   Airport Layouts**. This generates the ScriptableObject assets and the
   offline airport database.
4. Generated ScriptableObject assets are written to
   `Assets/Resources/Airports/Generated/`. The Console reports totals and any
   airport files that could not be imported.
5. Assign a generated asset to an `AirportGeometryRenderer` in a test scene
   and inspect the result before integrating it into a playable airport.

The source parser accepts only literal dictionaries, arrays, strings, numbers,
booleans and null values. It does not interpret or execute GDScript.

## Data and visual limitations

The OSM layout files store coordinate pairs as
`[longitude, latitude]`; the OurAirports runway table stores threshold fields
in its documented `latitude, longitude, heading` order. The importer converts
both to the Unity `GeoCoordinate(longitude, latitude)` representation.

Runways are currently drawn as broad visual bands from threshold to threshold.
Detailed runway markings, pavement meshes/materials, terrain elevation,
navigation lights, building meshes, and complete airport scenes are separate
follow-up work. Importing the data does not by itself make a playable airport.

Preserve OpenStreetMap attribution and license terms from
`OriginalGodotReference/godot/OSM_AIRPORT_DATA_LICENSE.md`. Runway records are
retained as visual source data from the OurAirports public-domain export.

No colliders, aircraft physics, damage or destruction logic are touched by this
airport data migration.


## Initial runway surface markings

The visual-only `AirportGeometryRenderer` now optionally draws threshold bars, a dashed runway centerline and paired aiming-point bars from each runway's two imported threshold coordinates. Markings are generated as child LineRenderers and can be adjusted or disabled in the Inspector. They are a first-pass generic visual treatment, not a certified marking-layout renderer: runway-specific threshold numbers, touchdown-zone bars, displaced-threshold arrows and precise airport-specific marking patterns are not yet generated. No colliders or flight/ground physics are added or changed.


## Taxiway pavement and centerline pass

Taxiways and taxilanes now render as two visual layers: a broad dark pavement band using the source path width (with a conservative fallback when width is missing), plus a narrow colored centerline. Pavement and centerline colors/centerline width are Inspector-adjustable. Parking paths remain separate thin reference lines. These are lightweight LineRenderer visuals, not physically accurate pavement meshes or collision surfaces; confirm scale, overlap order and mobile performance in Unity Editor before scene use.


## Apron stands and airport point markers

Parking lead-in paths now receive a transverse stop bar at their final point. Imported gate points render as cyan ring/cross markers, holding points as amber ring/cross markers, and windsock points as small colored pole/sleeve line markers. These lightweight visual cues can be toggled as a group and their colors/size adjusted in the Inspector. The source data currently provides point coordinates and labels; labels are retained in generated object names rather than rendered as screen-facing text. These are reference visuals only and do not create parking guidance logic, navigation behavior, colliders or aircraft movement changes.


## Filled apron and simple building meshes

Added `AirportPolygonMeshRenderer.cs` as a separate visual-only component. It
triangulates simple imported polygon outlines and creates filled apron surfaces
plus low-detail extruded terminal/hangar blocks using each polygon's height
(with an Inspector fallback height when source height is missing). Materials,
projection origin, scale and apron surface offset are configurable.

The triangulator intentionally supports simple polygons only: outlines with
holes, self-intersections, severe duplicate points or other invalid geometry
are skipped with a Console warning rather than guessed. Meshes are generated
at runtime when the component starts or its context-menu rebuild is invoked.
Add this component separately from `AirportGeometryRenderer`, assign the same
airport layout to both, and inspect the result in a test scene. It creates no
colliders and does not modify aircraft physics, contact rules, damage or
destruction. Unity Editor compilation and visual validation are still pending.


## Terminal and hangar facade detail pass

`AirportPolygonMeshRenderer` can optionally add lightweight facade-window
meshes to extruded terminal and hangar polygons. Window spacing, dimensions,
vertical spacing, inset, material and color are configurable. Window geometry
is combined into one mesh per building footprint rather than creating a
GameObject per pane, with a bounded column/row count for mobile workloads.
Disable **Draw Facade Windows** for low-end devices or buildings where the
source footprint is too small or irregular. This is a stylized visual layer,
not a reconstruction of real building interiors or glass shaders. It remains
visual-only and adds no colliders.
