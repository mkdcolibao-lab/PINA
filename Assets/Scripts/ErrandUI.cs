using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ErrandUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public Transform itemListParent;
    public GameObject itemTextPrefab;
    public Text timerText;

    [Header("System")]
    public ErrandManager errandManager;

    // runtime
    private Dictionary<string, List<Text>> itemTextMap = new Dictionary<string, List<Text>>();
    private bool lastQuestState = false;

    void Update()
    {
        if (errandManager == null) return;

        panel.SetActive(errandManager.IsQuestActive());

        // Detect quest start / end
        if (errandManager.IsQuestActive() != lastQuestState)
        {
            lastQuestState = errandManager.IsQuestActive();

            if (lastQuestState)
                BuildChecklist();
            else
                ClearChecklist();
        }

        if (!errandManager.IsQuestActive()) return;

        UpdateChecklist();
        UpdateTimer();
    }

    // ---------------- CHECKLIST ----------------

    void BuildChecklist()
    {
        ClearChecklist();

        List<string> questItems = errandManager.GetCurrentQuestItems();

        foreach (string item in questItems)
        {
            GameObject go = Instantiate(itemTextPrefab, itemListParent);
            Text txt = go.GetComponent<Text>();

            if (txt == null)
            {
                Debug.LogError("ItemTextPrefab has NO Text component!");
                return;
            }

            txt.text = "☐ " + item;
            txt.color = Color.white;

            if (!itemTextMap.ContainsKey(item))
                itemTextMap[item] = new List<Text>();

            itemTextMap[item].Add(txt);

            Debug.Log("UI created for: " + item);
        }
    }

    void UpdateChecklist()
    {
        Dictionary<string, int> collectedCount = errandManager.GetCollectedItemCounts();

        foreach (var pair in itemTextMap)
        {
            string itemName = pair.Key;
            List<Text> textList = pair.Value;

            int collected = collectedCount.ContainsKey(itemName)
                ? collectedCount[itemName]
                : 0;

            for (int i = 0; i < textList.Count; i++)
            {
                if (i < collected)
                {
                    textList[i].text = "☑ " + itemName;
                    textList[i].color = Color.green;
                }
                else
                {
                    textList[i].text = "☐ " + itemName;
                    textList[i].color = Color.white;
                }
            }
        }
    }

    void ClearChecklist()
    {
        foreach (Transform child in itemListParent)
            Destroy(child.gameObject);

        itemTextMap.Clear();
    }

    // ---------------- TIMER ----------------

    void UpdateTimer()
    {
        float t = errandManager.GetQuestTimeLeft();
        timerText.text = $"Time Left: {t:F1}s";
    }
}
