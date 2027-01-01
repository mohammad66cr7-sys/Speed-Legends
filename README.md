# SPEED LEGENDS — Native Android Edition

Speed Legends is being developed as a **native Android game using Java and OpenGL ES 2.0**. The Android APK is built with Gradle on GitHub Actions. **Unity is not part of the active build path**; the old Unity files/workflow in this repository are legacy material and are not used to create the Android APK.

## Active Android project

- Project: `android-native/`
- Language: Java
- Renderer: OpenGL ES 2.0
- Build: Gradle 8.9 + Android Gradle Plugin 8.7.3
- Package: `com.speedlegends.game`
- Minimum Android version: Android 6.0 (API 23)
- Orientation: Landscape

## Game systems

- Main menu, garage and ten selectable cars with different performance profiles.
- Free Drive and three race routes / race sessions.
- Touch steering, throttle, brake/reverse and nitro.
- Optional accelerometer steering.
- Three camera perspectives.
- Countdown, checkpoint progression, race timer and results.
- Procedural mountain scenery, evergreen trees, road markings, guard rails, fog depth and a lightweight sports-car model.
- Frame-rate-independent arcade driving physics.

## Build the APK

1. Open the repository on GitHub.
2. Select **Actions**.
3. Choose **Build Speed Legends Native Android APK**.
4. Press **Run workflow** on the `main` branch.
5. When the workflow succeeds, open that run's **Artifacts** section and download `Speed-Legends-Android-APK`.
6. Extract the artifact ZIP; the APK inside is `app-debug.apk`.

This workflow builds the native Android project only. It does not require a Unity license or a dedicated build server.

## Release validation

The source and rendering improvements are committed, but the current revision has not yet been compiled in this session or tested on a physical Android device. The APK build and runtime/device checks are the next milestone. The renderer uses optimized procedural low-poly 3D geometry; it is not a photorealistic asset-based game.

## Repository layout

```
android-native/
  app/
    src/main/java/com/speedlegends/game/
      MainActivity.java
      RacingView.java
      DrivingPhysics.java
      GameSession.java
      CarCatalog.java
.github/workflows/
  native-android-apk.yml
```
