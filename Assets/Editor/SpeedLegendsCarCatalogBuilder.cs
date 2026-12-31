#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using SpeedLegends;

public static class SpeedLegendsCarCatalogBuilder
{
    private static readonly string[] Names =
    {
        "Apex GT", "Vortex R", "Falcon RS", "Nova XR", "Tempest S",
        "Raptor GT", "Velocity X", "Phantom R", "Striker Z", "Titan V12"
    };
    private static readonly Color[] Colors =
    {
        new Color(.78f,.035f,.025f), new Color(.04f,.22f,.78f), new Color(.92f,.55f,.04f),
        new Color(.78f,.78f,.82f), new Color(.12f,.55f,.28f), new Color(.32f,.08f,.55f),
        new Color(.04f,.62f,.68f), new Color(.12f,.13f,.16f), new Color(.72f,.08f,.32f),
        new Color(.85f,.78f,.48f)
    };

    [MenuItem("Speed Legends/Build 10 Car Garage")]
    public static void BuildGarage()
    {
        const string sourcePath = "Assets/Prefabs/PlayerSportsCar.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath) == null)
        {
            Debug.LogError("Build the Mountain Drive Scene first so the base car prefab exists.");
            return;
        }
        EnsureFolder("Assets/Prefabs/Cars");
        EnsureFolder("Assets/Vehicles");
        var definitions = new VehicleDefinition[Names.Length];

        for (int i = 0; i < Names.Length; i++)
        {
            string prefabPath = "Assets/Prefabs/Cars/" + Names[i].Replace(" ", "") + ".prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(sourcePath);
            root.name = Names[i];
            Material paint = new Material(Shader.Find("Standard"));
            paint.name = Names[i] + " Paint";
            paint.color = Colors[i];
            paint.SetFloat("_Metallic", .72f);
            paint.SetFloat("_Glossiness", .62f);

            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                string n = renderer.gameObject.name;
                if (n.Contains("Body") || n.Contains("Hood") || n.Contains("Lower Sculpted"))
                    renderer.sharedMaterial = paint;
                if (n.Contains("Alloy Hub"))
                {
                    Material alloy = new Material(Shader.Find("Standard"));
                    alloy.name = Names[i] + " Alloy";
                    alloy.color = Color.Lerp(new Color(.28f,.30f,.34f), Colors[i], .28f);
                    alloy.SetFloat("_Metallic", .88f);
                    alloy.SetFloat("_Glossiness", .72f);
                    renderer.sharedMaterial = alloy;
                }
            }

            // Give the garage entries different silhouettes, not only different paint.
            Transform cabin = root.transform.Find("Upper Cabin");
            if (cabin != null)
            {
                float cabinHeight = 0.92f + (i % 4) * .055f;
                float cabinLength = 1.72f + ((i + 1) % 3) * .10f;
                cabin.localScale = new Vector3(1.48f, .55f * cabinHeight, cabinLength);
                cabin.localPosition = new Vector3(0f, 1.18f + (cabinHeight - 1f) * .18f, -.15f);
            }
            Transform spoiler = root.transform.Find("Rear Spoiler Wing");
            if (spoiler != null)
                spoiler.localScale = new Vector3(1.25f + (i % 3) * .15f, .10f, .24f + (i % 2) * .08f);
            Transform splitter = root.transform.Find("Front Splitter");
            if (splitter != null)
                splitter.localScale = new Vector3(1.65f + (i % 3) * .08f, .09f, .32f + (i % 2) * .05f);

            var controller = root.GetComponent<ArcadeVehicleController>();
            if (controller != null)
            {
                var so = new SerializedObject(controller);
                so.FindProperty("maxSpeedKph").floatValue = 190f + i * 16f;
                so.FindProperty("motorForce").floatValue = 7800f + i * 720f;
                so.FindProperty("lateralGrip").floatValue = 4.3f + i * .32f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            string definitionPath = "Assets/Vehicles/" + Names[i].Replace(" ", "") + ".asset";
            var definition = AssetDatabase.LoadAssetAtPath<VehicleDefinition>(definitionPath);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<VehicleDefinition>();
                AssetDatabase.CreateAsset(definition, definitionPath);
            }
            definition.displayName = Names[i];
            definition.prefab = prefab;
            definition.maxSpeedKph = 190f + i * 16f;
            definition.accelerationForce = 7800f + i * 720f;
            definition.handling = 4.3f + i * .32f;
            definition.paintColor = Colors[i];
            EditorUtility.SetDirty(definition);
            definitions[i] = definition;
        }

        const string catalogPath = "Assets/Vehicles/VehicleCatalog.asset";
        var catalog = AssetDatabase.LoadAssetAtPath<VehicleCatalog>(catalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<VehicleCatalog>();
            AssetDatabase.CreateAsset(catalog, catalogPath);
        }
        catalog.vehicles = definitions;
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Speed Legends: created 10 vehicle prefabs and a VehicleCatalog asset. These are procedural prototype models.");
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = path.Substring(0, path.LastIndexOf('/'));
        string folder = path.Substring(path.LastIndexOf('/') + 1);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif