using UnityEngine;
using System.Collections;

public class SleepSystem : MonoBehaviour
{
    [Header("References")]
    public TimeManager timeManager;

    [Header("Quiz")]
    public GameObject quizCanvas;

    [Header("UI")]
    public GameObject sleepPromptUI;

    private bool isPlayerNear = false;
    private bool isSleeping = false;

    void Start()
    {
        if (quizCanvas != null)
            quizCanvas.SetActive(false);
    }

    void Update()
    {
        if (isSleeping) return;

        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            float hour = timeManager.CurrentTime % 24f;

            if (hour >= 19f || hour < 6f)
            {
                StartSleepQuiz();
            }
            else
            {
                Debug.Log("Too early to sleep.");
            }
        }
    }

    void StartSleepQuiz()
    {
        isSleeping = true;

        if (sleepPromptUI != null)
            sleepPromptUI.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(
            ScreenFader.Instance.FadeTransition(() =>
            {
                if (quizCanvas != null)
                    quizCanvas.SetActive(true);
            })
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;

            if (sleepPromptUI != null)
                sleepPromptUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;

            if (sleepPromptUI != null)
                sleepPromptUI.SetActive(false);
        }
    }
}