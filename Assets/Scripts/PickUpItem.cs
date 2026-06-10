using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [Header("Item Settings")]
    public string itemName; // name of the object

    [Header("Pickup Settings")]
    public float pickupDistance = 2f;
    public KeyCode pickupKey = KeyCode.F;

    [Header("UI Reference")]
    public GameObject interactionCanvas; // The box for your InteractionCanvasPickUp

    // Runtime references
    private Transform player;
    private SimpleInventory playerInventory;

    void Start()
    {
        // Find player automatically (tag must be "Player")
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerInventory = playerObj.GetComponent<SimpleInventory>();

            if (playerInventory == null)
            {
                Debug.LogError("[PickupItem] Player does not have a SimpleInventory component!");
            }
        }
        else
        {
            Debug.LogError("[PickupItem] No GameObject with tag 'Player' found!");
        }

        // Default itemName to prefab name if empty
        if (string.IsNullOrEmpty(itemName))
            itemName = gameObject.name.Replace("(Clone)", "");

        // Make sure the UI is hidden at the start
        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);
    }

    void Update()
    {
        if (player == null || playerInventory == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        // UI Logic: Show if near, hide if far
        if (distance <= pickupDistance)
        {
            if (interactionCanvas != null && !interactionCanvas.activeSelf)
                interactionCanvas.SetActive(true);

            // Interaction logic
            if (Input.GetKeyDown(pickupKey))
            {
                Pickup();
            }
        }
        else
        {
            if (interactionCanvas != null && interactionCanvas.activeSelf)
                interactionCanvas.SetActive(false);
        }
    }

    void Pickup()
    {
        // Add to inventory
        playerInventory.AddItem(itemName);

        // Destroy the object in the scene
        Destroy(gameObject);

        Debug.Log("[PickupItem] Picked up: " + itemName);
    }
}