#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SpeedLegends;

public static class SpeedLegendsSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/MountainDrive.unity";
    private const string PrefabPath = "Assets/Prefabs/PlayerSportsCar.prefab";

    [MenuItem("Speed Legends/Build Mountain Drive Scene")]
    public static void BuildScene()
    {
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Prefabs");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material roadMat = MakeMaterial("Road Asphalt", new Color(0.105f, 0.115f, 0.125f), 0.05f);
        Material groundMat = MakeMaterial("Mountain Ground", new Color(0.19f, 0.27f, 0.16f), 0f);
        Material rockMat = MakeMaterial("Rock", new Color(0.31f, 0.33f, 0.34f), 0f);
        Material lineMat = MakeMaterial("Road Marking", new Color(0.92f, 0.88f, 0.68f), 0f);
        Material railMat = MakeMaterial("Safety Barrier", new Color(0.72f, 0.75f, 0.78f), 0.55f);
        Material trunkMat = MakeMaterial("Tree Trunk", new Color(0.22f, 0.12f, 0.07f), 0f);
        Material leafMat = MakeMaterial("Pine Foliage", new Color(0.08f, 0.23f, 0.13f), 0f);

        var world = new GameObject("Mountain Environment");
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Large Mountain Valley Ground";
        ground.transform.SetParent(world.transform);
        ground.transform.position = new Vector3(0f, -1.2f, 90f);
        ground.transform.localScale = new Vector3(35f, 1f, 35f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        Vector3[] route =
        {
            new Vector3(0, 2, -15), new Vector3(0, 2, 18), new Vector3(12, 3, 42),
            new Vector3(27, 5, 65), new Vector3(22, 8, 92), new Vector3(0, 10, 112),
            new Vector3(-22, 12, 135), new Vector3(-28, 10, 160), new Vector3(-10, 7, 185),
            new Vector3(15, 5, 208), new Vector3(25, 4, 235)
        };
        List<Vector3> roadPoints = SampleRoute(route, 8);
        BuildRoad(world.transform, roadPoints, 10f, roadMat);
        BuildRoadMarkings(world.transform, roadPoints, lineMat);
        BuildBarriers(world.transform, roadPoints, railMat);

        for (int i = 0; i < 16; i++)
        {
            float z = -10f + i * 12f;
            float side = (i % 2 == 0) ? -1f : 1f;
            CreateMountain(world.transform, new Vector3(side * (48f + (i % 4) * 8f), 10f + (i % 3) * 4f, z + 30f),
                new Vector3(38f + (i % 3) * 8f, 24f + (i % 4) * 7f, 45f), rockMat);
        }

        for (int i = 0; i < 72; i++)
        {
            float z = -8f + (i * 2.9f);
            float side = (i % 2 == 0) ? -1f : 1f;
            float x = side * (15f + (i % 7) * 2.2f);
            CreatePine(world.transform, new Vector3(x, 0f, z), trunkMat, leafMat, 0.85f + (i % 4) * 0.12f);
        }

        Material signMat = MakeMaterial("Road Sign Yellow", new Color(0.95f, 0.68f, 0.08f), 0.1f);
        Material signBackMat = MakeMaterial("Road Sign Back", new Color(0.12f, 0.14f, 0.16f), 0.25f);
        for (int i = 0; i < 7; i++)
        {
            float z = 22f + i * 30f;
            float side = (i % 2 == 0) ? -1f : 1f;
            Vector3 position = new Vector3(side * 7.4f, 0f, z);
            CreateRoadSign(world.transform, position, side, signMat, signBackMat);
        }

        for (int i = 0; i < 28; i++)
        {
            float z = -2f + i * 6.7f;
            float side = (i % 2 == 0) ? -1f : 1f;
            float x = side * (9.5f + (i % 3) * 1.1f);
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Roadside Boulder";
            rock.transform.SetParent(world.transform);
            rock.transform.position = new Vector3(x, 0.1f, z);
            rock.transform.localScale = new Vector3(1.2f + (i % 3) * .35f, .65f + (i % 2) * .2f, 1.1f);
            rock.GetComponent<Renderer>().sharedMaterial = rockMat;
            Object.DestroyImmediate(rock.GetComponent<Collider>());
        }

        var car = CreateCarPrefab(roadMat);
        PrefabUtility.SaveAsPrefabAsset(car, PrefabPath);
        Object.DestroyImmediate(car);

        var spawn = new GameObject("Player Spawn");
        spawn.transform.position = new Vector3(0f, 1.9f, -8f);
        spawn.transform.rotation = Quaternion.identity;

        var cameraObject = new GameObject("Main Camera");
        var cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        var cameraRig = cameraObject.AddComponent<VehicleCameraRig>();
        SetObjectReference(cameraRig, "controlledCamera", cam);

        var manager = new GameObject("Game Manager");
        manager.AddComponent<MobilePerformanceProfile>();
        manager.AddComponent<MobileQualityConfigurator>();
        var bootstrap = manager.AddComponent<SpeedLegendsBootstrap>();
        SetObjectReference(bootstrap, "playerVehiclePrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
        SetObjectReference(bootstrap, "spawnPoint", spawn.transform);
        SetObjectReference(bootstrap, "cameraRig", cameraRig);

        var lightObject = new GameObject("Sun Light");
        var sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.48f, 0.53f, 0.62f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.62f, 0.69f, 0.75f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.006f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        Debug.Log("Speed Legends: Mountain Drive scene and player car prefab generated. Review lighting and physics in Unity before device testing.");
    }

    private static GameObject CreateCarPrefab(Material fallback)
    {
        var root = new GameObject("SL Sports Car");
        var body = root.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = 0.04f;
        body.angularDrag = 1.8f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        var collider = root.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.72f, 0f);
        collider.size = new Vector3(1.85f, 0.85f, 4.1f);

        Material paint = MakeMaterial("Sports Car Metallic Paint", new Color(0.72f, 0.035f, 0.025f), 0.72f);
        Material glass = MakeMaterial("Dark Window Glass", new Color(0.045f, 0.075f, 0.09f), 0.6f);
        Material rubber = MakeMaterial("Tire Rubber", new Color(0.025f, 0.027f, 0.03f), 0f);
        Material rim = MakeMaterial("Wheel Alloy", new Color(0.55f, 0.58f, 0.62f), 0.8f);
        Material darkTrim = MakeMaterial("Carbon Fibre Trim", new Color(0.025f, 0.03f, 0.04f), 0.35f);
        Material headlamp = MakeEmissiveMaterial("LED Headlights", new Color(0.72f, 0.9f, 1f));
        Material tailLamp = MakeEmissiveMaterial("Red Tail Lights", new Color(1f, 0.025f, 0.012f));

        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Lower Sculpted Body", new Vector3(0f, 0.72f, 0f), new Vector3(1.8f, 0.55f, 4f), paint);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Upper Cabin", new Vector3(0f, 1.18f, -0.15f), new Vector3(1.48f, 0.55f, 1.8f), glass);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Long Front Hood", new Vector3(0f, 0.95f, 1.25f), new Vector3(1.65f, 0.16f, 1.1f), paint);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Front Splitter", new Vector3(0f, 0.43f, 2.13f), new Vector3(1.82f, 0.09f, 0.38f), darkTrim);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Rear Diffuser", new Vector3(0f, 0.43f, -2.12f), new Vector3(1.65f, 0.12f, 0.32f), darkTrim);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Front Grille", new Vector3(0f, 0.63f, 2.105f), new Vector3(0.82f, 0.18f, 0.035f), darkTrim);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Rear Spoiler Wing", new Vector3(0f, 1.25f, -1.82f), new Vector3(1.55f, 0.10f, 0.32f), darkTrim);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Spoiler Support L", new Vector3(-0.48f, 1.12f, -1.82f), new Vector3(0.08f, 0.22f, 0.10f), rim);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Spoiler Support R", new Vector3(0.48f, 1.12f, -1.82f), new Vector3(0.08f, 0.22f, 0.10f), rim);
        var tailLightRenderers = new Renderer[2];
        int tailLightIndex = 0;
        for (int side = -1; side <= 1; side += 2)
        {
            CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "LED Headlamp", new Vector3(side * 0.62f, 0.83f, 2.045f), new Vector3(0.42f, 0.13f, 0.045f), headlamp);
            var tailLight = CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Tail Lamp", new Vector3(side * 0.62f, 0.82f, -2.045f), new Vector3(0.44f, 0.12f, 0.045f), tailLamp);
            tailLightRenderers[tailLightIndex++] = tailLight.GetComponent<Renderer>();
            CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Side Skirt", new Vector3(side * 0.88f, 0.48f, 0f), new Vector3(0.12f, 0.18f, 2.75f), darkTrim);
            CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Side Mirror", new Vector3(side * 0.82f, 1.22f, 0.62f), new Vector3(0.25f, 0.12f, 0.22f), darkTrim);
        }
        var wheelColliders = new WheelCollider[4];
        var wheelVisuals = new Transform[4];
        int wheelIndex = 0;
        for (int axle = 1; axle >= -1; axle -= 2)
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 wheelPosition = new Vector3(side * 0.96f, 0.48f, axle * 1.28f);
            var wheel = CreatePrimitiveChild(root.transform, PrimitiveType.Cylinder,
                (axle > 0 ? "Front " : "Rear ") + (side < 0 ? "Left Wheel" : "Right Wheel"),
                wheelPosition, new Vector3(0.58f, 0.2f, 0.58f), rubber);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            CreatePrimitiveChild(wheel.transform, PrimitiveType.Cylinder, "Alloy Hub",
                Vector3.zero, new Vector3(0.62f, 1.03f, 0.62f), rim);

            var wheelObject = new GameObject((axle > 0 ? "Front " : "Rear ") + (side < 0 ? "Left" : "Right") + " WheelCollider");
            wheelObject.transform.SetParent(root.transform, false);
            wheelObject.transform.localPosition = wheelPosition;
            wheelObject.transform.localRotation = Quaternion.identity;
            var wheelCollider = wheelObject.AddComponent<WheelCollider>();
            wheelCollider.radius = 0.34f;
            wheelCollider.suspensionDistance = 0.20f;
            wheelCollider.mass = 28f;
            wheelCollider.wheelDampingRate = 1.1f;
            JointSpring spring = wheelCollider.suspensionSpring;
            spring.spring = 36000f;
            spring.damper = 4500f;
            spring.targetPosition = 0.52f;
            wheelCollider.suspensionSpring = spring;
            WheelFrictionCurve forwardFriction = wheelCollider.forwardFriction;
            forwardFriction.extremumSlip = 0.4f;
            forwardFriction.extremumValue = 1.15f;
            forwardFriction.asymptoteSlip = 0.8f;
            forwardFriction.asymptoteValue = 0.8f;
            forwardFriction.stiffness = 1.25f;
            wheelCollider.forwardFriction = forwardFriction;
            WheelFrictionCurve sidewaysFriction = wheelCollider.sidewaysFriction;
            sidewaysFriction.extremumSlip = 0.25f;
            sidewaysFriction.extremumValue = 1.0f;
            sidewaysFriction.asymptoteSlip = 0.5f;
            sidewaysFriction.asymptoteValue = 0.75f;
            sidewaysFriction.stiffness = 1.45f;
            wheelCollider.sidewaysFriction = sidewaysFriction;

            wheelColliders[wheelIndex] = wheelCollider;
            wheelVisuals[wheelIndex] = wheel.transform;
            wheelIndex++;
        }
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Front Bumper", new Vector3(0f, 0.52f, 2.02f), new Vector3(1.7f, 0.18f, 0.18f), rim);
        CreatePrimitiveChild(root.transform, PrimitiveType.Cube, "Rear Bumper", new Vector3(0f, 0.52f, -2.02f), new Vector3(1.7f, 0.18f, 0.18f), rim);

        var input = root.AddComponent<VehicleInput>();
        var mobile = root.AddComponent<MobileButtonInput>();
        SetObjectReference(mobile, "vehicleInput", input);
        var controller = root.AddComponent<ArcadeVehicleController>();
        SetObjectArrayReference(controller, "wheelColliders", wheelColliders);
        SetObjectArrayReference(controller, "wheelVisuals", wheelVisuals);
        var nitro = root.AddComponent<NitroController>();
        SetObjectReference(nitro, "vehicle", controller);
        SetObjectReference(nitro, "input", input);
        root.AddComponent<NitroVisualEffects>();
        var brakeLights = root.AddComponent<VehicleBrakeLights>();
        SetObjectArrayReference(brakeLights, "tailLightRenderers", tailLightRenderers);
        root.AddComponent<VehicleAudioFeedback>();
        root.AddComponent<ProceduralVehicleAudio>();
        return root;
    }

    private static void BuildRoad(Transform parent, List<Vector3> points, float width, Material material)
    {
        var vertices = new Vector3[points.Count * 2];
        var triangles = new int[(points.Count - 1) * 6];
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 tangent = i == points.Count - 1 ? points[i] - points[i - 1] : points[i + 1] - points[i];
            Vector3 side = Vector3.Cross(Vector3.up, tangent.normalized).normalized * width * 0.5f;
            vertices[i * 2] = points[i] - side + Vector3.up * 0.05f;
            vertices[i * 2 + 1] = points[i] + side + Vector3.up * 0.05f;
            if (i < points.Count - 1)
            {
                int t = i * 6, v = i * 2;
                triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            }
        }
        var mesh = new Mesh { name = "Mountain Road Mesh" };
        mesh.vertices = vertices; mesh.triangles = triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        var road = new GameObject("Winding Asphalt Road");
        road.transform.SetParent(parent);
        var filter = road.AddComponent<MeshFilter>(); filter.sharedMesh = mesh;
        var renderer = road.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material;
        var meshCollider = road.AddComponent<MeshCollider>(); meshCollider.sharedMesh = mesh;
    }

    private static void BuildRoadMarkings(Transform parent, List<Vector3> points, Material material)
    {
        for (int i = 0; i < points.Count - 1; i += 2)
        {
            Vector3 mid = (points[i] + points[i + 1]) * 0.5f + Vector3.up * 0.09f;
            Vector3 dir = points[i + 1] - points[i];
            var mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "Center Road Marking";
            mark.transform.SetParent(parent);
            mark.transform.position = mid;
            mark.transform.rotation = Quaternion.LookRotation(dir);
            mark.transform.localScale = new Vector3(0.16f, 0.025f, dir.magnitude * 0.42f);
            mark.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(mark.GetComponent<Collider>());
        }
    }

    private static void BuildBarriers(Transform parent, List<Vector3> points, Material material)
    {
        for (int i = 0; i < points.Count - 1; i += 2)
        {
            Vector3 direction = points[i + 1] - points[i];
            Vector3 side = Vector3.Cross(Vector3.up, direction.normalized) * 5.4f;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 a = points[i] + side * sign + Vector3.up * 0.8f;
                Vector3 b = points[i + 1] + side * sign + Vector3.up * 0.8f;
                Vector3 delta = b - a;
                var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.name = "Road Safety Barrier";
                rail.transform.SetParent(parent);
                rail.transform.position = (a + b) * 0.5f;
                rail.transform.rotation = Quaternion.LookRotation(delta);
                rail.transform.localScale = new Vector3(0.18f, 0.28f, delta.magnitude);
                rail.GetComponent<Renderer>().sharedMaterial = material;
            }
        }
    }

    private static void CreateMountain(Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var mountain = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mountain.name = "Distant Mountain Rock";
        mountain.transform.SetParent(parent);
        mountain.transform.position = position;
        mountain.transform.localScale = scale;
        mountain.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(mountain.GetComponent<Collider>());
    }

    private static void CreatePine(Transform parent, Vector3 position, Material trunk, Material leaves, float scale)
    {
        var tree = new GameObject("Pine Tree");
        tree.transform.SetParent(parent);
        tree.transform.position = position;
        tree.transform.localScale = Vector3.one * scale;
        GameObject trunkObject = CreatePrimitiveChild(tree.transform, PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.1f, 0f), new Vector3(0.22f, 1.1f, 0.22f), trunk);
        // Decorative tree trunks do not need physics colliders; removing them reduces mobile collision work.
        Collider trunkCollider = trunkObject.GetComponent<Collider>();
        if (trunkCollider != null) Object.DestroyImmediate(trunkCollider);
        CreateCone(tree.transform, "Pine Crown", new Vector3(0f, 2.7f, 0f), new Vector3(1.35f, 2.5f, 1.35f), leaves);
    }


    private static GameObject CreateCone(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material material)
    {
        const int segments = 12;
        var vertices = new Vector3[segments + 1];
        var triangles = new int[segments * 3];
        vertices[0] = new Vector3(0f, 0.5f, 0f);
        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, -0.5f, Mathf.Sin(angle) * 0.5f);
            int t = i * 3;
            triangles[t] = 0;
            triangles[t + 1] = i + 1;
            triangles[t + 2] = ((i + 1) % segments) + 1;
        }
        var mesh = new Mesh { name = "Procedural Pine Cone" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = material;
        return go;
    }

    private static GameObject CreatePrimitiveChild(Transform parent, PrimitiveType type, string name, Vector3 localPos, Vector3 localScale, Material material)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static List<Vector3> SampleRoute(Vector3[] anchors, int steps)
    {
        var result = new List<Vector3>();
        for (int i = 0; i < anchors.Length - 1; i++)
        {
            Vector3 p0 = anchors[Mathf.Max(i - 1, 0)];
            Vector3 p1 = anchors[i];
            Vector3 p2 = anchors[i + 1];
            Vector3 p3 = anchors[Mathf.Min(i + 2, anchors.Length - 1)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps;
                result.Add(0.5f * ((2f * p1) + (-p0 + p2) * t +
                    (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t +
                    (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t));
            }
        }
        result.Add(anchors[anchors.Length - 1]);
        return result;
    }

    private static Material MakeEmissiveMaterial(string name, Color color)
    {
        var material = MakeMaterial(name, color, 0.15f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * 1.8f);
        return material;
    }

    private static Material MakeMaterial(string name, Color color, float metallic)
    {
        Shader shader = Shader.Find("Standard");
        var material = new Material(shader) { name = name, color = color };
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Glossiness", 0.55f);
        return material;
    }

    private static void SetObjectReference(Object target, string fieldName, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(fieldName).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObjectArrayReference(Object target, string fieldName, Object[] values)
    {
        var serialized = new SerializedObject(target);
        var property = serialized.FindProperty(fieldName);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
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