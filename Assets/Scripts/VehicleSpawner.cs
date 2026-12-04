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

        if (!ValidateVehicle(instance, out string reason))
        {
            Debug.LogError("MRK Racing: Vehicle prefab validation failed: " + reason, instance);
            Destroy(instance);
            return null;
        }

        VehicleController controller = instance.GetComponent<VehicleController>();
        DriveInputAggregator input = instance.GetComponent<DriveInputAggregator>();
        input.vehicle = controller;
        VehicleRecovery recovery = instance.GetComponent<VehicleRecovery>();
        if (recovery)
            recovery.SetRecoveryPose(point);

        if (!followCamera)
            followCamera = Object.FindFirstObjectByType<FollowCamera>();

        if (followCamera)
            followCamera.target = controller.transform;

        SpawnedVehicle = instance;
        Debug.Log("MRK Racing: Vehicle prefab passed physics checks; mobile input and camera references connected.", instance);
        return instance;
    }

    private bool ValidateVehicle(GameObject instance, out string reason)
    {
        if (!instance)
        {
            reason = "Instantiated vehicle object is missing.";
            return false;
        }

        VehicleController controller = instance.GetComponent<VehicleController>();
        if (!controller)
        {
            reason = "VehicleController must be on the prefab root.";
            return false;
        }

        if (!instance.GetComponent<Rigidbody>())
        {
            reason = "A Rigidbody is required on the prefab root.";
            return false;
        }

        if (!instance.GetComponent<DriveInputAggregator>())
        {
            reason = "DriveInputAggregator must be on the prefab root.";
            return false;
        }

        if (!controller.frontLeft || !controller.frontRight ||
            !controller.rearLeft || !controller.rearRight)
        {
            reason = "Assign all four WheelColliders (frontLeft, frontRight, rearLeft, rearRight).";
            return false;
        }

        if (!controller.frontLeftMesh || !controller.frontRightMesh ||
            !controller.rearLeftMesh || !controller.rearRightMesh)
            Debug.LogWarning("MRK Racing: One or more visible wheel meshes are not assigned; wheel visuals may not animate.", instance);

        reason = string.Empty;
        return true;
    }
}
