# SPEED LEGENDS — Six-Systems Integration Status

This repository contains a Unity 2022.3 LTS Android project and generated procedural prototype content. This document separates committed source features from production requirements and device-verified acceptance.

## Integrated systems
1. **Mountain environment:** procedural winding road, road markings, safety barriers, pine-tree silhouettes, boulders, distant mountain forms, directional light and atmospheric fog. These are prototype geometry, not production art assets.
2. **Garage:** ten vehicle definitions and generated vehicle prefabs, with distinct paint, proportions and performance values. They share a procedural base model; licensed production vehicle meshes are still required for final visual quality.
3. **Driving:** Rigidbody vehicle controller, WheelCollider suspension, steering, throttle, brake/reverse, touch/tilt input, calibration, sensitivity, nitro energy and camera switching. Input is released on application focus/pause loss.
4. **Modes:** free drive and race flow with countdown, checkpoints, AI rivals, timer and finish/results. The current generated scene has one race route; three separately authored/configured routes remain a release requirement.
5. **UI:** main menu, garage, HUD, steering mode/sensitivity/calibration, pause/menu return and results. Live speed and nitro energy are surfaced; race countdown and GO feedback are shown.
6. **Audio/VFX:** procedural engine and nitro fallback audio, brake-light feedback and nitro effects. Authored engine, tire, collision, ambience and music assets remain a production-art/audio requirement.

## Performance and release targets
- Android 8+, landscape, ARM64.
- Scalable mobile quality, 30/60 FPS target, controlled shadow distance and limited expensive lighting.
- APK size target below 300 MB using compressed textures/audio and optimized meshes.
- No quality reduction by bundling: all six systems remain in scope.

## Acceptance gates (not yet claimed as passed)
- Unity import and C# compilation.
- Generate scene, all ten car prefabs/catalog, menu and race setup without errors.
- Play Mode: garage selection affects actual car; free drive; throttle/brake/reverse; touch and tilt; calibration; nitro; all camera modes; race countdown/checkpoints/finish/results; reset and pause.
- Three distinct race routes and corresponding AI waypoint sets.
- Android CI build, installation/launch on Android 8+ device, frame-time/memory/thermal profiling.
- Production-quality licensed 3D vehicle/environment assets and authored audio.

**Status:** source-level work only. No Unity Editor compile, Play Mode, Android build, or physical-device validation is asserted by this file.
