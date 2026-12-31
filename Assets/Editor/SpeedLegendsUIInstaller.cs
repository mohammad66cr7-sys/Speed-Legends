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
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var catalog = AssetDatabase.LoadAssetAtPath<VehicleCatalog>(catalogPath);
        var bootstrap = Object.FindObjectOfType<SpeedLegendsBootstrap>();
        var cameraRig = Object.FindObjectOfType<VehicleCameraRig>();
        if (catalog == null || bootstrap == null)
        {
            Debug.LogError("Generate the mountain scene and 10-car garage before installing the UI.");
            return;
        }
        var host = new GameObject("Speed Legends Menu UI");
        var ui = host.AddComponent<SpeedLegendsMenuUI>();
        var so = new SerializedObject(ui);
        so.FindProperty("catalog").objectReferenceValue = catalog;
        so.FindProperty("bootstrap").objectReferenceValue = bootstrap;
        so.FindProperty("cameraRig").objectReferenceValue = cameraRig;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Speed Legends UI installer: main menu, garage and mobile HUD component added. Run the scene to inspect.");
    }
}
#endif