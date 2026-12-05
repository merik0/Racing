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
    private Material trunkMaterial;
    private Material foliageMaterial;
    private Material poleMaterial;
    private Material lampMaterial;
    private Material billboardMaterial;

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
        trunkMaterial = MakeMaterial("MRK Tree Trunks", new Color(0.25f, 0.13f, 0.07f));
        foliageMaterial = MakeMaterial("MRK Trackside Foliage", new Color(0.09f, 0.24f, 0.1f));
        poleMaterial = MakeMaterial("MRK Light Poles", new Color(0.24f, 0.27f, 0.3f));
        lampMaterial = MakeMaterial("MRK Track Lamps", new Color(0.95f, 0.83f, 0.55f));
        billboardMaterial = MakeMaterial("MRK Racing Billboard", new Color(0.035f, 0.09f, 0.18f));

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
        CreateKerbs(root.transform);
        CreateStartFinishMarking(root.transform);
        CreateRaceGates(root.transform);
        CreateTracksideScenery(root.transform);
        CreateTracksideBillboards(root.transform);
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

        // Two combined meshes replace hundreds of primitive objects and colliders.
        CreateBarrierMesh(parent, -1f, count, segmentLength, "Outer Safety Barrier");
        CreateBarrierMesh(parent, 1f, count, segmentLength, "Inner Safety Barrier");
    }

    private void CreateBarrierMesh(Transform parent, float edgeSign, int count,
        float segmentLength, string objectName)
    {
        var vertices = new Vector3[count * 8];
        var lightTriangles = new System.Collections.Generic.List<int>(count * 18);
        var redTriangles = new System.Collections.Generic.List<int>(count * 18);
        Vector3 up = Vector3.up * barrierHeight;

        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;
            Vector3 center = CenterAt(angle);
            Vector3 tangent = TangentAt(angle).normalized;
            Vector3 side = new Vector3(tangent.z, 0f, -tangent.x).normalized;
            center += side * edgeSign * (roadWidth * 0.5f + barrierThickness * 0.5f);

            Vector3 along = tangent * (segmentLength * 0.5f);
            Vector3 across = side * (barrierThickness * 0.5f);
            Vector3 a = center - along - across;
            Vector3 b = center - along + across;
            Vector3 c = center + along + across;
            Vector3 d = center + along - across;
            int v = i * 8;

            vertices[v + 0] = a;
            vertices[v + 1] = b;
            vertices[v + 2] = c;
            vertices[v + 3] = d;
            vertices[v + 4] = a + up;
            vertices[v + 5] = b + up;
            vertices[v + 6] = c + up;
            vertices[v + 7] = d + up;

            System.Collections.Generic.List<int> target = i % 8 < 4 ? lightTriangles : redTriangles;
            AddQuad(target, v + 0, v + 1, v + 5, v + 4);
            AddQuad(target, v + 1, v + 2, v + 6, v + 5);
            AddQuad(target, v + 2, v + 3, v + 7, v + 6);
            AddQuad(target, v + 3, v + 0, v + 4, v + 7);
            AddQuad(target, v + 4, v + 5, v + 6, v + 7);
            AddQuad(target, v + 3, v + 2, v + 1, v + 0);
        }

        Mesh mesh = new Mesh { name = objectName + " Mesh" };
        mesh.indexFormat = vertices.Length > 65535
            ? UnityEngine.Rendering.IndexFormat.UInt32
            : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.vertices = vertices;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(lightTriangles, 0);
        mesh.SetTriangles(redTriangles, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject barrier = new GameObject(objectName);
        barrier.transform.SetParent(parent, false);
        barrier.AddComponent<MeshFilter>().sharedMesh = mesh;
        barrier.AddComponent<MeshRenderer>().sharedMaterials =
            new[] { barrierLightMaterial, barrierRedMaterial };
        barrier.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    private void AddQuad(System.Collections.Generic.List<int> triangles,
        int a, int b, int c, int d)
    {
        triangles.Add(a);
        triangles.Add(b);
        triangles.Add(c);
        triangles.Add(a);
        triangles.Add(c);
        triangles.Add(d);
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

    private void CreateKerbs(Transform parent)
    {
        CreateKerbMesh(parent, -1f, "Outer Red White Kerb");
        CreateKerbMesh(parent, 1f, "Inner Red White Kerb");
    }

    private void CreateKerbMesh(Transform parent, float sideSign, string objectName)
    {
        int count = Mathf.Max(48, segments);
        Vector3[] vertices = new Vector3[count * 4];
        var redTriangles = new System.Collections.Generic.List<int>(count * 6);
        var whiteTriangles = new System.Collections.Generic.List<int>(count * 6);

        for (int i = 0; i < count; i++)
        {
            float a0 = i * Mathf.PI * 2f / count;
            float a1 = (i + 1) * Mathf.PI * 2f / count;
            Vector3 c0 = CenterAt(a0);
            Vector3 c1 = CenterAt(a1);
            Vector3 t0 = TangentAt(a0).normalized;
            Vector3 t1 = TangentAt(a1).normalized;
            Vector3 s0 = new Vector3(t0.z, 0f, -t0.x).normalized * sideSign;
            Vector3 s1 = new Vector3(t1.z, 0f, -t1.x).normalized * sideSign;
            float inner = roadWidth * 0.5f - 0.9f;
            float outer = roadWidth * 0.5f + 0.15f;
            int v = i * 4;

            vertices[v] = c0 + s0 * inner + Vector3.up * 0.085f;
            vertices[v + 1] = c0 + s0 * outer + Vector3.up * 0.085f;
            vertices[v + 2] = c1 + s1 * inner + Vector3.up * 0.085f;
            vertices[v + 3] = c1 + s1 * outer + Vector3.up * 0.085f;

            var target = (i / 3) % 2 == 0 ? redTriangles : whiteTriangles;
            target.Add(v);
            target.Add(v + 2);
            target.Add(v + 1);
            target.Add(v + 1);
            target.Add(v + 2);
            target.Add(v + 3);
        }

        Mesh mesh = new Mesh { name = objectName + " Mesh" };
        mesh.indexFormat = vertices.Length > 65535
            ? UnityEngine.Rendering.IndexFormat.UInt32
            : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.vertices = vertices;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(redTriangles, 0);
        mesh.SetTriangles(whiteTriangles, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject kerb = new GameObject(objectName);
        kerb.transform.SetParent(parent, false);
        kerb.AddComponent<MeshFilter>().sharedMesh = mesh;
        kerb.AddComponent<MeshRenderer>().sharedMaterials =
            new[] { barrierRedMaterial, barrierLightMaterial };
    }

    private void CreateTracksideScenery(Transform parent)
    {
        // Sparse, low-poly scenery adds depth while keeping draw calls and
        // collider count modest for mobile hardware.
        const int treeCount = 28;
        for (int i = 0; i < treeCount; i++)
        {
            float angle = (i + 0.35f) * Mathf.PI * 2f / treeCount;
            Vector3 center = CenterAt(angle);
            Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
            Vector3 position = center + outward * (roadWidth * 0.5f + 13f);
            float scale = 0.85f + (i % 4) * 0.12f;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trackside Tree Trunk";
            trunk.transform.SetParent(parent, false);
            trunk.transform.localPosition = position + Vector3.up * (1.15f * scale);
            trunk.transform.localScale = new Vector3(0.34f, 1.15f, 0.34f) * scale;
            trunk.GetComponent<Renderer>().sharedMaterial = trunkMaterial;
            Collider trunkCollider = trunk.GetComponent<Collider>();
            if (trunkCollider) Destroy(trunkCollider);

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Trackside Tree Crown";
            crown.transform.SetParent(parent, false);
            crown.transform.localPosition = position + Vector3.up * (3.05f * scale);
            crown.transform.localScale = new Vector3(2.15f, 2.5f, 2.15f) * scale;
            crown.GetComponent<Renderer>().sharedMaterial = foliageMaterial;
            Collider crownCollider = crown.GetComponent<Collider>();
            if (crownCollider) Destroy(crownCollider);
        }

        // Tall lamps are placed on the outside of the circuit, not on the road.
        const int lampCount = 12;
        for (int i = 0; i < lampCount; i++)
        {
            float angle = (i + 0.5f) * Mathf.PI * 2f / lampCount;
            Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
            Vector3 basePosition = CenterAt(angle) + outward * (roadWidth * 0.5f + 8f);

            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Circuit Light Pole";
            pole.transform.SetParent(parent, false);
            pole.transform.localPosition = basePosition + Vector3.up * 4.2f;
            pole.transform.localScale = new Vector3(0.16f, 4.2f, 0.16f);
            pole.GetComponent<Renderer>().sharedMaterial = poleMaterial;
            Collider poleCollider = pole.GetComponent<Collider>();
            if (poleCollider) Destroy(poleCollider);

            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.name = "Circuit Light Arm";
            arm.transform.SetParent(parent, false);
            arm.transform.localPosition = basePosition + Vector3.up * 8.25f + outward * 0.65f;
            arm.transform.localScale = new Vector3(0.16f, 0.16f, 1.4f);
            arm.GetComponent<Renderer>().sharedMaterial = poleMaterial;
            Collider armCollider = arm.GetComponent<Collider>();
            if (armCollider) Destroy(armCollider);

            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lamp.name = "Circuit Light Fixture";
            lamp.transform.SetParent(parent, false);
            lamp.transform.localPosition = basePosition + Vector3.up * 8.05f + outward * 1.25f;
            lamp.transform.localScale = new Vector3(0.7f, 0.12f, 0.38f);
            lamp.GetComponent<Renderer>().sharedMaterial = lampMaterial;
            Collider lampCollider = lamp.GetComponent<Collider>();
            if (lampCollider) Destroy(lampCollider);
        }
    }

    private void CreateTracksideBillboards(Transform parent)
    {
        // Simple in-game MRK branding gives the circuit a finished race-event feel.
        // These are lightweight primitives and do not depend on external textures.
        const int boardCount = 8;
        for (int i = 0; i < boardCount; i++)
        {
            float angle = (i + 0.5f) * Mathf.PI * 2f / boardCount;
            Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
            Vector3 position = CenterAt(angle) + outward * (roadWidth * 0.5f + 17f);
            Quaternion facing = Quaternion.LookRotation(-outward, Vector3.up);

            GameObject board = new GameObject("MRK Racing Track Billboard");
            board.transform.SetParent(parent, false);
            board.transform.position = position + Vector3.up * 3.2f;
            board.transform.rotation = facing;

            CreateBillboardPart(board.transform, "Billboard Panel",
                new Vector3(0f, 0f, 0f), new Vector3(7.5f, 1.8f, 0.22f),
                billboardMaterial);
            CreateBillboardPart(board.transform, "Billboard Red Stripe",
                new Vector3(0f, -0.72f, -0.13f), new Vector3(7.5f, 0.16f, 0.08f),
                barrierRedMaterial);
            CreateBillboardPart(board.transform, "Billboard Left Support",
                new Vector3(-2.8f, -2.05f, 0f), new Vector3(0.18f, 2.3f, 0.18f),
                poleMaterial);
            CreateBillboardPart(board.transform, "Billboard Right Support",
                new Vector3(2.8f, -2.05f, 0f), new Vector3(0.18f, 2.3f, 0.18f),
                poleMaterial);

            GameObject labelObject = new GameObject("MRK Racing Billboard Text");
            labelObject.transform.SetParent(board.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, 0.08f, -0.14f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = "MRK RACING";
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 48;
            label.characterSize = 0.12f;
            label.color = Color.white;
            label.fontStyle = FontStyle.Bold;
        }
    }

    private void CreateBillboardPart(Transform parent, string partName,
        Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Collider solid = part.GetComponent<Collider>();
        if (solid) Destroy(solid);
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
