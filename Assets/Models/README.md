# Model assets

The Unity model asset folders currently contain 24 source GLB models:

- `Aircraft/`: eight aircraft models (A320, A350, A380, B737, B787, EVTOL, drone and Su-57 fighter).
- `Gear/`: small and large functional landing-gear source models.
- `GroundServices/`: GPU, belt loader, two pushback tugs, de-icing truck, catering truck, passenger bus, baggage tug, airstairs truck, Follow Me car, airport crash tender and fuel tanker.
- `Environment/`: small pine source model.
- `People/`: Ready Player Me pilot/avatar source model.

All 24 transferred GLB files were checked against their source Git blob hashes. Unity glTFast 6.21.0 is included in the package manifest. Unity Editor has not yet imported or visually validated the models, so scale, orientation, materials, animation and prefab generation remain to be checked.
