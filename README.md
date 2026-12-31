# SPEED LEGENDS

A 3D Android mountain racing game built with Unity.

## Engine decision

Unity 2022.3 LTS is the selected engine. It provides a mature Android build pipeline, a broad 3D rendering toolchain, Rigidbody physics, and established mobile input and camera packages. The project will remain on Unity unless a documented technical blocker requires a change.

## Game scope

- Landscape Android gameplay.
- Mountain-road environment with connected driving routes.
- 10 selectable sports cars with distinct handling and performance.
- Free-drive mode and 3 structured races.
- Rigidbody-based vehicle movement, braking, reverse, steering, grip, and collisions.
- Multiple camera perspectives.
- Nitro boost with a rechargeable meter.
- Tilt steering with calibration and sensitivity settings.
- Touch controls for throttle, brake/reverse, nitro, and camera.
- Main menu, car selection, race HUD, countdown, timer, and results.
- Performance settings for a range of Android devices.

## Current implementation

The initial Unity project scaffold and first gameplay code milestone have been committed:

- Unity project version metadata and package manifest.
- Mobile tilt input and touch-button input bridge.
- Rigidbody vehicle controller with acceleration, braking/reverse, steering, lateral grip, and downforce.
- Nitro energy and boost controller.
- Smooth multi-perspective camera rig.
- Free-drive vehicle spawning bootstrap.
- Race countdown, elapsed-time, finish, and reset controller.

## Validation status

These files have been committed to source control, but they have **not yet been compiled or run in the Unity Editor**. No scenes, production vehicle models, mountain environment assets, complete menus, audio, or Android APK are available yet. Features must not be considered tested until they are run in Unity and on a target Android device.

## Development principles

1. Build and test in small milestones.
2. Keep the project playable after each milestone.
3. Profile performance on target Android hardware and fix frame-time spikes.
4. Do not mark a feature complete until it has been tested.
5. Produce the final APK only after the release build has been validated.

## Planned Unity project layout

```
Assets/
  Art/
    Environment/
    Vehicles/
    UI/
  Audio/
  Materials/
  Prefabs/
    Vehicles/
    Environment/
    UI/
  Scenes/
  Scripts/
    Camera/
    Core/
    Input/
    Race/
    Vehicle/
  Settings/
Packages/
ProjectSettings/
```

## Build target

Android APK in landscape orientation. Android SDK/NDK, Unity Editor, build settings, and a physical Android test device are required for final export and validation.


## Latest development update — race and menu reliability

- Race checkpoint progress now resets automatically when a new countdown begins, allowing another attempt after a completed race.
- The race HUD displays the numeric countdown and the GO signal.
- Returning to the main menu pauses gameplay and resets the race state; starting a drive resumes time.
- AI rivals now regulate speed around their target and stop at the end of the waypoint route instead of looping back to the first waypoint.
- Rear brake lamps respond to brake input, and the four-wheel suspension controller includes initial anti-roll forces.

**Validation status:** source changes are committed, but Unity compilation, scene generation, Play Mode testing, Android device profiling, and APK generation are still pending. Do not treat the current repository as a tested APK build.
