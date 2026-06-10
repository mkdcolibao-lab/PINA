using UnityEngine;

public class QuestGiverNPC : MonoBehaviour
{
    [Header("References")]
    public QuestManager questManager;
    public Transform player;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public GameObject interactionCanvas;

    private TimeManager timeManager;
    private int lastQuestHourGiven = -1;

    void Start()
    {
        // Find player automatically
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
                player = playerObj.transform;
        }

        // Find TimeManager
        timeManager = FindObjectOfType<TimeManager>();

        if (timeManager == null)
            Debug.LogError("[QuestGiverNPC] No TimeManager found!");

        // Hide interaction UI at start
        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);
    }

    void Update()
    {
        if (questManager == null || player == null || timeManager == null)
            return;

        float distance = Vector3.Distance(player.position, transform.position);

        // =========================
        // SHOW/HIDE INTERACTION UI
        // =========================
        if (distance <= interactionDistance)
        {
            if (interactionCanvas != null && !interactionCanvas.activeSelf)
                interactionCanvas.SetActive(true);

            // Press E
            if (Input.GetKeyDown(interactKey))
            {
                HandleInteraction();
            }
        }
        else
        {
            if (interactionCanvas != null && interactionCanvas.activeSelf)
                interactionCanvas.SetActive(false);
        }
    }

    // =========================
    // MAIN INTERACTION
    // =========================
    void HandleInteraction()
    {
        // Hide reminder when talking to NPC
        if (ReminderManager.Instance != null)
        {
            ReminderManager.Instance.HideReminder();
        }

        // =========================
        // QUEST ACTIVE → CHECK DELIVERY
        // =========================
        if (questManager.questActive)
        {
            if (questManager.playerInventory.items.Count > 0)
            {
                string submittedItem = questManager.playerInventory.items[0];

                questManager.playerInventory.items.Remove(submittedItem);

                questManager.CollectItem(submittedItem, null);

                if (submittedItem == questManager.targetItemName)
                {
                    Debug.Log("[NPC] Quest completed!");
                }
                else
                {
                    Debug.Log("[NPC] Wrong item submitted!");
                }
            }
            else
            {
                Debug.Log("[NPC] You don't have any item!");
            }

            return;
        }

        // =========================
        // QUEST START
        // =========================
        int currentHour = Mathf.FloorToInt(timeManager.CurrentTime);

        // Too early
        if (currentHour < 8)
        {
            Debug.Log("[NPC] Come back at 8 AM!");
            return;
        }

        // New quest every hour
        if (currentHour != lastQuestHourGiven)
        {
            questManager.StartQuest();

            lastQuestHourGiven = currentHour;

            Debug.Log("[NPC] Quest started!");
        }
        else
        {
            Debug.Log("[NPC] Already received quest this hour.");
        }
    }
}