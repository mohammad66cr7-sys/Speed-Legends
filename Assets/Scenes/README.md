# Mountain Drive scene generation

The repository includes an Editor utility that creates the first playable 3D environment and a player-car prefab.

## Generate in Unity

1. Open the project with **Unity 2022.3.62f1**.
2. Wait for package import and script compilation to finish.
3. In the Unity menu, choose **Speed Legends → Build Mountain Drive Scene**.
4. Unity generates:
   - `Assets/Scenes/MountainDrive.unity`
   - `Assets/Prefabs/PlayerSportsCar.prefab`
5. Open `MountainDrive.unity`, enter Play Mode, and inspect the Console.

## Current scope and limitations

This is an initial procedural blockout, not final production art. It creates a winding 3D asphalt road, basic mountain forms, trees, barriers, directional lighting, fog, a physics-driven prototype car, and a camera rig. The generated car uses original primitive geometry so the scene can be assembled without downloading third-party assets. Replace these prototype meshes with properly licensed detailed vehicle and environment assets before release.

The builder has not yet been executed in Unity in this repository workflow. A successful scene generation, compile, Play Mode test, and Android device test must be confirmed in Unity before these features can be marked verified.
