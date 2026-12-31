#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SpeedLegends;

public static class SpeedLegendsUIInstaller
{
    [MenuItem("Speed Legends/Install Main Menu and Garage UI")]
    public static void Install()
    {
        const string scenePath = "Assets/Scenes/MountainDrive.unity";
        const string catalogPath = "Assets/Vehicles/VehicleCatalog.asset";

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
        {
            Debug.LogError("MountainDrive scene was not found. Run Speed Legends/Build Mountain Drive Scene first.");
            return;
        }

        var catalog = AssetDatabase.LoadAssetAtPath<VehicleCatalog>(catalogPath);
        if (catalog == null)
        {
            Debug.LogError("Vehicle catalog was not found. Run Speed Legends/Build 10 Car Garage before installing the UI.");
            return;
        }

        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var bootstrap = Object.FindObjectOfType<SpeedLegendsBootstrap>();
        var cameraRig = Object.FindObjectOfType<VehicleCameraRig>();
        if (bootstrap == null || cameraRig == null)
        {
            Debug.LogError("The generated scene is missing the game bootstrap or vehicle camera rig. Rebuild the mountain scene first.");
            return;
        }

        // Make the installer safe to run repeatedly without stacking duplicate UI canvases.
        var existingHost = GameObject.Find("Speed Legends Menu UI");
        if (existingHost != null)
            Object.DestroyImmediate(existingHost);

        var host = new GameObject("Speed Legends Menu UI");
        var ui = host.AddComponent<SpeedLegendsMenuUI>();
        var so = new SerializedObject(ui);
        so.FindProperty("catalog").objectReferenceValue = catalog;
        so.FindProperty("bootstrap").objectReferenceValue = bootstrap;
        so.FindProperty("cameraRig").objectReferenceValue = cameraRig;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Speed Legends UI installed. Re-running this command replaces the previous UI host instead of creating duplicates.");
    }
}
#endif
