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
    [Min(5f)] public float maxReverseSpeedKph = 35f;
    [Range(0.1f, 1f)] public float steeringResponse = 0.75f;
    [Range(0f, 1f)] public float highSpeedSteerFactor = 0.42f;
    public Vector3 centerOfMass = new Vector3(0f, -0.45f, 0.02f);

    [Header("Stability")]
    [Range(0f, 12000f)] public float frontAntiRoll = 5200f;
    [Range(0f, 12000f)] public float rearAntiRoll = 4200f;
    [Range(0f, 1f)] public float tractionControl = 0.25f;

    private Rigidbody body;
    private DriveInputAggregator inputAggregator;
    private float throttle, steering, brake, smoothedSteer;
    private bool wheelSetupWarningShown;

    public float SpeedKph => body ? body.velocity.magnitude * 3.6f : 0f;
    public float BrakeInput => brake;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        inputAggregator = GetComponent<DriveInputAggregator>();
        body.mass = Mathf.Max(body.mass, 1100f);
        body.centerOfMass = centerOfMass;
        body.drag = Mathf.Max(body.drag, 0.02f);
        body.angularDrag = Mathf.Max(body.angularDrag, 0.5f);
        body.maxAngularVelocity = 7f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (!HasAllWheelColliders())
        {
            Debug.LogError("MRK Racing: Assign all four WheelColliders in VehicleController. The car will not drive until they are assigned.", this);
            wheelSetupWarningShown = true;
        }
    }

    public void SetInput(float steer, float gas, float brakeInput)
    {
        steering = Mathf.Clamp(steer, -1f, 1f);
        throttle = Mathf.Clamp01(gas);
        brake = Mathf.Clamp01(brakeInput);
    }

    private void Update()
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

    private void FixedUpdate()
    {
        if (!HasAllWheelColliders())
        {
            if (!wheelSetupWarningShown)
            {
                Debug.LogError("MRK Racing: One or more WheelColliders are missing. Assign all four wheels before driving.", this);
                wheelSetupWarningShown = true;
            }
            return;
        }

        float safeMaxSpeed = Mathf.Max(1f, maxSpeedKph);
        float speed01 = Mathf.Clamp01(SpeedKph / safeMaxSpeed);
        float steerLimit = Mathf.Lerp(1f, highSpeedSteerFactor, speed01);
        smoothedSteer = Mathf.Lerp(smoothedSteer, steering,
            1f - Mathf.Exp(-steeringResponse * 12f * Time.fixedDeltaTime));
        float steerAngle = smoothedSteer * maxSteerAngle * steerLimit;
        frontLeft.steerAngle = frontRight.steerAngle = steerAngle;

        float forwardSpeed = transform.InverseTransformDirection(body.velocity).z;
        bool reverseRequested = brake > 0.05f && forwardSpeed <= 1.5f;

        float requestedTorque;
        float braking;
        if (reverseRequested)
        {
            // Holding BRAKE while stopped selects reverse. Reverse is limited
            // separately so the same button remains useful as a normal brake
            // while the car is moving forward.
            float reverseSpeedKph = Mathf.Max(0f, -forwardSpeed) * 3.6f;
            float reverseSpeedFactor = Mathf.Clamp01(
                1f - reverseSpeedKph / Mathf.Max(5f, maxReverseSpeedKph));
            requestedTorque = -brake * motorTorque * reverseSpeedFactor;
            braking = 0f;
        }
        else
        {
            float speedFactor = Mathf.Clamp01(1f - SpeedKph / safeMaxSpeed);
            // Braking takes priority if the player presses gas and brake together.
            float driveInput = throttle * (1f - brake);
            requestedTorque = driveInput * motorTorque * speedFactor;
            braking = brake * brakeTorque;
        }

        rearLeft.motorTorque = requestedTorque * GetTractionFactor(rearLeft);
        rearRight.motorTorque = requestedTorque * GetTractionFactor(rearRight);

        frontLeft.brakeTorque = frontRight.brakeTorque = braking;
        rearLeft.brakeTorque = rearRight.brakeTorque = braking;

        ApplyAntiRoll(frontLeft, frontRight, frontAntiRoll);
        ApplyAntiRoll(rearLeft, rearRight, rearAntiRoll);
        body.AddForce(-transform.up * (body.velocity.sqrMagnitude * 0.02f), ForceMode.Force);
    }

    private float GetTractionFactor(WheelCollider wheel)
    {
        if (tractionControl <= 0f)
            return 1f;

        if (!wheel.isGrounded)
            return 0f;

        float vehicleSpeed = Mathf.Abs(transform.InverseTransformDirection(body.velocity).z);
        if (vehicleSpeed < 4f)
            return 1f;

        float wheelSurfaceSpeed = Mathf.Abs(wheel.rpm) * (2f * Mathf.PI * wheel.radius / 60f);
        float slipRatio = Mathf.Max(0f, wheelSurfaceSpeed - vehicleSpeed) / Mathf.Max(vehicleSpeed, 4f);
        return Mathf.Clamp(1f - slipRatio * tractionControl, 0.35f, 1f);
    }

    private bool HasAllWheelColliders()
    {
        return frontLeft && frontRight && rearLeft && rearRight;
    }

    private void ApplyAntiRoll(WheelCollider left, WheelCollider right, float force)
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

    private void UpdateWheelPose(WheelCollider wheel, Transform mesh)
    {
        if (!wheel || !mesh) return;
        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        mesh.SetPositionAndRotation(position, rotation);
    }
}
