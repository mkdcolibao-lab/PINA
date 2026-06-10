using UnityEngine;

public class TopViewFollow : MonoBehaviour
{
    public Transform player;   // Assign player here
    public Vector3 offset = new Vector3(0, 10f, 0); // Adjust for your top-down height

    void LateUpdate()
    {
        if (player == null) return;

        // Follow player's position
        Vector3 targetPosition = player.position + offset;
        transform.position = targetPosition;

        // Keep looking straight down (no rotation from player)
        transform.rotation = Quaternion.Euler(90f, 90f, 0f);
    }
}
