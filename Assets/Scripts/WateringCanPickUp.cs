using UnityEngine;

public class WateringCanPickup : MonoBehaviour
{
    public GameObject pickupText; // optional UI hint
    private bool playerInRange = false;
    public float pickupDuration = 1f; // seconds

    void Start()
    {
        if (pickupText != null)
            pickupText.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Give player the watering can
            PlayerMovement player = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
            if (player != null)
                player.hasWateringCan = true;

            // Hide the object
            gameObject.SetActive(false);

            if (pickupText != null)
                pickupText.SetActive(false);

            Debug.Log("Picked up watering can!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (pickupText != null)
                pickupText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (pickupText != null)
                pickupText.SetActive(false);
        }
    }
}
