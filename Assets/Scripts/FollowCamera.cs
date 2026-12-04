using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Smooth chase camera with touch orbit, pinch zoom and obstacle avoidance.</summary>
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3.2f, -7f);
    public float followSpeed = 8f;
    public float rotationSpeed = 0.18f;
    public float minPitch = 5f;
    public float maxPitch = 55f;
    public float distance = 7f;
    public float minDistance = 4f;
    public float maxDistance = 11f;
    [Header("Camera collision")]
    [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
    [SerializeField, Min(0f)] private float collisionPadding = 0.12f;
    [SerializeField] private LayerMask collisionLayers = ~0;

    private float yaw;
    private float pitch = 15f;
    private int orbitFingerId = -1;
    private readonly RaycastHit[] cameraHits = new RaycastHit[16];

    private void Awake()
    {
        TryFindTarget();
    }

    private void LateUpdate()
    {
        // The vehicle may be spawned after the scene has loaded.
        if (!target && !TryFindTarget()) return;
        HandleTouchInput();

        Quaternion orbit = Quaternion.Euler(pitch, target.eulerAngles.y + yaw, 0f);
        Vector3 lookTarget = target.position + Vector3.up * 1.2f;
        Vector3 desiredPosition = lookTarget + orbit * new Vector3(0f, offset.y - 1.2f, -distance);
        Vector3 castVector = desiredPosition - lookTarget;
        float castDistance = castVector.magnitude;

        if (castDistance > 0.01f)
        {
            // Ignore the vehicle's own colliders. The cast begins close to the
            // car, so a normal SphereCast can otherwise hit the chassis/wheels
            // and pull the camera almost inside the vehicle.
            int hitCount = Physics.SphereCastNonAlloc(
                lookTarget, collisionRadius, castVector / castDistance,
                cameraHits, castDistance, collisionLayers, QueryTriggerInteraction.Ignore);

            float nearestObstacle = castDistance;
            bool foundObstacle = false;
            for (int i = 0; i < hitCount; i++)
            {
                Transform hitTransform = cameraHits[i].transform;
                if (!hitTransform || hitTransform == target || hitTransform.IsChildOf(target))
                    continue;

                if (cameraHits[i].distance < nearestObstacle)
                {
                    nearestObstacle = cameraHits[i].distance;
                    foundObstacle = true;
                }
            }

            if (foundObstacle)
            {
                float safeDistance = Mathf.Max(0.35f, nearestObstacle - collisionPadding);
                desiredPosition = lookTarget + castVector.normalized * safeDistance;
            }
        }

        float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, blend);
        Vector3 lookDirection = lookTarget - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, blend);
        }
    }

    public void ResetCamera()
    {
        yaw = 0f;
        pitch = Mathf.Clamp(15f, minPitch, maxPitch);
        distance = Mathf.Clamp(7f, minDistance, maxDistance);
        orbitFingerId = -1;
    }

    private bool TryFindTarget()
    {
        VehicleController vehicle = Object.FindFirstObjectByType<VehicleController>();
        if (!vehicle) return false;
        target = vehicle.transform;
        return true;
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                bool overUI = EventSystem.current != null &&
                              EventSystem.current.IsPointerOverGameObject(touch.fingerId);
                orbitFingerId = overUI ? -1 : touch.fingerId;
            }
            else if (touch.phase == TouchPhase.Moved && orbitFingerId == touch.fingerId)
            {
                yaw += touch.deltaPosition.x * rotationSpeed;
                pitch = Mathf.Clamp(pitch - touch.deltaPosition.y * rotationSpeed, minPitch, maxPitch);
            }
            else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) &&
                     orbitFingerId == touch.fingerId)
                orbitFingerId = -1;
        }
        else if (Input.touchCount == 2)
        {
            orbitFingerId = -1;
            Touch a = Input.GetTouch(0);
            Touch b = Input.GetTouch(1);
            bool aOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(a.fingerId);
            bool bOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(b.fingerId);
            if (!aOverUI && !bOverUI)
            {
                float oldGap = Vector2.Distance(a.position - a.deltaPosition, b.position - b.deltaPosition);
                float newGap = Vector2.Distance(a.position, b.position);
                distance = Mathf.Clamp(distance - (newGap - oldGap) * 0.01f, minDistance, maxDistance);
            }
        }
        else
            orbitFingerId = -1;
    }
}
