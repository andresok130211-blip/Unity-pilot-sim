# Airport data migration

The original Godot project contains offline airport geometry under
`OriginalGodotReference/godot/airport_osm_layouts/`. The source files are
preserved as reference data and are not executable Unity assets.

## Unity-side schema and renderer

`AirportLayoutDefinition.cs` defines a ScriptableObject schema for imported
airport data:

- taxiways and taxilanes: geographic paths with optional width;
- aprons, terminals and hangars: geographic outlines;
- parking: geographic paths;
- gates, holding points and windsocks: named geographic points;
- source retrieval metadata for traceability.

`AirportGeometryRenderer.cs` draws path and polygon-outline linework from an
assigned `AirportLayoutDefinition`. It projects longitude/latitude to local
metres around a configurable airport origin. It is visual-only: it does not
create colliders or change aircraft dynamics, physics, contact rules, damage,
or destruction.

## Import status

The schema and renderer are implemented, but a validated parser/converter and
generated airport ScriptableObject assets have not yet been added. Do not claim
airport geometry is already visible in a playable Unity scene. The original
layout files use longitude/latitude pairs in that order. Keep coordinates
geographic during import; project them to local metres around the airport
reference point when generating a Unity scene. Do not treat degrees as Unity
metres.

Preserve original OSM attribution and the license terms in
`OriginalGodotReference/godot/OSM_AIRPORT_DATA_LICENSE.md`.
