using UnityEngine;

public class CleanInteraction : MonoBehaviour
{
    public GameObject interactionCanvas; // popup "[E] Clean"
    private bool isPlayerNearby = false;

    void Start()
    {
        if (interactionCanvas != null)
            interactionCanvas.SetActive(false); // hidden by default
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (interactionCanvas != null)
                interactionCanvas.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (interactionCanvas != null)
                interactionCanvas.SetActive(false);
        }
    }

    public bool IsPlayerNearby()
    {
        return isPlayerNearby;
    }
}
