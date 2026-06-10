using UnityEngine;

public class Portal : MonoBehaviour
{
    public Transform exitPortal;
    public float teleportOffset = 2f; // distance from exit portal to prevent overlap

    private bool playerInRange = false;
    private Transform player;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !PlayerTeleportManager.justTeleported)
        {
            TeleportPlayer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !PlayerTeleportManager.justTeleported)
        {
            playerInRange = true;
            player = other.transform;
            // Optional: show "Press E to Enter" UI
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;
            // Optional: hide UI prompt
        }
    }

    private void TeleportPlayer()
    {
        if (player != null && exitPortal != null)
        {
            // Start global teleport cooldown
            PlayerTeleportManager.StartTeleportCooldown(0.3f);

            // Temporarily disable player collider to avoid retrigger
            Collider playerCollider = player.GetComponent<Collider>();
            if (playerCollider != null) playerCollider.enabled = false;

            // Move player to exit portal + offset in portal's forward direction
            Vector3 exitPosition = exitPortal.position + exitPortal.forward * teleportOffset;
            player.position = exitPosition;

            // Optional: rotate player to match exit portal orientation
            Vector3 relativeRotation = exitPortal.eulerAngles - transform.eulerAngles;
            player.Rotate(relativeRotation);

            // Re-enable collider next frame
            playerCollider.enabled = true;
        }
    }
}
