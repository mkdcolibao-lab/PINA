using UnityEngine;

public class GTAStylePortal : MonoBehaviour
{
    public Transform spawnPoint;
    public MeshRenderer floorRenderer;
    public Color idleColor = Color.white;
    public Color highlightColor = Color.green;

    public GameObject portalIcon;              
    public GameObject interactionCanvas;       

    public float teleportDelay = 0.1f;
    public float interactDistance = 2.5f;

    [Header("Key")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Camera Facing Settings")]
    public bool forceCameraRotation = true;
    public bool smoothCameraRotation = false;
    public float cameraFaceDuration = 0.6f;
    public Vector3 cameraFacingRotation = new Vector3(0f, 90f, 0f);

    [Header("Optional Camera")]
    public Camera targetCamera;

    private bool playerInRange = false;
    private PlayerMovement playerMovement;
    private Transform player;

    private void Start()
    {
        if (portalIcon != null)
            portalIcon.SetActive(false);

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false); 

        if (floorRenderer != null)
            floorRenderer.material.color = idleColor;

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        // =========================
        // UI LOGIC (like PickupItem)
        // =========================
        if (distance <= interactDistance)
        {
            playerInRange = true;

            if (interactionCanvas != null && !interactionCanvas.activeSelf)
                interactionCanvas.SetActive(true);

            // Optional icon
            if (portalIcon != null)
                portalIcon.SetActive(true);

            // Interaction input
            if (Input.GetKeyDown(interactKey))
            {
                TeleportPlayer();
            }
        }
        else
        {
            playerInRange = false;

            if (interactionCanvas != null && interactionCanvas.activeSelf)
                interactionCanvas.SetActive(false);

            if (portalIcon != null)
                portalIcon.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.transform;
        playerMovement = other.GetComponent<PlayerMovement>();

        if (floorRenderer != null)
            floorRenderer.material.color = highlightColor;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = null;
        playerMovement = null;

        if (floorRenderer != null)
            floorRenderer.material.color = idleColor;

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        if (portalIcon != null)
            portalIcon.SetActive(false);
    }

    private void TeleportPlayer()
    {
        if (player == null || spawnPoint == null) return;

        if (playerMovement != null)
            playerMovement.LockMovement(true);

        Invoke(nameof(DoTeleport), teleportDelay);
    }

    private void DoTeleport()
    {
        player.position = spawnPoint.position;
        player.rotation = spawnPoint.rotation;

        if (playerMovement != null)
            playerMovement.LockMovement(false);

        // camera fix
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            var orbit = mainCam.GetComponent<CameraOrbitHorizontalyOnly>();
            if (orbit != null)
            {
                orbit.ForceFaceDirection(transform.forward);
            }
        }
    }
}