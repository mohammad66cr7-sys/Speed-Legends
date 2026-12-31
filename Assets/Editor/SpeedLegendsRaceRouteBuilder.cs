#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SpeedLegends;

public static class SpeedLegendsRaceRouteBuilder
{
    private static readonly Vector3[][] Routes =
    {
        new Vector3[] { new Vector3(0,2,18),new Vector3(12,3,42),new Vector3(27,5,65),new Vector3(22,8,92),new Vector3(0,10,112),new Vector3(-22,12,135),new Vector3(-28,10,160),new Vector3(-10,7,185),new Vector3(15,5,208),new Vector3(25,4,235) },
        new Vector3[] { new Vector3(-1,2,18),new Vector3(-12,3,40),new Vector3(-25,5,62),new Vector3(-30,8,88),new Vector3(-14,10,112),new Vector3(8,12,134),new Vector3(27,10,158),new Vector3(30,7,183),new Vector3(8,5,208),new Vector3(-22,4,235) },
        new Vector3[] { new Vector3(0,2,18),new Vector3(16,4,38),new Vector3(31,6,60),new Vector3(15,8,84),new Vector3(-12,11,106),new Vector3(-30,13,130),new Vector3(-16,11,155),new Vector3(10,8,180),new Vector3(31,6,207),new Vector3(10,4,235) }
    };
    private static readonly string[] Names = { "ALPINE SPRINT", "FOREST S-CURVE", "RIDGE CHALLENGE" };

    [MenuItem("Speed Legends/Build Three Race Routes")]
    public static void Build()
    {
        const string scenePath = "Assets/Scenes/MountainDrive.unity";
        const string carPath = "Assets/Prefabs/PlayerSportsCar.prefab";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(carPath);
        if (prefab == null || Object.FindObjectOfType<SpeedLegendsBootstrap>() == null) { Debug.LogError("Build Mountain Drive Scene and car prefab first."); return; }
        RemoveOld();
        var managerObject = new GameObject("Three Race Routes");
        var race = managerObject.AddComponent<RaceEventController>();
        var tracker = managerObject.AddComponent<RaceProgressTracker>();
        Set(tracker, "race", race); Set(tracker, "totalCheckpoints", 3);
        var manager = managerObject.AddComponent<RaceRouteManager>();
        var defs = new RaceRouteManager.RouteDefinition[3];
        for (int r = 0; r < Routes.Length; r++)
        {
            var root = new GameObject("Route " + (r + 1) + " - " + Names[r]); root.transform.SetParent(managerObject.transform, false);
            var points = Routes[r]; var waypoints = new Transform[points.Length];
            for (int i = 0; i < points.Length; i++) { var p = new GameObject("Waypoint " + (i + 1)); p.transform.SetParent(root.transform, false); p.transform.position = points[i]; waypoints[i] = p.transform; }
            BuildRoad(root.transform, points, r);
            var opponents = new RaceOpponentAI[3];
            for (int i = 0; i < opponents.Length; i++)
            {
                var rival = (GameObject)PrefabUtility.InstantiatePrefab(prefab); rival.name = "Route " + (r + 1) + " Rival " + (i + 1); rival.transform.SetParent(root.transform, true);
                rival.transform.position = points[0] + new Vector3((i - 1) * 2.3f, 0f, -5f - i * 3f);
                var drivingController = rival.GetComponent<ArcadeVehicleController>(); if (drivingController != null) drivingController.enabled = false;
                var vehicleInput = rival.GetComponent<VehicleInput>(); if (vehicleInput != null) vehicleInput.enabled = false;
                var nitro = rival.GetComponent<NitroController>(); if (nitro != null) nitro.enabled = false;
                var ai = rival.AddComponent<RaceOpponentAI>(); ai.SetWaypoints(waypoints); ai.SetRaceController(race);
                var mobile = rival.GetComponent<MobileButtonInput>(); if (mobile != null) Object.DestroyImmediate(mobile); opponents[i] = ai;
            }
            int[] checkpointIndices = { 2, 5, 8 };
            for (int i = 0; i < checkpointIndices.Length; i++)
            {
                int pi = checkpointIndices[i]; var gate = new GameObject("Route " + (r + 1) + " Checkpoint " + (i + 1)); gate.transform.SetParent(root.transform, false); gate.transform.position = points[pi];
                gate.transform.rotation = Quaternion.LookRotation((points[Mathf.Min(pi + 1, points.Length - 1)] - points[Mathf.Max(0, pi - 1)]).normalized);
                var box = gate.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(13f, 8f, 3f);
                var trigger = gate.AddComponent<RaceCheckpointTrigger>(); Set(trigger, "tracker", tracker); Set(trigger, "checkpointIndex", i);
            }
            var finish = new GameObject("Route " + (r + 1) + " Finish"); finish.transform.SetParent(root.transform, false); finish.transform.position = points[points.Length - 1];
            var finishBox = finish.AddComponent<BoxCollider>(); finishBox.isTrigger = true; finishBox.size = new Vector3(14f, 8f, 4f);
            var finishTrigger = finish.AddComponent<RaceFinishTrigger>(); Set(finishTrigger, "tracker", tracker);
            defs[r] = new RaceRouteManager.RouteDefinition { displayName = Names[r], routeRoot = root, waypoints = waypoints, opponents = opponents }; root.SetActive(r == 0);
        }
        manager.Configure(defs, tracker);
        var hud = new GameObject("Race HUD Controller").AddComponent<RaceHUDController>(); Set(hud, "race", race); Set(hud, "progress", tracker);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        Debug.Log("Three race route configurations, checkpoint gates and AI groups generated. Validate intersections and collider placement in Play Mode.");
    }
    private static void BuildRoad(Transform parent, Vector3[] points, int routeIndex)
    {
        const float width = 9f; var vertices = new Vector3[points.Length * 2]; var triangles = new int[(points.Length - 1) * 6];
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 tangent = i == points.Length - 1 ? points[i] - points[i - 1] : points[i + 1] - points[i];
            Vector3 side = Vector3.Cross(Vector3.up, tangent.normalized).normalized * width * .5f;
            vertices[i * 2] = points[i] - side + Vector3.up * .06f; vertices[i * 2 + 1] = points[i] + side + Vector3.up * .06f;
            if (i < points.Length - 1) { int t = i * 6, v = i * 2; triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1; triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3; }
        }
        var mesh = new Mesh { name = Names[routeIndex] + " Road Mesh" }; mesh.vertices = vertices; mesh.triangles = triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        var go = new GameObject(Names[routeIndex] + " Asphalt"); go.transform.SetParent(parent, false); go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>(); var mat = new Material(Shader.Find("Standard"));
        mat.color = routeIndex == 0 ? new Color(.12f,.13f,.14f) : routeIndex == 1 ? new Color(.15f,.14f,.13f) : new Color(.10f,.12f,.15f);
        mat.SetFloat("_Metallic", .08f); mat.SetFloat("_Glossiness", .18f); renderer.sharedMaterial = mat; go.AddComponent<MeshCollider>().sharedMesh = mesh;
    }
    private static void RemoveOld()
    {
        var old = GameObject.Find("Three Race Routes"); if (old != null) Object.DestroyImmediate(old);
        var oldHud = GameObject.Find("Race HUD Controller"); if (oldHud != null) Object.DestroyImmediate(oldHud);
        var oldRace = GameObject.Find("Race Event"); if (oldRace != null) Object.DestroyImmediate(oldRace);
    }
    private static void Set(Object target, string field, Object value) { var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    private static void Set(Object target, string field, int value) { var so = new SerializedObject(target); so.FindProperty(field).intValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
}
#endif