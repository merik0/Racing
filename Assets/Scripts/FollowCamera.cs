using UnityEngine;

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
    private float yaw;
    private float pitch = 15f;
    private Vector2 lastTouch;

    private void LateUpdate()
    {
        if (!target) return;
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                yaw += t.deltaPosition.x * rotationSpeed;
                pitch = Mathf.Clamp(pitch - t.deltaPosition.y * rotationSpeed, minPitch, maxPitch);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch a = Input.GetTouch(0), b = Input.GetTouch(1);
            Vector2 aPrev = a.position - a.deltaPosition;
            Vector2 bPrev = b.position - b.deltaPosition;
            float oldGap = Vector2.Distance(aPrev, bPrev);
            float newGap = Vector2.Distance(a.position, b.position);
            distance = Mathf.Clamp(distance - (newGap - oldGap) * 0.01f, minDistance, maxDistance);
        }
        Quaternion rot = Quaternion.Euler(pitch, target.eulerAngles.y + yaw, 0f);
        Vector3 desired = target.position + rot * new Vector3(0f, offset.y, -distance);
        transform.position = Vector3.Lerp(transform.position, desired, followSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position), followSpeed * Time.deltaTime);
    }
}
