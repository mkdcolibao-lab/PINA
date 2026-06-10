using UnityEngine;
using System.Collections;

public class PlantInteract : MonoBehaviour
{
    [Header("Interaction UI")]
    public GameObject interactionCanvas;

    [Header("Water UI")]
    public GameObject waterDropUI;

    [Header("Tool Indicator (Arrow Only)")]
    public GameObject toolArrow;
    public GameObject requiredTool;

    [Header("Gauge Settings")]
    public float gaugeRestoreAmount = 20f;

    [Header("Timing")]
    public float cooldown = 60f;
    public float waterAnimDuration = 1.5f;

    private bool isPlayerNearby = false;
    private bool canWater = true;

    private PlayerMovement player;
    private TransformationGauge gauge;
    private Collider plantCollider;

    void Start()
    {
        gauge = FindObjectOfType<TransformationGauge>();
        plantCollider = GetComponent<Collider>();

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        if (toolArrow != null)
            toolArrow.SetActive(false);

        // IMPORTANT: droplet is now controlled ONLY by canWater
        UpdateWaterUI();
    }

    void UpdateWaterUI()
    {
        if (waterDropUI != null)
            waterDropUI.SetActive(canWater);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        isPlayerNearby = true;

        // TOOL LOGIC ONLY
        if (player.hasWateringCan)
        {
            if (interactionCanvas != null && canWater)
                interactionCanvas.SetActive(true);

            if (toolArrow != null)
                toolArrow.SetActive(false);
        }
        else
        {
            if (toolArrow != null)
                toolArrow.SetActive(true);

            if (interactionCanvas != null)
                interactionCanvas.SetActive(false);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNearby = false;
        player = null;

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        if (toolArrow != null)
            toolArrow.SetActive(false);
    }

    void Update()
    {
        if (!isPlayerNearby || player == null || !canWater)
            return;

        if (player.hasWateringCan)
        {
            if (interactionCanvas != null)
                interactionCanvas.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                StartCoroutine(WaterPlant());
            }
        }
        else
        {
            if (toolArrow != null)
                toolArrow.SetActive(true);

            if (interactionCanvas != null)
                interactionCanvas.SetActive(false);
        }
    }

    private IEnumerator WaterPlant()
    {
        canWater = false;
        UpdateWaterUI(); // hide droplet immediately

        if (plantCollider != null)
            plantCollider.enabled = false;

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        if (toolArrow != null)
            toolArrow.SetActive(false);

        player.canMove = false;

        if (player.animator != null)
            player.animator.SetTrigger("Water");

        yield return new WaitForSeconds(waterAnimDuration);

        if (gauge != null)
            gauge.AddGauge(gaugeRestoreAmount);

        ScoreManager.Instance.AddScore(10);
        ScorePopup.Instance.ShowPopup(10);

        player.canMove = true;

        yield return new WaitForSeconds(cooldown);

        canWater = true;
        UpdateWaterUI(); // show droplet again

        if (plantCollider != null)
            plantCollider.enabled = true;

        // UI returns only if player is still there
        if (isPlayerNearby && player != null)
        {
            if (player.hasWateringCan && interactionCanvas != null)
                interactionCanvas.SetActive(true);
        }
    }
}