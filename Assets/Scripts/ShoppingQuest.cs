using UnityEngine;

public class ShoppingQuest : MonoBehaviour
{
    public ShopController shop;
    public TransformationGauge gauge;
    public float gaugeReward = 20f;
    public float gaugeDrainMultiplier = 2f;

    [HideInInspector] public bool isActive = false;

    public void StartQuest()
    {
        isActive = true;

        if (shop != null)
            shop.OpenShop();

        if (gauge != null)
            gauge.SetDrainMultiplier(gaugeDrainMultiplier);

        Debug.Log("🛒 Shopping Quest Started");
    }

    public void CompleteQuest()
    {
        isActive = false;

        if (shop != null)
            shop.CloseShop();

        if (gauge != null)
        {
            gauge.AddGauge(gaugeReward);
            gauge.SetDrainMultiplier(1f);
        }

        QuestManager manager = FindObjectOfType<QuestManager>();
        if (manager != null)
            manager.EndQuest();

        Debug.Log("✅ Shopping Quest Completed!");
    }
}
