using UnityEngine;
using System.Collections.Generic;

public class ErrandManager : MonoBehaviour
{
    [Header("Time")]
    public TimeManager timeManager;
    public float questDuration = 43f; // 1 in-game hour
    public float questStartHour = 8f;
    public float lastQuestHour = -1f;

    [Header("Gauge")]
    public TransformationGauge gauge;
    public float rewardPerCorrectItem = 20f;
    public float penaltyPerWrongItem = 20f;

    [Header("Item Pools")]
    public string[] vegetableItems =
    {
        "Kangkong",
        "Talong",
        "Repolyo",
        "Kamatis",
        "Bawang",
        "Sibuyas",
        "Patatas",
        "Karot",
        "Luya",
        "Sitaw"
    };

    public string[] fruitItems =
    {
        "Mansanas",
        "Ponkan",
        "Pakwan",
        "Mangga",
        "Saging",
        "Papaya",
        "Limon",
        "Buko",
        "Peras",
        "Niyog"
    };

    // ---------------- RUNTIME ----------------
    private List<string> currentQuestItems = new List<string>();
    private List<string> collectedItems = new List<string>();
    private float questTimer;
    private bool questActive = false;

    // ---------------- UPDATE ----------------
    void Update()
    {
        if (!questActive) return;

        questTimer -= Time.deltaTime;

        if (questTimer <= 0f)
        {
            Debug.Log("❌ Quest failed (time up)");
            gauge.AddGauge(-20f);
            EndQuest();
        }
    }

    // ---------------- NPC INTERACTION ----------------
    public void TryInteract()
    {
        float hour = timeManager.CurrentTime % 24f;

        if (hour < questStartHour)
        {
            Debug.Log("NPC: Come back at 8 AM");
            return;
        }

        int hourInt = Mathf.FloorToInt(hour);

        if (questActive)
        {
            TryCompleteQuest();
            return;
        }

        if (hourInt == lastQuestHour)
        {
            Debug.Log("NPC: No new errands yet");
            return;
        }

        StartNewQuest(hourInt);
    }

    // ---------------- QUEST FLOW ----------------
    void StartNewQuest(int hourInt)
    {
        lastQuestHour = hourInt;
        questActive = true;
        questTimer = questDuration;

        currentQuestItems.Clear();
        collectedItems.Clear();

        for (int i = 0; i < 2; i++)
        {
            currentQuestItems.Add(GetRandomItem());
        }

        Debug.Log("🧺 NEW ERRAND:");
        foreach (string item in currentQuestItems)
            Debug.Log("- " + item);

        // Increase drain pressure
        gauge.SetDrainMultiplier(2f);
    }

    void TryCompleteQuest()
    {
        int correct = 0;
        int wrong = 0;

        List<string> tempQuest = new List<string>(currentQuestItems);

        foreach (string item in collectedItems)
        {
            if (tempQuest.Contains(item))
            {
                correct++;
                tempQuest.Remove(item);
            }
            else
            {
                wrong++;
            }
        }

        float reward = (correct * rewardPerCorrectItem) - (wrong * penaltyPerWrongItem);

        Debug.Log($"✅ Quest Result: +{reward} gauge");

        gauge.AddGauge(reward);
        EndQuest();
    }

    void EndQuest()
    {
        questActive = false;
        currentQuestItems.Clear();
        collectedItems.Clear();
        gauge.SetDrainMultiplier(1f);
    }

    // ---------------- ITEM COLLECTION ----------------
    public void CollectItem(string itemName)
    {
        if (!questActive) return;

        collectedItems.Add(itemName);
        Debug.Log("📦 Collected: " + itemName);
    }

    // ---------------- HELPERS ----------------
    string GetRandomItem()
    {
        bool pickFruit = Random.value > 0.5f;

        if (pickFruit)
            return fruitItems[Random.Range(0, fruitItems.Length)];
        else
            return vegetableItems[Random.Range(0, vegetableItems.Length)];
    }

    // ---------------- UI SUPPORT ----------------
    public bool IsQuestActive()
    {
        return questActive;
    }

    public List<string> GetCurrentQuestItems()
    {
        return currentQuestItems;
    }

    public bool IsItemCollected(string item)
    {
        return collectedItems.Contains(item);
    }

    public float GetQuestTimeLeft()
    {
        return questTimer;
    }
    public Dictionary<string, int> GetCollectedItemCounts()
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        foreach (string item in collectedItems)
        {
            if (!counts.ContainsKey(item))
                counts[item] = 0;

            counts[item]++;
        }

        return counts;
    }

}
