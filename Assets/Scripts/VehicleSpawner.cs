using UnityEngine;

/// <summary>
/// Instantiates the configured vehicle prefab and connects its controls and chase camera.
/// Assign a licensed vehicle prefab in the Inspector when one is added to the project.
/// </summary>
public class VehicleSpawner : MonoBehaviour
{
    [Header("Vehicle")]
    [SerializeField] private GameObject vehiclePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private bool spawnOnStart = true;

    [Header("Scene references")]
    [SerializeField] private FollowCamera followCamera;

    public GameObject SpawnedVehicle { get; private set; }

    private void Awake()
    {
        if (!spawnPoint)
            spawnPoint = transform;
        if (!followCamera)
            followCamera = Object.FindFirstObjectByType<FollowCamera>();
    }

    private void Start()
    {
        if (spawnOnStart)
            SpawnVehicle();
    }

    public GameObject SpawnVehicle()
    {
        if (!vehiclePrefab)
        {
            Debug.LogWarning("MRK Racing: Assign a licensed vehicle prefab to VehicleSpawner before starting a race.", this);
            return null;
        }

        if (SpawnedVehicle)
        {
            Debug.LogWarning("MRK Racing: A vehicle is already spawned. Duplicate spawn was prevented.", this);
            return SpawnedVehicle;
        }

        Transform point = spawnPoint ? spawnPoint : transform;
        GameObject instance = Instantiate(vehiclePrefab, point.position, point.rotation);
        VehicleController controller = instance.GetComponent<VehicleController>();
        DriveInputAggregator input = instance.GetComponent<DriveInputAggregator>();

        if (!controller || !input)
        {
            Debug.LogError("MRK Racing: Vehicle prefab must have VehicleController and DriveInputAggregator on its root object.", instance);
            Destroy(instance);
            return null;
        }

        input.vehicle = controller;

        if (!followCamera)
            followCamera = Object.FindFirstObjectByType<FollowCamera>();

        if (followCamera)
            followCamera.target = controller.transform;

        SpawnedVehicle = instance;
        Debug.Log("MRK Racing: Vehicle prefab spawned and mobile input/camera references connected.", instance);
        return instance;
    }
}
