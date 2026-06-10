using UnityEngine;
using TMPro;
using System.Collections;

public class ReminderManager : MonoBehaviour
{
    public static ReminderManager Instance;

    [Header("UI")]
    public GameObject reminderPanel;
    public TextMeshProUGUI reminderText;

    [Header("Time Settings")]
    public int startReminderHour = 8;

    private TimeManager timeManager;
    private int lastReminderHour = -1;

    private bool reminderVisible = false;

    [Header("Typewriter Settings")]
    public float typeSpeed = 0.03f;
    private Coroutine typingCoroutine;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        timeManager = FindObjectOfType<TimeManager>();

        if (reminderPanel != null)
            reminderPanel.SetActive(false);
    }

    void Update()
    {
        if (timeManager == null)
            return;

        int currentHour = Mathf.FloorToInt(timeManager.CurrentTime);

        // =========================
        // NPC REMINDER (NO AUTO HIDE)
        // =========================
        if (currentHour >= startReminderHour)
        {
            if (currentHour != lastReminderHour)
            {
                ShowReminder("Aling Rosa: Pina! Pina! May utos ako sayo!");
                lastReminderHour = currentHour;
            }
        }
    }

    // =========================
    // NORMAL REMINDER (STAYS)
    // =========================
    public void ShowReminder(string message)
    {
        reminderVisible = true;

        if (reminderPanel != null)
        {
            reminderPanel.SetActive(true);

            CanvasGroup cg = reminderPanel.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.alpha = 1f;
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(message));

        // NO AUTO HIDE (important)
    }

    // =========================
    // WRONG ITEM MESSAGE (2 SEC + FADE)
    // =========================
    public void ShowWrongItemMessage()
    {
        StartCoroutine(WrongItemRoutine());
    }

    IEnumerator WrongItemRoutine()
    {
        reminderVisible = true;

        if (reminderPanel != null)
            reminderPanel.SetActive(true);

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText("Aling Rosa: mali itong gamit na binigay mo!"));

        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(FadeOut(reminderPanel));

        reminderVisible = false;
    }

    // =========================
    // CORRECT ITEM MESSAGE (NOW WITH FADE TOO)
    // =========================
    public void ShowCorrectItemMessage()
    {
        StartCoroutine(CorrectItemRoutine());
    }

    IEnumerator CorrectItemRoutine()
    {
        reminderVisible = true;

        string[] messages =
        {
            "Aling Rosa: Magaling! Tamang gamit ang dinala mo!",
            "Aling Rosa: Salamat! Sakto ang napili mong item!",
            "Aling Rosa: Ayos! Tama ang naibigay mo!",
            "Aling Rosa: Magaling ka! Tama ang desisyon mo!"
        };

        string selectedMessage = messages[Random.Range(0, messages.Length)];

        if (reminderPanel != null)
            reminderPanel.SetActive(true);

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(selectedMessage));

        // show a bit longer before fade
        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(FadeOut(reminderPanel));

        reminderVisible = false;
    }

    // =========================
    // TYPEWRITER EFFECT
    // =========================
    IEnumerator TypeText(string message)
    {
        if (reminderText == null)
            yield break;

        reminderText.text = "";

        foreach (char letter in message)
        {
            reminderText.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    // =========================
    // PLAYER CLOSES REMINDER
    // =========================
    public void HideReminder()
    {
        reminderVisible = false;

        if (reminderPanel != null)
            reminderPanel.SetActive(false);
    }

    public bool IsReminderVisible()
    {
        return reminderVisible;
    }

    // =========================
    // FADE OUT (USED BY WRONG + CORRECT)
    // =========================
    IEnumerator FadeOut(GameObject panel)
    {
        if (panel == null)
            yield break;

        CanvasGroup cg = panel.GetComponent<CanvasGroup>();

        if (cg == null)
            cg = panel.AddComponent<CanvasGroup>();

        while (cg.alpha > 0)
        {
            cg.alpha -= Time.deltaTime * 2f;
            yield return null;
        }

        cg.alpha = 1f;
        panel.SetActive(false);
    }
}