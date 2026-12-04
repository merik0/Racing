using UnityEngine;

/// <summary>Returns a fallen vehicle to its race start position.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class VehicleRecovery : MonoBehaviour
{
    [Min(-20f)] public float fallThreshold = -8f;
    [Min(0.25f)] public float checkInterval = 0.5f;
    [Min(0f)] public float recoveryDelay = 1f;

    private Rigidbody body;
    private DriveInputAggregator input;
    private Vector3 recoveryPosition;
    private Quaternion recoveryRotation;
    private float nextCheck;
    private float nextRecoveryTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        input = GetComponent<DriveInputAggregator>();
        recoveryPosition = transform.position;
        recoveryRotation = transform.rotation;
    }

    public void SetRecoveryPose(Transform spawnPoint)
    {
        if (!spawnPoint) return;
        recoveryPosition = spawnPoint.position;
        recoveryRotation = spawnPoint.rotation;
    }

    private void Update()
    {
        if (Time.time < nextCheck || Time.time < nextRecoveryTime) return;
        nextCheck = Time.time + Mathf.Max(0.25f, checkInterval);

        if (transform.position.y < fallThreshold)
            Recover();
    }

    public void Recover()
    {
        if (!body) body = GetComponent<Rigidbody>();
        if (!body) return;

        if (input)
        {
            input.SetButton(HoldDriveInput.InputType.Left, false);
            input.SetButton(HoldDriveInput.InputType.Right, false);
            input.SetButton(HoldDriveInput.InputType.Throttle, false);
            input.SetButton(HoldDriveInput.InputType.Brake, false);
        }

        VehicleController controller = GetComponent<VehicleController>();
        if (controller)
        {
            controller.SetInput(0f, 0f, 0f);
            if (controller.frontLeft) controller.frontLeft.motorTorque = 0f;
            if (controller.frontRight) controller.frontRight.motorTorque = 0f;
            if (controller.rearLeft) controller.rearLeft.motorTorque = 0f;
            if (controller.rearRight) controller.rearRight.motorTorque = 0f;
        }

        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        transform.SetPositionAndRotation(recoveryPosition + Vector3.up * 0.6f, recoveryRotation);
        body.isKinematic = false;
        body.WakeUp();

        nextRecoveryTime = Time.time + Mathf.Max(0f, recoveryDelay);
        Debug.Log("MRK Racing: Vehicle recovered to the race start point.", this);
    }
}