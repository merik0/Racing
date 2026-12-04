using UnityEditor;
using UnityEngine;

/// <summary>Creates a license-free starter vehicle prefab using Unity primitives.</summary>
public static class MRKVehicleFactory
{
    public const string PrefabPath = "Assets/Prefabs/MRK_StarterCar.prefab";

    public static GameObject CreateOrLoadPrefab()
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing)
            return existing;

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
        input.vehicle = controller;

        Material bodyMaterial = CreateMaterial("MRK Car Paint", new Color(0.72f, 0.035f, 0.025f));
        Material glassMaterial = CreateMaterial("MRK Glass", new Color(0.08f, 0.12f, 0.16f));
        Material tireMaterial = CreateMaterial("MRK Tire", new Color(0.035f, 0.035f, 0.04f));

        CreatePart(root.transform, "Body", PrimitiveType.Cube,
            new Vector3(0f, 0.72f, 0f), new Vector3(1.85f, 0.55f, 4.1f), bodyMaterial);
        CreatePart(root.transform, "Cabin", PrimitiveType.Cube,
            new Vector3(0f, 1.17f, -0.25f), new Vector3(1.48f, 0.72f, 1.9f), glassMaterial);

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
