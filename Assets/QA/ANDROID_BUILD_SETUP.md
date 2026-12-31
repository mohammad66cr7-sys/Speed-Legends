# Speed Legends — Android Build Setup

This guide prepares the Unity project for an Android APK. It does not claim that an APK has already been built or tested.

## 1. Required Unity installation

Open the project using **Unity 2022.3.62f1**. In Unity Hub, install the matching Editor modules:
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

Do not use a different Unity Editor version for the first build unless the project is deliberately upgraded and revalidated.

## 2. Generate the playable scene

After Unity finishes importing packages and scripts, run these menu commands in this order:

1. **Speed Legends → Build Mountain Drive Scene**
2. **Speed Legends → Build 10 Car Garage**
3. **Speed Legends → Install Main Menu and Garage UI**
4. **Speed Legends → Install Race Event**

The generated scene must exist at `Assets/Scenes/MountainDrive.unity`. Resolve every Console compiler error before proceeding. Run the race installer twice and confirm it does not duplicate race objects.

## 3. Apply Android player settings

Run **Speed Legends → Android → Configure Android Player**.

The editor utility applies:
- Product name: Speed Legends
- Application ID: `com.speedlegends.racing`
- Landscape orientation, with both landscape directions allowed
- Minimum Android API: 23
- ARM64 architecture
- IL2CPP scripting backend
- Gamma color space

The application ID should be treated as the permanent package identity once the app is distributed. Changing it later creates a different Android application.

## 4. Build an APK

Run **Speed Legends → Android → Build APK**.

The output path is:
`Builds/Android/SpeedLegends.apk`

The build command stops if Android is not the active target, the generated MountainDrive scene or base car prefab is missing, the catalog does not contain exactly ten cars, or any catalog entry has a missing prefab. Check the Unity Console and the Build Report. A successful editor build is not proof that the APK runs correctly on a phone.

## 5. Signing

For local testing, Unity can create a development/debug-signed APK. Before public distribution, create and securely back up a release keystore and configure it in **Project Settings → Player → Android → Publishing Settings**. Never commit the keystore, passwords, or signing credentials to GitHub.

## 6. Device validation required

Install the APK on a real Android device and verify:
- App opens in landscape and does not show a blank screen.
- Main menu, garage, all ten car selections and Free Drive work.
- Touch throttle, brake/reverse, steering, nitro and camera controls respond.
- Tilt steering calibration and sensitivity work.
- Wheels remain aligned with the road; suspension and collisions behave acceptably.
- Race countdown, checkpoints, finish and results panel work repeatedly.
- No repeated crashes, freezes, missing references or severe frame-time spikes.
- Performance is acceptable on a lower/mid-range device.

Record actual test results and device model before marking the build release-ready.

## Current limitations

- The repository currently contains Unity version metadata but not a complete committed Unity-generated ProjectSettings set.
- Scene and prefab generation still has to be run in the Unity Editor.
- This editor utility has not been compiled or executed in Unity in this environment.
- No APK has been generated, installed or device-tested by this change.
- Android SDK/NDK availability and Unity licensing are local machine prerequisites; no GitHub Actions APK pipeline is configured.
