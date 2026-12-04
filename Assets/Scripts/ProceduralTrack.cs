using UnityEngine;

/// <summary>
/// Builds a self-contained oval circuit at runtime so the project has a drivable
/// track without relying on unlicensed external model packs.
/// </summary>
[DisallowMultipleComponent]
public class ProceduralTrack : MonoBehaviour
{
    [Header("Circuit dimensions")]
    [Min(30f)] public float radiusX = 78f;
    [Min(20f)] public float radiusZ = 48f;
    [Min(6f)] public float roadWidth = 13f;
    [Range(48, 256)] public int segments = 160;

    [Header("Track details")]
    [Min(0.2f)] public float barrierHeight = 1.25f;
    [Min(0.2f)] public float barrierThickness = 0.7f;
    public bool generateOnStart = true;

    private Material grassMaterial;
    private Material asphaltMaterial;
    private Material barrierLightMaterial;
    private Material barrierRedMaterial;
    private Material markingMaterial;

    private void Start()
    {
        if (generateOnStart)
            GenerateTrack();
    }

    [ContextMenu("Generate Track")]
    public void GenerateTrack()
    {
        grassMaterial = MakeMaterial("MRK Grass", new Color(0.16f, 0.28f, 0.13f));
        asphaltMaterial = MakeMaterial("MRK Asphalt", new Color(0.12f, 0.13f, 0.14f));
        barrierLightMaterial = MakeMaterial("MRK Barrier Light", new Color(0.82f, 0.84f, 0.86f));
        barrierRedMaterial = MakeMaterial("MRK Barrier Red", new Color(0.72f, 0.12f, 0.1f));
        markingMaterial = MakeMaterial("MRK Track Marking", new Color(0.92f, 0.9f, 0.72f));

        Transform oldTrack = transform.Find("Generated Circuit");
        if (oldTrack)
        {
            if (Application.isPlaying) Destroy(oldTrack.gameObject);
            else DestroyImmediate(oldTrack.gameObject);
        }

        GameObject root = new GameObject("Generated Circuit");
        root.transform.SetParent(transform, false);
        CreateGround(root.transform);
        CreateRoad(root.transform);
        CreateBarriers(root.transform);
        CreateEdgeLines(root.transform);
        CreateStartFinishMarking(root.transform);
        CreateRaceGates(root.transform);
    }

    private void CreateGround(Transform parent)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Grass Runoff";
        ground.transform.SetParent(parent, false);
        ground.transform.localPosition = new Vector3(0f, -0.12f, 0f);
        ground.transform.localScale = new Vector3(22f, 1f, 15f);
        ground.GetComponent<Renderer>().sharedMaterial = grassMaterial;
    }

    private void CreateRoad(Transform parent)
    {
        int count = Mathf.Max(48, segments);
        Vector3[] vertices = new Vector3[count * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[count * 6];

        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;
            Vector3 center = CenterAt(angle);
            Vector3 tangent = TangentAt(angle).normalized;
            Vector3 side = new Vector3(tangent.z, 0f, -tangent.x).normalized;
            vertices[i * 2] = center - side * (roadWidth * 0.5f);
            vertices[i * 2 + 1] = center + side * (roadWidth * 0.5f);
            uv[i * 2] = new Vector2(0f, i / (float)count * 12f);
            uv[i * 2 + 1] = new Vector2(1f, i / (float)count * 12f);

            int next = (i + 1) % count;
            int ti = i * 6;
            int a = i * 2;
            int b = a + 1;
            int c = next * 2;
            int d = c + 1;
            triangles[ti] = a;
            triangles[ti + 1] = c;
            triangles[ti + 2] = b;
            triangles[ti + 3] = b;
            triangles[ti + 4] = c;
            triangles[ti + 5] = d;
        }

        Mesh roadMesh = new Mesh { name = "MRK Circuit Road" };
        roadMesh.vertices = vertices;
        roadMesh.uv = uv;
        roadMesh.triangles = triangles;
        roadMesh.RecalculateNormals();
        roadMesh.RecalculateBounds();

        GameObject road = new GameObject("Asphalt Road");
        road.transform.SetParent(parent, false);
        MeshFilter filter = road.AddComponent<MeshFilter>();
        filter.sharedMesh = roadMesh;
        road.AddComponent<MeshRenderer>().sharedMaterial = asphaltMaterial;
        MeshCollider collider = road.AddComponent<MeshCollider>();
        collider.sharedMesh = roadMesh;
    }

    private void CreateBarriers(Transform parent)
    {
        int count = Mathf.Max(48, segments);
        float segmentLength = EstimateCircumference() / count * 1.04f;
        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;
            Vector3 center = CenterAt(angle);
            Vector3 tangent = TangentAt(angle).normalized;
            float yaw = Mathf.Atan2(tangent.x, tangent.z) * Mathf.Rad2Deg;
            Vector3 side = new Vector3(tangent.z, 0f, -tangent.x).normalized;

            for (int edge = -1; edge <= 1; edge += 2)
            {
                GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
                barrier.name = edge < 0 ? "Outer Safety Barrier" : "Inner Safety Barrier";
                barrier.transform.SetParent(parent, false);
                barrier.transform.position = center + side * edge * (roadWidth * 0.5f + barrierThickness * 0.5f)
                    + Vector3.up * (barrierHeight * 0.5f);
                barrier.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                barrier.transform.localScale = new Vector3(barrierThickness, barrierHeight, segmentLength);
                barrier.GetComponent<Renderer>().sharedMaterial =
                    i % 8 < 4 ? barrierLightMaterial : barrierRedMaterial;
            }
        }
    }

    private void CreateEdgeLines(Transform parent)
    {
        CreateEdgeLine(parent, -1f, "Left Track Edge");
        CreateEdgeLine(parent, 1f, "Right Track Edge");
    }

    private void CreateEdgeLine(Transform parent, float sideSign, string lineName)
    {
        int count = Mathf.Max(48, segments);
        GameObject lineObject = new GameObject(lineName);
        lineObject.transform.SetParent(parent, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.positionCount = count;
        line.startWidth = 0.18f;
        line.endWidth = 0.18f;
        line.sharedMaterial = markingMaterial;
        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;
            Vector3 center = CenterAt(angle);
            Vector3 tangent = TangentAt(angle).normalized;
            Vector3 side = new Vector3(tangent.z, 0f, -tangent.x).normalized;
            line.SetPosition(i, center + side * sideSign * (roadWidth * 0.5f - 0.22f) + Vector3.up * 0.09f);
        }
    }

    private void CreateStartFinishMarking(Transform parent)
    {
        // A clear painted line across the asphalt makes the start/finish point
        // readable from the chase camera without adding another physics collider.
        Vector3 center = CenterAt(0f);
        Vector3 tangent = TangentAt(0f).normalized;
        Vector3 side = new Vector3(tangent.z, 0f, -tangent.x).normalized;

        GameObject markingObject = new GameObject("Start Finish Road Marking");
        markingObject.transform.SetParent(parent, false);
        LineRenderer marking = markingObject.AddComponent<LineRenderer>();
        marking.useWorldSpace = false;
        marking.loop = false;
        marking.positionCount = 2;
        marking.startWidth = 0.32f;
        marking.endWidth = 0.32f;
        marking.sharedMaterial = markingMaterial;
        marking.numCapVertices = 2;
        marking.SetPosition(0, center - side * (roadWidth * 0.5f - 0.12f) + Vector3.up * 0.11f);
        marking.SetPosition(1, center + side * (roadWidth * 0.5f - 0.12f) + Vector3.up * 0.11f);
    }

    private void CreateRaceGates(Transform parent)
    {
        CreateGate(parent, 0f, -1, true, "Start / Finish");
        CreateGate(parent, Mathf.PI * 0.5f, 0, false, "Checkpoint 1");
        CreateGate(parent, Mathf.PI, 1, false, "Checkpoint 2");
        CreateGate(parent, Mathf.PI * 1.5f, 2, false, "Checkpoint 3");
    }

    private void CreateGate(Transform parent, float angle, int checkpointIndex, bool finishLine, string gateName)
    {
        Vector3 center = CenterAt(angle);
        Vector3 tangent = TangentAt(angle).normalized;
        float yaw = Mathf.Atan2(tangent.x, tangent.z) * Mathf.Rad2Deg;

        GameObject gate = new GameObject(gateName);
        gate.transform.SetParent(parent, false);
        gate.transform.position = center;
        gate.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        BoxCollider trigger = gate.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(roadWidth, 4f, 5f);
        RaceCheckpoint checkpoint = gate.AddComponent<RaceCheckpoint>();
        checkpoint.checkpointIndex = checkpointIndex;
        checkpoint.finishLine = finishLine;

        CreateGatePart(gate.transform, "Left Gate Post",
            new Vector3(-roadWidth * 0.5f - 0.45f, 2.4f, 0f),
            new Vector3(0.65f, 4.8f, 0.65f), finishLine);
        CreateGatePart(gate.transform, "Right Gate Post",
            new Vector3(roadWidth * 0.5f + 0.45f, 2.4f, 0f),
            new Vector3(0.65f, 4.8f, 0.65f), finishLine);
        CreateGatePart(gate.transform, "Overhead Beam",
            new Vector3(0f, 4.65f, 0f),
            new Vector3(roadWidth + 1.55f, 0.5f, 0.7f), finishLine);
    }

    private void CreateGatePart(Transform parent, string partName, Vector3 localPosition,
        Vector3 scale, bool finishLine)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        Collider solid = part.GetComponent<Collider>();
        if (solid) Destroy(solid);
        part.GetComponent<Renderer>().sharedMaterial =
            finishLine ? markingMaterial : barrierLightMaterial;
    }

    private Vector3 CenterAt(float angle)
    {
        return new Vector3(radiusX * Mathf.Cos(angle), 0.02f, radiusZ * Mathf.Sin(angle));
    }

    private Vector3 TangentAt(float angle)
    {
        return new Vector3(-radiusX * Mathf.Sin(angle), 0f, radiusZ * Mathf.Cos(angle));
    }

    private float EstimateCircumference()
    {
        return Mathf.PI * (3f * (radiusX + radiusZ) -
            Mathf.Sqrt((3f * radiusX + radiusZ) * (radiusX + 3f * radiusZ)));
    }

    private Material MakeMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = materialName;
        material.color = color;
        return material;
    }
}
