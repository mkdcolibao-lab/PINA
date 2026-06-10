using UnityEngine;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;        
    public Text questItemText;      
    public Text timerText;          

    [Header("System")]
    public QuestManager questManager;

    private bool lastQuestState = false;
    private float questTimeLeft = 0f;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void Update()
    {
        if (questManager == null) return;

        
        panel.SetActive(questManager.questActive);

        
        if (questManager.questActive != lastQuestState)
        {
            lastQuestState = questManager.questActive;

            if (lastQuestState)
                OnQuestStart();
            else
                OnQuestEnd();
        }

        if (!questManager.questActive) return;

        UpdateQuestItemText();
        UpdateTimer();
    }
    
    void OnQuestStart()
    {
        questTimeLeft = 43f; 
        if (questItemText != null)
            questItemText.text = "Find: " + questManager.targetItemName;
    }

    void OnQuestEnd()
    {
        questTimeLeft = 0f;
        if (questItemText != null)
            questItemText.text = "";
        if (timerText != null)
            timerText.text = "";
    }
    
    void UpdateQuestItemText()
    {
        if (questItemText != null)
            questItemText.text = "Find: " + questManager.targetItemName;
    }

    void UpdateTimer()
    {
        questTimeLeft -= Time.deltaTime;
        if (timerText != null)
            timerText.text = $"Time Left: {questTimeLeft:F1}s";

        if (questTimeLeft <= 0f)
            questManager.EndQuest();
    }
}
