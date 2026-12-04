using UnityEngine;

/// <summary>
/// Combines independent on-screen hold buttons into one vehicle input state.
/// All inputs are cleared when the object is disabled or the app loses focus.
/// </summary>
public class DriveInputAggregator : MonoBehaviour
{
    public VehicleController vehicle;

    private bool left;
    private bool right;
    private bool throttle;
    private bool brake;

    public float ThrottleInput => throttle ? 1f : 0f;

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

    private void Awake()
    {
        if (!vehicle)
            vehicle = GetComponent<VehicleController>();
    }

    private void Update()
    {
        ApplyInput();
    }

    private void OnDisable()
    {
        ClearInput();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ClearInput();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            ClearInput();
    }

    private void ClearInput()
    {
        left = false;
        right = false;
        throttle = false;
        brake = false;

        if (vehicle)
            vehicle.SetInput(0f, 0f, 0f);
    }

    private void ApplyInput()
    {
        if (!vehicle)
            return;

        float steering = (right ? 1f : 0f) - (left ? 1f : 0f);
        vehicle.SetInput(steering, throttle ? 1f : 0f, brake ? 1f : 0f);
    }
}
