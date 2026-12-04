using UnityEngine;
using UnityEngine.EventSystems;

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

    float yaw;
    float pitch = 15f;
    int orbitFingerId = -1;

    void LateUpdate()
    {
        if (!target) return;

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // Do not steal touches that begin on steering or pedal UI.
                bool beganOverUI = EventSystem.current != null &&
                                   EventSystem.current.IsPointerOverGameObject(touch.fingerId);
                orbitFingerId = beganOverUI ? -1 : touch.fingerId;
            }
            else if (touch.phase == TouchPhase.Moved && orbitFingerId == touch.fingerId)
            {
                yaw += touch.deltaPosition.x * rotationSpeed;
                pitch = Mathf.Clamp(pitch - touch.deltaPosition.y * rotationSpeed, minPitch, maxPitch);
            }
            else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) &&
                     orbitFingerId == touch.fingerId)
            {
                orbitFingerId = -1;
            }
        }
        else if (Input.touchCount == 2)
        {
            orbitFingerId = -1;
            Touch a = Input.GetTouch(0);
            Touch b = Input.GetTouch(1);

            // Pinch zoom must not react to touches on the mobile control UI.
            bool firstOverUI = EventSystem.current != null &&
                               EventSystem.current.IsPointerOverGameObject(a.fingerId);
            bool secondOverUI = EventSystem.current != null &&
                                EventSystem.current.IsPointerOverGameObject(b.fingerId);
            if (!firstOverUI && !secondOverUI)
            {
                Vector2 aPrevious = a.position - a.deltaPosition;
                Vector2 bPrevious = b.position - b.deltaPosition;
                float oldGap = Vector2.Distance(aPrevious, bPrevious);
                float newGap = Vector2.Distance(a.position, b.position);
                distance = Mathf.Clamp(distance - (newGap - oldGap) * 0.01f, minDistance, maxDistance);
            }
        }
        else
        {
            orbitFingerId = -1;
        }

        Quaternion rotation = Quaternion.Euler(pitch, target.eulerAngles.y + yaw, 0f);
        Vector3 desiredPosition = target.position + rotation * new Vector3(0f, offset.y, -distance);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        Vector3 lookTarget = target.position + Vector3.up * 1.2f;
        Vector3 lookDirection = lookTarget - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, followSpeed * Time.deltaTime);
        }
    }
}