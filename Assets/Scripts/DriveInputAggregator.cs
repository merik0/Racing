using UnityEngine;

public class DriveInputAggregator : MonoBehaviour
{
    public VehicleController vehicle;
    bool left, right, throttle, brake;

    public void SetButton(HoldDriveInput.InputType type, bool pressed)
    {
        switch (type)
        {
            case HoldDriveInput.InputType.Left: left = pressed; break;
            case HoldDriveInput.InputType.Right: right = pressed; break;
            case HoldDriveInput.InputType.Throttle: throttle = pressed; break;
            case HoldDriveInput.InputType.Brake: brake = pressed; break;
        }
    }

    void Awake()
    {
        if (!vehicle) vehicle = GetComponent<VehicleController>();
    }

    void Update()
    {
        if (vehicle)
            vehicle.SetInput((right ? 1f : 0f) - (left ? 1f : 0f),
                throttle ? 1f : 0f, brake ? 1f : 0f);
    }
}