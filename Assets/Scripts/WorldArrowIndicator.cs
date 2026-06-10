using UnityEngine;

public class WorldArrowIndicator : MonoBehaviour
{
    [Header("Arrow Settings")]
    public Transform player;
    public float heightOffset = 2f;    // arrow hovers above player
    public float rotationSpeed = 5f;

    private Transform target;

    void Start()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (target == null)
        {
            gameObject.SetActive(false);
            return;
        }

        // Hover above player
        transform.position = player.position + Vector3.up * heightOffset;

        // Direction to target (horizontal only)
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    public void PointTo(Transform newTarget)
    {
        target = newTarget;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        target = null;
        gameObject.SetActive(false);
    }
}
