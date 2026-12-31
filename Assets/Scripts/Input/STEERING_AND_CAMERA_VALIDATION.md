# Steering and Camera Controls

## Runtime controls
- Tilt steering is enabled by default.
- Tap MODE to switch between phone tilt and touch steering.
- In touch mode, hold the left or right arrow to steer.
- Use SENS - / SENS + to adjust tilt sensitivity (0.5 to 3.0).
- Hold CALIBRATE with the phone level to reset the tilt neutral position.
- Tap CAMERA to cycle through the four configured camera offsets.

## Input behavior
Touch steering takes priority while a direction button is held. Releasing the direction button returns control to the selected steering mode. In touch mode, releasing both direction buttons returns steering to neutral. In tilt mode, the accelerometer is used again after release.

## Unity validation checklist
1. Regenerate the Mountain Drive scene and vehicle prefab.
2. Run the main-menu and garage installer.
3. Confirm the generated vehicle has VehicleInput and MobileButtonInput components and that MobileButtonInput references VehicleInput.
4. Enter Free Drive and verify throttle, brake, nitro, touch steering, and tilt steering.
5. Switch steering modes while stationary; verify the mode label changes.
6. Adjust sensitivity and verify the displayed value changes within 0.5–3.0.
7. Calibrate the phone while it is level, then test steering on a flat surface.
8. Cycle all four camera views and check that the cockpit view is not obstructed.
9. Repeat on a physical Android device in landscape orientation.

## Verification status
The source changes are committed, but this repository has not been opened in Unity or built on an Android device as part of this change. The checklist above is still required before calling the controls tested or the APK ready.
