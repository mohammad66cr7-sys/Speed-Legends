#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using SpeedLegends;

public static class SpeedLegendsProjectValidator
{
    private const string ScenePath = "Assets/Scenes/MountainDrive.unity";
    private const string BaseCarPath = "Assets/Prefabs/PlayerSportsCar.prefab";
    private const string CatalogPath = "Assets/Vehicles/VehicleCatalog.asset";

    [MenuItem("Speed Legends/Validate Project Before Build")]
    public static void ValidateProject()
    {
        int errors = 0;
        int warnings = 0;

        CheckFile("Unity package manifest", "Packages/manifest.json", ref errors);
        CheckFile("Unity editor version", "ProjectSettings/ProjectVersion.txt", ref errors);

        if (File.Exists("ProjectSettings/ProjectVersion.txt"))
        {
            string version = File.ReadAllText("ProjectSettings/ProjectVersion.txt");
            if (!version.Contains("2022.3.62f1"))
            {
                Debug.LogWarning("Speed Legends validation: project metadata does not specify Unity 2022.3.62f1.");
                warnings++;
            }
        }

        CheckAsset<GameObject>("MountainDrive scene", ScenePath, ref errors);
        CheckAsset<GameObject>("Base player car prefab", BaseCarPath, ref errors);
        var catalog = AssetDatabase.LoadAssetAtPath<VehicleCatalog>(CatalogPath);
        if (catalog == null)
        {
            Debug.LogError("Speed Legends validation: VehicleCatalog asset is missing. Run Build 10 Car Garage.");
            errors++;
        }
        else
        {
            if (catalog.Count != 10)
            {
                Debug.LogError("Speed Legends validation: expected 10 cars, found " + catalog.Count + ".");
                errors++;
            }
            for (int i = 0; i < catalog.Count; i++)
            {
                VehicleDefinition definition = catalog.Get(i);
                if (definition == null || definition.prefab == null)
                {
                    Debug.LogError("Speed Legends validation: car definition or prefab is missing at index " + i + ".");
                    errors++;
                }
            }
        }

        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogWarning("Speed Legends validation: Android Build Support is not installed in this Unity Editor.");
            warnings++;
        }

        if (errors == 0)
            Debug.Log("Speed Legends validation completed: no missing required project assets were found. Warnings: " + warnings + ". This does not replace compilation or Play Mode testing.");
        else
            Debug.LogError("Speed Legends validation found " + errors + " error(s) and " + warnings + " warning(s). Fix them before building.");

        EditorUtility.DisplayDialog("Speed Legends Project Validation",
            "Validation finished. Errors: " + errors + "\nWarnings: " + warnings +
            "\nSee the Unity Console for details. This check does not compile or run the game.",
            errors == 0 ? "OK" : "Review Console");
    }

    private static void CheckFile(string label, string path, ref int errors)
    {
        if (File.Exists(path)) return;
        Debug.LogError("Speed Legends validation: missing " + label + " at " + path + ".");
        errors++;
    }

    private static void CheckAsset<T>(string label, string path, ref int errors) where T : Object
    {
        if (AssetDatabase.LoadAssetAtPath<T>(path) != null) return;
        Debug.LogError("Speed Legends validation: missing " + label + " at " + path + ".");
        errors++;
    }
}
#endif
