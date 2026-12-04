using UnityEditor;
using UnityEngine;

/// <summary>Creates a license-free starter vehicle prefab using Unity primitives.</summary>
public static class MRKVehicleFactory
{
    public const string PrefabPath = "Assets/Prefabs/MRK_StarterCar.prefab";

    public static GameObject CreateOrLoadPrefab()
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing && !AssetDatabase.DeleteAsset(PrefabPath))
        {
            Debug.LogError("MRK Racing: Could not replace the generated starter car prefab.");
            return existing;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        GameObject root = new GameObject("MRK Starter Car");
        root.AddComponent<Rigidbody>().mass = 1250f;
        BoxCollider chassis = root.AddComponent<BoxCollider>();
        chassis.center = new Vector3(0f, 0.72f, 0f);
        chassis.size = new Vector3(1.85f, 0.55f, 4.1f);
        VehicleController controller = root.AddComponent<VehicleController>();
        DriveInputAggregator input = root.AddComponent<DriveInputAggregator>();
        root.AddComponent<VehicleRecovery>();
        root.AddComponent<VehicleEngineAudio>();
        root.AddComponent<VehicleBrakeLights>();
        input.vehicle = controller;

        Material bodyMaterial = CreateMaterial("MRK Car Paint", new Color(0.72f, 0.035f, 0.025f));
        Material glassMaterial = CreateMaterial("MRK Glass", new Color(0.08f, 0.12f, 0.16f));
        Material tireMaterial = CreateMaterial("MRK Tire", new Color(0.035f, 0.035f, 0.04f));
        Material trimMaterial = CreateMaterial("MRK Dark Trim", new Color(0.025f, 0.03f, 0.04f));
        Material metalMaterial = CreateMaterial("MRK Alloy", new Color(0.48f, 0.52f, 0.56f));
        Material lampMaterial = CreateMaterial("MRK Headlights", new Color(0.78f, 0.9f, 1f));
        Material tailMaterial = CreateMaterial("MRK Tail Lights", new Color(0.85f, 0.018f, 0.012f));
        if (tailMaterial.HasProperty("_EmissionColor"))
        {
            tailMaterial.EnableKeyword("_EMISSION");
            tailMaterial.SetColor("_EmissionColor", new Color(0.35f, 0.008f, 0.004f));
        }
        Material accentMaterial = CreateMaterial("MRK Racing Accent", new Color(0.96f, 0.68f, 0.035f));

        CreatePart(root.transform, "Body", PrimitiveType.Cube,
            new Vector3(0f, 0.72f, 0f), new Vector3(1.85f, 0.55f, 4.1f), bodyMaterial);
        CreatePart(root.transform, "Cabin", PrimitiveType.Cube,
            new Vector3(0f, 1.17f, -0.25f), new Vector3(1.48f, 0.72f, 1.9f), glassMaterial);
        CreateSportDetails(root.transform, trimMaterial, lampMaterial, tailMaterial, accentMaterial);

        WheelCollider[] colliders = new WheelCollider[4];
        Transform[] meshes = new Transform[4];
        Vector3[] positions =
        {
            new Vector3(-0.96f, 0.38f, 1.28f),
            new Vector3( 0.96f, 0.38f, 1.28f),
            new Vector3(-0.96f, 0.38f,-1.28f),
            new Vector3( 0.96f, 0.38f,-1.28f)
        };
        string[] names = { "Front Left", "Front Right", "Rear Left", "Rear Right" };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject wheelObject = new GameObject(names[i] + " WheelCollider");
            wheelObject.transform.SetParent(root.transform, false);
            wheelObject.transform.localPosition = positions[i];
            WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
            wheel.radius = 0.38f;
            wheel.suspensionDistance = 0.2f;
            wheel.mass = 22f;
            wheel.forceAppPointDistance = 0.15f;
            JointSpring spring = wheel.suspensionSpring;
            spring.spring = 35000f;
            spring.damper = 4500f;
            wheel.suspensionSpring = spring;
            wheel.forwardFriction = MakeFriction(1.15f, 1.0f);
            wheel.sidewaysFriction = MakeFriction(1.25f, 1.0f);
            colliders[i] = wheel;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = names[i] + " Tire";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = positions[i];
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            visual.transform.localScale = new Vector3(0.76f, 0.19f, 0.76f);
            visual.GetComponent<Renderer>().sharedMaterial = tireMaterial;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            meshes[i] = visual.transform;
            CreateWheelRims(visual.transform, metalMaterial, trimMaterial, accentMaterial);
        }

        controller.frontLeft = colliders[0];
        controller.frontRight = colliders[1];
        controller.rearLeft = colliders[2];
        controller.rearRight = colliders[3];
        controller.frontLeftMesh = meshes[0];
        controller.frontRightMesh = meshes[1];
        controller.rearLeftMesh = meshes[2];
        controller.rearRightMesh = meshes[3];

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return prefab;
    }

    private static void CreateSportDetails(Transform root, Material trim, Material headlamp,
        Material taillamp, Material accent)
    {
        // Front fascia, rear diffuser and side skirts give the simple starter
        // body a more recognizable sports-car silhouette.
        CreatePart(root, "Front Lower Bumper", PrimitiveType.Cube,
            new Vector3(0f, 0.48f, 2.02f), new Vector3(1.92f, 0.2f, 0.22f), trim);
        CreatePart(root, "Rear Diffuser", PrimitiveType.Cube,
            new Vector3(0f, 0.43f, -2.02f), new Vector3(1.82f, 0.22f, 0.24f), trim);
        CreatePart(root, "Left Side Skirt", PrimitiveType.Cube,
            new Vector3(-0.91f, 0.48f, 0f), new Vector3(0.12f, 0.2f, 2.85f), trim);
        CreatePart(root, "Right Side Skirt", PrimitiveType.Cube,
            new Vector3(0.91f, 0.48f, 0f), new Vector3(0.12f, 0.2f, 2.85f), trim);

        // Distinct front and rear light clusters.
        CreatePart(root, "Left Headlamp", PrimitiveType.Cube,
            new Vector3(-0.62f, 0.82f, 2.055f), new Vector3(0.42f, 0.16f, 0.045f), headlamp);
        CreatePart(root, "Right Headlamp", PrimitiveType.Cube,
            new Vector3(0.62f, 0.82f, 2.055f), new Vector3(0.42f, 0.16f, 0.045f), headlamp);
        CreatePart(root, "Left Tail Lamp", PrimitiveType.Cube,
            new Vector3(-0.62f, 0.83f, -2.055f), new Vector3(0.48f, 0.14f, 0.045f), taillamp);
        CreatePart(root, "Right Tail Lamp", PrimitiveType.Cube,
            new Vector3(0.62f, 0.83f, -2.055f), new Vector3(0.48f, 0.14f, 0.045f), taillamp);

        // Mirrors and a low rear wing add detail without expensive geometry.
        CreatePart(root, "Left Mirror Stem", PrimitiveType.Cube,
            new Vector3(-0.82f, 1.18f, 0.52f), new Vector3(0.18f, 0.08f, 0.16f), trim);
        CreatePart(root, "Right Mirror Stem", PrimitiveType.Cube,
            new Vector3(0.82f, 1.18f, 0.52f), new Vector3(0.18f, 0.08f, 0.16f), trim);
        CreatePart(root, "Rear Wing", PrimitiveType.Cube,
            new Vector3(0f, 1.25f, -1.72f), new Vector3(1.72f, 0.09f, 0.3f), trim);
        CreatePart(root, "Rear Wing Accent", PrimitiveType.Cube,
            new Vector3(0f, 1.305f, -1.72f), new Vector3(1.52f, 0.025f, 0.22f), accent);

        // A slim hood stripe makes the front of the car easy to read from
        // the chase camera while keeping the paintwork restrained.
        CreatePart(root, "Hood Racing Stripe", PrimitiveType.Cube,
            new Vector3(0f, 1.002f, 1.28f), new Vector3(0.12f, 0.018f, 1.1f), accent);
        CreatePart(root, "Roof Racing Stripe", PrimitiveType.Cube,
            new Vector3(0f, 1.535f, -0.22f), new Vector3(0.1f, 0.018f, 1.52f), accent);

        CreatePart(root, "Left Exhaust", PrimitiveType.Cylinder,
            new Vector3(-0.56f, 0.46f, -2.12f), new Vector3(0.13f, 0.055f, 0.13f), trim)
            .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        CreatePart(root, "Right Exhaust", PrimitiveType.Cylinder,
            new Vector3(0.56f, 0.46f, -2.12f), new Vector3(0.13f, 0.055f, 0.13f), trim)
            .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
    }

    private static void CreateWheelRims(Transform tire, Material alloy, Material dark, Material accent)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name = side < 0 ? "Inner Alloy Rim" : "Outer Alloy Rim";
            rim.transform.SetParent(tire, false);
            rim.transform.localPosition = new Vector3(0f, side * 0.83f, 0f);
            rim.transform.localRotation = Quaternion.identity;
            rim.transform.localScale = new Vector3(0.52f, 0.22f, 0.52f);
            rim.GetComponent<Renderer>().sharedMaterial = alloy;
            Object.DestroyImmediate(rim.GetComponent<Collider>());

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "Wheel Center Cap";
            hub.transform.SetParent(rim.transform, false);
            hub.transform.localPosition = Vector3.zero;
            hub.transform.localRotation = Quaternion.identity;
            hub.transform.localScale = new Vector3(0.24f, 0.22f, 0.24f);
            hub.GetComponent<Renderer>().sharedMaterial = side < 0 ? dark : accent;
            Object.DestroyImmediate(hub.GetComponent<Collider>());
        }
    }

    private static GameObject CreatePart(Transform parent, string partName, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        return part;
    }

    private static WheelFrictionCurve MakeFriction(float stiffness, float extremum)
    {
        return new WheelFrictionCurve
        {
            extremumSlip = 0.4f,
            extremumValue = extremum,
            asymptoteSlip = 0.8f,
            asymptoteValue = 0.75f,
            stiffness = stiffness
        };
    }

    private static Material CreateMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader) { name = materialName, color = color };
        return material;
    }
}
