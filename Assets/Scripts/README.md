# Unity runtime code
- Core/SimulatorBootstrap.cs: persistent app initialization and scene lifecycle.
- Flight/Aircraft/AircraftDefinition.cs: aircraft metadata and prefab references.
- Flight/FlightSession.cs: route selection and high-level phase state only.
No aircraft forces, collision rules, damage, or destruction behavior are implemented in this scaffold. These systems require a separate reviewed migration.