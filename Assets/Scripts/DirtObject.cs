using UnityEngine;
using System.Collections;

public class DirtObject : MonoBehaviour
{
    [Header("Gauge Settings")]
    public float gaugeRestoreAmount = 20f;
    private bool isCleaned = false;

    [Header("Interaction UI")]
    public GameObject interactionCanvas; // "[E] Clean"

    [Header("Tool Indicator")]
    public GameObject toolArrow;      // World-space arrow prefab
    public Transform requiredTool;    // Broom & Stick in scene

    [Header("Animation Settings")]
    public string cleanAnimTrigger = "Clean";
    public float cleanDuration = 1.5f;

    public event System.Action OnCleaned; // event for spawner

    private PlayerMovement player;
    private TransformationGauge gauge;

    void Start()
    {
        gauge = FindObjectOfType<TransformationGauge>();

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        if (toolArrow != null)
            toolArrow.SetActive(false); // hide initially
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isCleaned) return;

        player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        if (player.hasBroom)
        {
            if (interactionCanvas != null)
                interactionCanvas.SetActive(true);
        }
        else
        {
            // Show arrow pointing to the broom
            if (toolArrow != null)
                toolArrow.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = null;

        // Hide interaction text only
        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);
    }

    void Update()
    {
        if (player == null || isCleaned) return;

        if (player.hasBroom)
        {
            if (toolArrow != null)
                toolArrow.SetActive(false);

            if (interactionCanvas != null && !interactionCanvas.activeSelf)
                interactionCanvas.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                StartCoroutine(DoCleaning());
            }
        }
        else
        {
            // Keep arrow active until broom picked
            if (toolArrow != null)
                toolArrow.SetActive(true);

            if (interactionCanvas != null && interactionCanvas.activeSelf)
                interactionCanvas.SetActive(false);

            if (Input.GetKeyDown(KeyCode.E))
                Debug.Log("You need a broom & stick to clean this!");
        }
    }

    private IEnumerator DoCleaning()
    {
        if (isCleaned) yield break;

        isCleaned = true;

        player.canMove = false;

        if (player.animator != null)
            player.animator.SetTrigger(cleanAnimTrigger);

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        yield return new WaitForSeconds(cleanDuration);

        if (gauge != null)
            gauge.AddGauge(gaugeRestoreAmount);

        ScoreManager.Instance.AddScore(5);
        ScorePopup.Instance.ShowPopup(5);

        OnCleaned?.Invoke();

        gameObject.SetActive(false);

        player.canMove = true;

        Debug.Log("Cleaned dirt! Gauge restored by " + gaugeRestoreAmount);
    }
}
