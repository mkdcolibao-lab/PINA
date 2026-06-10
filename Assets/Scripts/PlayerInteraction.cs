using UnityEngine;
using System.Collections;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;
    private GameObject currentInteractable;

    [Header("Interaction Settings")]
    public float interactDistance = 2f;

    private bool isInteracting = false;

    void Update()
    {
        if (currentInteractable == null) return;
        if (isInteracting) return;
        if (!Input.GetKeyDown(KeyCode.E)) return;

        // Distance safety check
        if (Vector3.Distance(transform.position, currentInteractable.transform.position) > interactDistance)
            return;

        string tag = currentInteractable.tag;

        // 🌱 Plant interaction
        if (tag == "Plant")
        {
            if (!playerMovement.hasWateringCan)
            {
                Debug.Log("You need a watering can to water this plant!");
                return;
            }

            StartCoroutine(DoInteraction("Water", 5.5f, () =>
            {
                Debug.Log("Plant watered!");
            }));
        }

        // 🧹 Dirt interaction
        else if (tag == "Cleanable")
        {
            if (!playerMovement.hasBroom)
            {
                Debug.Log("You need a broom & stick to clean this!");
                return;
            }

            StartCoroutine(DoInteraction("Clean", 3.5f, () =>
            {
                Destroy(currentInteractable); // dirt disappears
                Debug.Log("Cleaned dirt!");
            }));
        }

        // 🚿 Watering Can pickup
        else if (tag == "WateringCan")
        {
            StartCoroutine(DoInteraction("PickUp", 1f, () =>
            {
                playerMovement.hasWateringCan = true;
                Destroy(currentInteractable);
                Debug.Log("Picked up Watering Can");
            }));
        }

        // 🧹 Broom + Stick pickup
        else if (tag == "BroomStick")
        {
            StartCoroutine(DoInteraction("PickUp", 1f, () =>
            {
                playerMovement.hasBroom = true;
                Destroy(currentInteractable);
                Debug.Log("Picked up Broom & Stick");
            }));
        }
    }

    private IEnumerator DoInteraction(string animTrigger, float duration, System.Action onComplete)
    {
        isInteracting = true;
        playerMovement.canMove = false;

        if (playerMovement.animator != null)
            playerMovement.animator.SetTrigger(animTrigger);

        yield return new WaitForSeconds(duration);

        onComplete?.Invoke();

        playerMovement.canMove = true;
        isInteracting = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Plant") ||
            other.CompareTag("Cleanable") ||
            other.CompareTag("WateringCan") ||
            other.CompareTag("BroomStick"))
        {
            currentInteractable = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}
