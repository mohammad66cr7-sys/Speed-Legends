#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class SpeedLegendsCiBuild
{
    public static void BuildAndroid()
    {
        Debug.Log("SPEED LEGENDS CI: generating game assets...");

        SpeedLegendsSceneBuilder.BuildScene();
        AssetDatabase.Refresh();

        SpeedLegendsCarCatalogBuilder.BuildGarage();
        AssetDatabase.Refresh();

        SpeedLegendsUIInstaller.Install();
        AssetDatabase.Refresh();

        SpeedLegendsRaceSetup.Install();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        SpeedLegendsAndroidBuild.ConfigureAndroidPlayer();
        AssetDatabase.SaveAssets();

        string scenePath = "Assets/Scenes/MountainDrive.unity";
        string catalogPath = "Assets/Vehicles/VehicleCatalog.asset";
        if (!File.Exists(scenePath) ||
            AssetDatabase.LoadAssetAtPath<SpeedLegends.VehicleCatalog>(catalogPath) == null)
            throw new System.Exception("SPEED LEGENDS CI: generated scene or vehicle catalog is missing.");

        SpeedLegendsAndroidBuild.BuildApk();

        const string apkPath = "Builds/Android/SpeedLegends.apk";
        if (!File.Exists(apkPath))
            throw new System.Exception("SPEED LEGENDS CI: APK was not created. Check Unity build errors in the log.");

        Debug.Log("SPEED LEGENDS CI: APK created at " + Path.GetFullPath(apkPath));
        EditorApplication.Exit(0);
    }
}
#endif
