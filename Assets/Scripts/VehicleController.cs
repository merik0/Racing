using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("Wheel colliders")]
    public WheelCollider frontLeft, frontRight, rearLeft, rearRight;
    [Header("Visible wheel meshes")]
    public Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    [Header("Vehicle tuning")]
    [Min(100f)] public float motorTorque = 900f;
    [Min(100f)] public float brakeTorque = 2600f;
    [Range(10f, 45f)] public float maxSteerAngle = 30f;
    [Min(30f)] public float maxSpeedKph = 210f;
    [Range(0.1f, 1f)] public float steeringResponse = 0.75f;
    [Range(0f, 1f)] public float highSpeedSteerFactor = 0.42f;
    public Vector3 centerOfMass = new Vector3(0f, -0.45f, 0.02f);

    [Header("Stability")]
    [Range(0f, 12000f)] public float frontAntiRoll = 5200f;
    [Range(0f, 12000f)] public float rearAntiRoll = 4200f;
    [Range(0f, 1f)] public float tractionControl = 0.25f;

    Rigidbody body;
    DriveInputAggregator inputAggregator;
    float throttle, steering, brake, smoothedSteer;

    public float SpeedKph => body ? body.velocity.magnitude * 3.6f : 0f;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        inputAggregator = GetComponent<DriveInputAggregator>();
        body.mass = Mathf.Max(body.mass, 1100f);
        body.centerOfMass = centerOfMass;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void SetInput(float steer, float gas, float brakeInput)
    {
        steering = Mathf.Clamp(steer, -1f, 1f);
        throttle = Mathf.Clamp01(gas);
        brake = Mathf.Clamp01(brakeInput);
    }

    void Update()
    {
        // Keyboard fallback is only used when the mobile hold-button aggregator
        // is absent. Reading keys every frame also resets released keys to zero.
        if (inputAggregator == null)
        {
            float keySteer = Input.GetAxisRaw("Horizontal");
            float keyGas = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f;
            float keyBrake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f;
            SetInput(keySteer, keyGas, keyBrake);
        }

        UpdateWheelPose(frontLeft, frontLeftMesh);
        UpdateWheelPose(frontRight, frontRightMesh);
        UpdateWheelPose(rearLeft, rearLeftMesh);
        UpdateWheelPose(rearRight, rearRightMesh);
    }

    void FixedUpdate()
    {
        if (!frontLeft || !frontRight || !rearLeft || !rearRight) return;

        float safeMaxSpeed = Mathf.Max(1f, maxSpeedKph);
        float speed01 = Mathf.Clamp01(SpeedKph / safeMaxSpeed);
        float steerLimit = Mathf.Lerp(1f, highSpeedSteerFactor, speed01);
        smoothedSteer = Mathf.Lerp(smoothedSteer, steering,
            1f - Mathf.Exp(-steeringResponse * 12f * Time.fixedDeltaTime));
        float steerAngle = smoothedSteer * maxSteerAngle * steerLimit;
        frontLeft.steerAngle = frontRight.steerAngle = steerAngle;

        float speedFactor = Mathf.Clamp01(1f - SpeedKph / safeMaxSpeed);
        float requestedTorque = throttle * motorTorque * speedFactor;
        float slip = Mathf.Abs(rearLeft.rpm - rearRight.rpm);
        float tractionFactor = tractionControl > 0f ? Mathf.Clamp01(1f - slip * 0.002f * tractionControl) : 1f;
        float driveTorque = requestedTorque * tractionFactor;
        rearLeft.motorTorque = rearRight.motorTorque = driveTorque;

        float braking = brake * brakeTorque;
        frontLeft.brakeTorque = frontRight.brakeTorque = braking;
        rearLeft.brakeTorque = rearRight.brakeTorque = braking;

        ApplyAntiRoll(frontLeft, frontRight, frontAntiRoll);
        ApplyAntiRoll(rearLeft, rearRight, rearAntiRoll);
        body.AddForce(-transform.up * (body.velocity.sqrMagnitude * 0.02f), ForceMode.Force);
    }

    void ApplyAntiRoll(WheelCollider left, WheelCollider right, float force)
    {
        bool groundedL = left.GetGroundHit(out WheelHit hitL);
        bool groundedR = right.GetGroundHit(out WheelHit hitR);
        float travelL = groundedL
            ? (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) / Mathf.Max(0.01f, left.suspensionDistance)
            : 1f;
        float travelR = groundedR
            ? (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) / Mathf.Max(0.01f, right.suspensionDistance)
            : 1f;
        float antiRollForce = (travelL - travelR) * force;
        if (groundedL) body.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
        if (groundedR) body.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
    }

    void UpdateWheelPose(WheelCollider wheel, Transform mesh)
    {
        if (!wheel || !mesh) return;
        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        mesh.SetPositionAndRotation(position, rotation);
    }
}