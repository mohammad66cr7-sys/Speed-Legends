# Release Acceptance Checklist

## Project integrity
- [ ] Unity 2022.3.62f1 opens without import errors.
- [ ] All scripts compile with zero errors.
- [ ] Mountain Drive scene and all referenced prefabs/assets exist.
- [ ] Build Settings contain the intended launch scene.

## Six integrated systems
- [ ] Mountain environment renders with road, markings, barriers, trees, mountains and collision.
- [ ] Ten garage entries load and each selected car appears in gameplay.
- [ ] Each car's tuning affects measured driving behavior.
- [ ] Throttle, brake/reverse, touch steering and tilt steering work; inputs release after pause/focus loss.
- [ ] Nitro changes speed, meter, VFX and audio together.
- [ ] Four camera views can be selected during gameplay.
- [ ] Free Drive is unrestricted.
- [ ] Race 1, Race 2 and Race 3 each use distinct route data, opponents and finish conditions.
- [ ] Countdown, timer, checkpoints, laps, position and results remain synchronized.
- [ ] Menu, garage, settings, pause, HUD and results are usable in landscape.
- [ ] Engine, nitro, tires, brake, collision, ambience and UI audio are present and independently adjustable.

## Mobile validation
- [ ] Android 8+ ARM64 APK builds successfully.
- [ ] APK installs and launches on a physical device.
- [ ] 30 FPS minimum sustained target; 60 FPS target on capable devices.
- [ ] No persistent input drift, stuck controls, crash, freeze or severe frame-time spikes.
- [ ] Memory and thermal behavior are acceptable in a 15-minute session.
- [ ] APK size is below 300 MB.

A checked box requires observed test evidence. Source-code presence alone is not evidence of runtime success.
