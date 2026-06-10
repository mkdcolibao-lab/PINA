using UnityEngine;

public class CameraOrbitHorizontalyOnly : MonoBehaviour
{
    public Transform target;
    public float distance = 10.0f;
    public float xSpeed = 120.0f;

    private float x = 0.0f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("No target assigned for CameraOrbitHorizontalyOnly!");
            return;
        }

        Vector3 angles = transform.eulerAngles;
        x = angles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(1))
        {
            x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
        }

        Quaternion rotation = Quaternion.Euler(25f, x, 0f);
        Vector3 position = rotation * new Vector3(0.0f, 0.0f, -distance) + target.position;
        position.y = target.position.y + distance * Mathf.Sin(Mathf.Deg2Rad * 45f);

        transform.rotation = rotation;
        transform.position = position;
    }

    // ✅ NEW METHOD: allows external scripts (like portal) to face the camera toward a direction
    public void ForceFaceDirection(Vector3 forward)
    {
        // flatten forward to XZ plane
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) return;

        float targetY = Quaternion.LookRotation(forward).eulerAngles.y;
        x = targetY; // directly change the orbit angle
        Debug.Log($"[CameraOrbit] Forced to face Y rotation {targetY:F1}");
    }
}
