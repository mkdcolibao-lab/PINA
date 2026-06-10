using UnityEngine;

public class PortalInteract : MonoBehaviour
{
    public Transform spawnLocation;   // Where player will appear
    public float teleportDelay = 0.1f;

    private bool playerInRange = false;
    private PlayerMovement playerMovement;
    private Transform player;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TeleportPlayer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.transform;
            playerMovement = other.GetComponent<PlayerMovement>();
            // Optional: show "Press E to Enter" UI
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;
            playerMovement = null;
            // Optional: hide UI prompt
        }
    }

    private void TeleportPlayer()
    {
        if (player != null && spawnLocation != null)
        {
            // Lock movement
            if (playerMovement != null) playerMovement.LockMovement(true);

            // Small delay to ensure physics finishes
            Invoke(nameof(DoTeleport), teleportDelay);
        }
    }

    private void DoTeleport()
    {
        // Move player directly to spawn location
        player.position = spawnLocation.position;
        player.rotation = spawnLocation.rotation;

        // Unlock movement
        if (playerMovement != null) playerMovement.LockMovement(false);
    }
}
