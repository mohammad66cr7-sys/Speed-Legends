#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SpeedLegends;

public static class SpeedLegendsRaceSetup
{
    [MenuItem("Speed Legends/Install Race Event")]
    public static void Install()
    {
        const string scenePath = "Assets/Scenes/MountainDrive.unity";
        const string carPath = "Assets/Prefabs/PlayerSportsCar.prefab";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(carPath);
        var bootstrap = Object.FindObjectOfType<SpeedLegendsBootstrap>();
        if (prefab == null || bootstrap == null)
        {
            Debug.LogError("Build Mountain Drive Scene before installing race event.");
            return;
        }

        DestroyGeneratedRaceObjects();

        var raceObject = new GameObject("Race Event");
        var race = raceObject.AddComponent<RaceEventController>();
        var tracker = raceObject.AddComponent<RaceProgressTracker>();
        Set(tracker, "race", race);
        Set(tracker, "totalCheckpoints", 3);

        Vector3[] route =
        {
            new Vector3(0,2,18), new Vector3(12,3,42), new Vector3(27,5,65),
            new Vector3(22,8,92), new Vector3(0,10,112), new Vector3(-22,12,135),
            new Vector3(-28,10,160), new Vector3(-10,7,185), new Vector3(15,5,208),
            new Vector3(25,4,235)
        };
        var waypointRoot = new GameObject("Race AI Waypoints");
        Transform[] waypoints = new Transform[route.Length];
        for(int i=0;i<route.Length;i++)
        {
            var point=new GameObject("Waypoint "+(i+1));
            point.transform.SetParent(waypointRoot.transform);
            point.transform.position=route[i];
            waypoints[i]=point.transform;
        }

        for(int i=0;i<3;i++)
        {
            var opponent=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            opponent.name="AI Rival "+(i+1);
            opponent.transform.position=new Vector3((i-1)*2.5f,1.9f,-13f-i*4f);
            var ai=opponent.AddComponent<RaceOpponentAI>();
            ai.SetWaypoints(waypoints);
            ai.SetRaceController(race);
            var mobile=opponent.GetComponent<MobileButtonInput>();
            if(mobile!=null) Object.DestroyImmediate(mobile);
        }

        Vector3[] checkpointPositions = { new Vector3(18,4,55), new Vector3(0,9,125), new Vector3(0,7,190) };
        for(int i=0;i<checkpointPositions.Length;i++)
        {
            var gate=new GameObject("Race Checkpoint "+(i+1));
            gate.transform.position=checkpointPositions[i];
            var box=gate.AddComponent<BoxCollider>();
            box.isTrigger=true; box.size=new Vector3(13f,8f,3f);
            var trigger=gate.AddComponent<RaceCheckpointTrigger>();
            Set(trigger,"tracker",tracker); Set(trigger,"checkpointIndex",i);
        }
        var finish=new GameObject("Race Finish Line");
        finish.transform.position=new Vector3(25,4,235);
        var finishBox=finish.AddComponent<BoxCollider>();
        finishBox.isTrigger=true; finishBox.size=new Vector3(14f,8f,3f);
        var finishTrigger=finish.AddComponent<RaceFinishTrigger>();
        Set(finishTrigger,"tracker",tracker);

        var hud=new GameObject("Race HUD Controller").AddComponent<RaceHUDController>();
        Set(hud,"race",race); Set(hud,"progress",tracker);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Race event installed with three AI rivals, three checkpoints and finish line. Review the placements in Unity.");
    }


    private static void DestroyGeneratedRaceObjects()
    {
        string[] names =
        {
            "Race Event", "Race AI Waypoints", "AI Rival 1", "AI Rival 2", "AI Rival 3",
            "Race Checkpoint 1", "Race Checkpoint 2", "Race Checkpoint 3",
            "Race Finish Line", "Race HUD Controller"
        };
        foreach (string name in names)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null) Object.DestroyImmediate(existing);
        }
    }

    private static void Set(Object target,string field,Object value)
    {
        var so=new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue=value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Set(Object target,string field,int value)
    {
        var so=new SerializedObject(target);
        so.FindProperty(field).intValue=value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif