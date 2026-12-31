# Driving Feedback Validation

## Added systems
- Brake lamps brighten while the player's brake input is held.
- Brake lamp intensity is applied through a MaterialPropertyBlock, avoiding per-car material instances.
- Front and rear anti-roll forces reduce excessive body roll when the four-wheel suspension is active.
- Existing wheel visual synchronization remains driven by WheelCollider.GetWorldPose.

## Unity validation checklist
1. Regenerate the Mountain Drive scene and player car prefab.
2. Rebuild the 10-car catalog, then reinstall the menu/garage and race setup so generated assets reference the updated prefab.
3. Enter Play Mode and confirm all four wheel colliders contact the road and the chassis remains stable.
4. Brake at low and medium speed; confirm the rear lamps visibly brighten and return to normal after release.
5. Drive through left and right bends at several speeds; check for excessive body roll, wheel lift, oscillation, or sudden loss of grip.
6. Confirm wheel meshes remain aligned with their colliders during steering and suspension movement.
7. Repeat on a low/mid-range Android device and profile frame time, physics cost, and particle/light overhead.

## Tuning notes
- antiRollStiffness is an initial tuning value, not a verified final calibration. If the vehicle jitters or feels too rigid, reduce it in small increments.
- Brake lamp brightness depends on the active render pipeline and the generated Standard shader materials.
- These changes have not yet been compiled or tested in Unity or on an Android device.
