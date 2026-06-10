using UnityEngine;

public class FindObjectQuest : MonoBehaviour
{
    public FindObjectSpawner spawner;
    public TransformationGauge gauge;

    [HideInInspector] public bool isActive = false;
    [HideInInspector] public bool isCompleted = false;

    public float gaugeReward = 20f; // reward
    public float gaugeDrainMultiplier = 2f; // x2 drain while quest active

    private float originalDrain;

    void Start()
    {
        if (gauge != null)
            originalDrain = gauge.drainSpeed;
    }

    public void StartQuest()
    {
        isActive = true;
        isCompleted = false;

        if (spawner != null)
            spawner.SpawnObjects();

        if (gauge != null)
            gauge.SetDrainMultiplier(gaugeDrainMultiplier);

        Debug.Log("🧭 Find Object Quest Started: " + spawner.correctObject.name);
    }

    public void CompleteQuest()
    {
        if (!isActive) return;

        isCompleted = true;
        isActive = false;

        if (spawner != null)
            spawner.ClearAllObjects();

        if (gauge != null)
        {
            gauge.AddGauge(gaugeReward);
            gauge.SetDrainMultiplier(1f);
        }

        // Inform QuestManager
        QuestManager manager = FindObjectOfType<QuestManager>();
        if (manager != null)
            manager.EndQuest();

        Debug.Log("✅ Find Object Quest Completed!");
    }
}
