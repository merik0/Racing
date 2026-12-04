using UnityEngine;

public class DriveInputAggregator : MonoBehaviour
{
    public float Steering { get; private set; }
    public float Throttle { get; private set; }
    public float Brake { get; private set; }

    private float steerInput;
    private float throttleInput;
    private float brakeInput;

    public void SetSteering(float value) => steerInput = Mathf.Clamp(value, -1f, 1f);
    public void SetThrottle(float value) => throttleInput = Mathf.Clamp01(value);
    public void SetBrake(float value) => brakeInput = Mathf.Clamp01(value);

    private void LateUpdate()
    {
        Steering = steerInput;
        Throttle = throttleInput;
        Brake = brakeInput;
        steerInput = 0f;
        throttleInput = 0f;
        brakeInput = 0f;
    }
}
