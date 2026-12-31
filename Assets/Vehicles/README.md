# Speed Legends — 10-car garage

The garage system is implemented as Unity C# source and an Editor asset generator.

## Generate the garage in Unity
1. Open the project with Unity **2022.3.62f1**.
2. Run **Speed Legends → Build Mountain Drive Scene** first. This creates the base prototype vehicle prefab.
3. Run **Speed Legends → Build 10 Car Garage**.
4. Unity creates ten separate vehicle prefab variants in `Assets/Prefabs/Cars`, ten `VehicleDefinition` assets and `Assets/Vehicles/VehicleCatalog.asset`.

## Runtime selection
- `VehicleCatalog` stores the ten vehicle definitions.
- `CarSelectionController` supports next/previous/index selection, spawns a rotating preview and confirms the selected prefab.
- `SpeedLegendsBootstrap.SetSelectedVehicle` passes the chosen prefab into free-drive spawning.

The garage models are procedural blockout variants based on the current prototype car. They are not licensed production-grade car models. The selection controller's catalog, preview anchor and bootstrap references must be assigned in the scene Inspector, and UI buttons should be connected to `PreviousVehicle`, `NextVehicle` and `ConfirmSelection` before a finished menu is considered complete.

## Validation status
These files have been committed to GitHub, but Unity Editor has not been run in this environment. Asset generation, compilation, scene wiring and Android device performance still require Unity validation.
