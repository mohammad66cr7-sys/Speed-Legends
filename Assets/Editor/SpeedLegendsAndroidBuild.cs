#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using SpeedLegends;

public static class SpeedLegendsAndroidBuild
{
    private const string ScenePath = "Assets/Scenes/MountainDrive.unity";
    private const string OutputPath = "Builds/Android/SpeedLegends.apk";
    private const string PackageId = "com.speedlegends.racing";

    [MenuItem("Speed Legends/Android/Configure Android Player")]
    public static void ConfigureAndroidPlayer()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("Android Build Support is not installed. Add Android Build Support, SDK, NDK and OpenJDK through Unity Hub.");
            return;
        }

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.productName = "Speed Legends";
        PlayerSettings.companyName = "Speed Legends";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.colorSpace = ColorSpace.Gamma;

        Debug.Log("Android player settings applied: landscape, ARM64, IL2CPP, minimum Android API 23. Add the generated scene to Build Settings before building.");
    }

    [MenuItem("Speed Legends/Android/Build APK")]
    public static void BuildApk()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            Debug.LogError("Active build target is not Android. Run Speed Legends/Android/Configure Android Player first.");
            return;
        }

        if (!File.Exists(ScenePath))
        {
            Debug.LogError("MountainDrive scene was not found. Run Build Mountain Drive Scene first.");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerSportsCar.prefab") == null)
        {
            Debug.LogError("Base player car prefab is missing. Run Build Mountain Drive Scene first.");
            return;
        }

        var catalog = AssetDatabase.LoadAssetAtPath<VehicleCatalog>("Assets/Vehicles/VehicleCatalog.asset");
        if (catalog == null || catalog.Count != 10)
        {
            Debug.LogError("A complete 10-car catalog is required. Run Build 10 Car Garage and resolve any Console errors.");
            return;
        }

        for (int i = 0; i < catalog.Count; i++)
        {
            VehicleDefinition definition = catalog.Get(i);
            if (definition == null || definition.prefab == null)
            {
                Debug.LogError("Car catalog entry " + i + " has a missing definition or prefab. Rebuild the 10 Car Garage before building.");
                return;
            }
        }

        Directory.CreateDirectory("Builds/Android");
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Speed Legends APK build succeeded: " + Path.GetFullPath(OutputPath) +
                      " | Size: " + (report.summary.totalSize / (1024 * 1024)) + " MB");
        }
        else
        {
            Debug.LogError("Speed Legends APK build failed. Result: " + report.summary.result +
                           " | Errors: " + report.summary.totalErrors +
                           " | Warnings: " + report.summary.totalWarnings);
        }
    }
}
#endif
