# SPEED LEGENDS — Integrated Six-Systems Package

This package consolidates the six agreed systems into one Unity project scope. It is an implementation contract and QA checklist, not a claim that the game has already passed runtime testing.

## 1. 3D engine and mountain environment
- Unity 2022.3 LTS, Android landscape, ARM64 release target.
- Winding asphalt mountain road, visible center/edge markings, safety barriers, roadside rocks, pine forest, distant mountain silhouettes, valley depth, directional lighting and atmospheric fog.
- Keep collision geometry on the road and required barriers only; decorative foliage and distant scenery must not carry colliders.
- Use real optimized meshes, PBR materials and texture maps for the final art pass. Procedural primitives are a fallback/prototype, not production-quality car or environment art.
- Keep the environment in reusable prefabs and use LODs/occlusion where practical.

## 2. Ten-car garage
- Ten selectable entries with distinct names, paint colors, performance values and a live preview.
- Each selection must instantiate the same prefab used by the driving scene; speed, acceleration and handling values must affect the actual vehicle controller.
- Production acceptance requires ten visibly distinct, licensed 3D vehicle meshes, glass, wheels/rims, lamps and material sets. A recolored shared prototype mesh does not satisfy this visual requirement.

## 3. Driving and controls
- Rigidbody/WheelCollider vehicle controller; throttle, brake/reverse, steering, grip, suspension, anti-roll, downforce and collision response.
- Touch controls and optional accelerometer steering, with neutral calibration and adjustable sensitivity.
- Nitro changes acceleration/speed, energy state, exhaust particles/light and audio together.
- Four camera perspectives are supported by the camera rig; camera switching must remain available in free drive and races.
- All touch inputs must release on focus loss, pause and app backgrounding.

## 4. Game modes and race flow
- Free Drive plus Race 1, Race 2 and Race 3.
- Race flow: countdown, start, checkpoints/laps, timer, opponents, finish and results.
- Each race must have its own route/track configuration and opponent waypoint set; a different menu label on the same route is not a distinct race.
- Race reset must clear timer, checkpoint progress, opponent progress and controls.

## 5. UI and player feedback
- Main menu, garage/car selection, mode selection, settings, in-race HUD, pause and results.
- HUD values must read live speed, nitro, race time, lap/checkpoint and position state.
- Controls must be large enough for landscape phone use and must visibly indicate active input.
- Settings include steering mode, tilt calibration/sensitivity and audio levels.

## 6. Sound and visual effects
- Engine pitch follows speed; nitro audio follows boost state; brake lamps follow braking; nitro exhaust particles/light follow boost.
- Final content should include authored engine, tire, brake, collision, ambience, menu and race audio assets with separate volume controls.
- Generated procedural audio is a functional fallback only; it does not replace authored vehicle sound design.

## Mobile performance and release acceptance
- Target Android 8+ and ARM64; scalable quality profile, 30/60 FPS target, limited real-time lights, controlled shadow distance, pooled effects and no per-frame allocations in hot gameplay paths.
- APK size target: under 300 MB, without sacrificing required systems; use compressed textures/audio and mesh LODs.
- Required verification: Unity import/compile, scene generation, Play Mode checks for every mode and control, Android CI build, install/launch on Android 8+ device, and profiling for frame pacing, memory and thermal behavior.
- Do not call the game complete or tested until these checks pass.
