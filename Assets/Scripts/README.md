# Unity runtime code
- Core/SimulatorBootstrap.cs: persistent app initialization and scene lifecycle.
- Flight/Aircraft/AircraftDefinition.cs: aircraft metadata and prefab references.
- Flight/FlightSession.cs: route selection and high-level phase state only.
No aircraft forces, collision rules, damage, or destruction behavior are implemented in this scaffold. These systems require a separate reviewed migration.

## Aircraft hangar preview

`Flight/Aircraft/AircraftHangarPreview.cs` provides a Unity-native visual hangar preview. Assign an `AircraftCatalog` and a display anchor, then call `ShowAircraft("aircraft-id")` from the selection UI. The model rotates slowly by default and can be paused or have its rotation speed changed. This is visual-only and does not implement or modify flight physics. Cockpit prefabs remain separate references in `AircraftDefinition`.
