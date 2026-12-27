# Airport data migration

The original Godot project contains offline airport geometry under
`OriginalGodotReference/godot/airport_osm_layouts/`. The source files are
preserved as reference data and are not executable Unity assets.

## Unity-side schema

`AirportLayoutDefinition.cs` defines a ScriptableObject schema for imported
airport data:

- taxiways and taxilanes: named/width-tagged geographic paths;
- aprons, terminals and hangars: geographic outlines;
- parking: geographic paths;
- gates, holding points and windsocks: named geographic points;
- source retrieval metadata for traceability.

The original layout files use longitude/latitude pairs in that order. Keep
coordinates geographic during import; project them to local metres around the
airport reference point when generating a Unity scene. Do not treat degrees as
Unity metres.

## Import status

This is a data model only. A validated parser/converter and generated
ScriptableObject assets have not yet been added. Do not claim airport geometry
is already rendered in Unity. Preserve original OSM attribution and the
license terms in `OriginalGodotReference/godot/OSM_AIRPORT_DATA_LICENSE.md`.

No aircraft dynamics, collision rules, damage, or destruction behavior is
implemented or changed by this data layer.
