using UnityEngine;

public class ToolHintZone : MonoBehaviour
{
    [Header("Required Tool")]
    public bool requiresBroom = true;

    [Header("UI")]
    public GameObject arrowCanvas; // Arrow pointing to tool

    private PlayerMovement player;
    private bool arrowActivated = false;
    private bool completed = false;

    private void Start()
    {
        if (arrowCanvas != null)
            arrowCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        // If already completed, never activate again
        if (completed) return;

        // Player already has the tool → permanently complete
        if (HasRequiredTool())
        {
            completed = true;
            return;
        }

        // Activate arrow once
        if (!arrowActivated)
        {
            arrowActivated = true;

            if (arrowCanvas != null)
                arrowCanvas.SetActive(true);
        }
    }

    private void Update()
    {
        if (!arrowActivated || completed || player == null) return;

        // Once tool is obtained → permanently disable arrow
        if (HasRequiredTool())
        {
            completed = true;

            if (arrowCanvas != null)
                arrowCanvas.SetActive(false);
        }
    }

    private bool HasRequiredTool()
    {
        if (requiresBroom)
            return player.hasBroom;

        return false;
    }
}
