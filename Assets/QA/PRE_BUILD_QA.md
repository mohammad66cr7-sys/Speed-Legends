# Speed Legends — Pre-Build QA Audit

This is a source-level audit checklist. It is not a Unity compile report or a device test report.

## Fixes applied in this audit

- Player spawn height changed from 3.1 m to 1.9 m to place the WheelCollider contact region close to the road surface at the starting section.
- AI rival spawn height changed to the same 1.9 m baseline.
- The race scene installer now removes its previously generated race objects before rebuilding them, preventing duplicate race controllers, rivals, checkpoints, finish triggers, and HUD objects when the menu command is run more than once.
- The UI installer now validates its scene/catalog/bootstrap/camera prerequisites and replaces its previous UI host when run again, avoiding stacked duplicate canvases.
- Mobile throttle, brake, nitro and touch steering are released when the app is paused, loses focus, or the input component is disabled, reducing the chance of controls remaining stuck after an Android interruption.
- Brake-light renderer wiring, four-wheel collider array wiring, anti-roll code, countdown HUD subscription, and checkpoint sequence were reviewed at source level.

## Unity Editor verification still required

1. Open the project with Unity 2022.3.62f1.
2. Run **Speed Legends → Build Mountain Drive Scene**.
3. Run **Speed Legends → Build 10 Car Garage**.
4. Run **Speed Legends → Install Main Menu and Garage UI**.
5. Run **Speed Legends → Install Race Event** twice; confirm there is still only one race controller, three AI rivals, three checkpoints, one finish trigger, and one race HUD.
6. Open Console and resolve every compiler error and runtime exception.
7. Enter Play Mode: confirm the player car settles onto the road without a large initial drop, wheels stay aligned, steering and braking work, brake lamps illuminate, and nitro particles/light only activate during boost.
8. Test all ten garage entries and confirm each selected prefab is spawned.
9. Run a race repeatedly: countdown, ordered checkpoints, finish, return to menu, and restart.
10. Profile on a low/mid-range Android device; tune WheelCollider suspension, AI, shadows, particles, and frame rate from measurements.
11. Build and install an Android APK, then test tilt calibration, touch controls, camera switching, audio, pause/resume, and stability on-device.

## Known limitations before release

- Vehicle meshes are procedural blockouts, not final high-detail car models.
- Engine and nitro audio hooks have no bundled audio clips yet.
- Race completion now opens a dedicated results panel showing the player's final time and a return-to-menu button. Opponent placements and a podium/results leaderboard are not implemented.
- AI driving, road/collider alignment, WheelCollider tuning, and anti-roll behaviour have not been validated in Unity.
- No Unity compilation, Play Mode run, Android profiling, APK build, or physical-device test has been completed by this source audit.

Do not mark the game release-ready until the verification steps above pass.


## Latest source-level race reliability pass
- AI opponents now reset their waypoint index and route-end state when a new countdown begins, and their residual Rigidbody velocity is cleared so a replay starts cleanly.
- AI waypoint traversal now skips missing waypoint references rather than dereferencing a null Transform.
- WheelCollider throttle logic now separates forward-speed and reverse-speed cases so the reverse recovery branch is reachable.
- These are source-level corrections only. Unity compilation, Play Mode replay testing, collision testing, and Android device validation remain pending.


## Garage UI polish pass
- Garage vehicle preview now rotates using unscaled time, so its showcase animation continues while gameplay time is paused by the main menu.
- Opening the garage no longer resets the selected vehicle index to the first car; the last browsed selection is retained when returning to the garage.
- The preview instance is named after the selected vehicle to make runtime hierarchy inspection easier.
- These changes have not yet been validated in Unity Play Mode or on an Android device.


## Mobile environment optimization pass
- Procedural mountain scenery generation was reduced from 22 to 16 distant mountain meshes, 90 to 72 pine trees, and 36 to 28 roadside boulders.
- Decorative pine-trunk colliders are removed because they do not need to participate in vehicle physics.
- The default mobile profile now targets 45 FPS, reduces shadow distance from 65 m to 45 m, and lowers LOD bias from 1.1 to 0.85 as a conservative starting point for mid/low-range devices.
- These are source-level performance adjustments, not measured performance results. Rebuild the generated scene in Unity before profiling; existing generated scenes do not automatically receive the generator changes.

## Audio and nitro mobile-efficiency pass
- Vehicle audio now creates AudioSources only when the corresponding optional AudioClip is assigned, avoiding silent source components on cars without audio assets.
- Configured 3D audio distance, linear rolloff, and zero Doppler; nitro audio stops when the component is disabled.
- Nitro exhaust particle limits and emission rate were reduced, and the glow light range/intensity were lowered to limit mobile rendering cost.
- No engine or nitro audio files are bundled yet. Assign suitable audio clips in the car prefab/Inspector before expecting sound; these source changes have not been tested in Unity or profiled on Android.


## Core gameplay reliability pass
- NitroController now auto-resolves the vehicle controller and input component on the same car when Inspector references are empty, preventing an unconfigured prefab from silently losing nitro behaviour.
- Nitro boost multiplier is reset when the component is disabled, preventing a disabled nitro component from leaving the vehicle in boosted tuning.
- Nitro duration and recharge settings are clamped to safe minimum values at initialization.
- Race countdown duration is clamped to at least one second so zero/negative Inspector values cannot skip the countdown unexpectedly.
- These are source-level defensive fixes only. Unity compilation, Play Mode tests, and Android device verification are still required.


## Unity project dependency and generator readiness pass
- Confirmed project editor metadata targets Unity 2022.3.62f1 and the package manifest declares the Input System, Cinemachine, TextMeshPro, UGUI, Physics, Audio, and Android JNI modules.
- The 10-car garage generator now reuses existing VehicleDefinition and VehicleCatalog assets instead of trying to create duplicate assets on repeated runs. It updates the existing assets and marks them dirty before saving.
- This is a source-level readiness improvement only. Unity package resolution, editor compilation, scene generation, and APK building still need to be run in Unity 2022.3.62f1.
