using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TutorialBookController : MonoBehaviour
{
    [Header("Pages")]
    public GameObject[] pages;

    [Header("Buttons")]
    public Button nextButton;
    public Button previousButton;

    [Header("ESC Hint")]
    public GameObject escHintObject;
    public Text escHintText;
    [TextArea(2, 4)]
    public string escMessage = "Press ESC to close the tutorial";

    [Header("Settings")]
    public float pageReadDelay = 5f;
    [Range(0f, 1f)]
    public float buttonVisibleAlpha = 0.5f; // 50% when active

    private int currentPageIndex = 0;
    private bool tutorialCompleted = false;
    private Coroutine nextDelayRoutine;

    void Start()
    {
        Time.timeScale = 0f;
        currentPageIndex = 0;
        tutorialCompleted = false;

        SetButtonAlpha(nextButton, 0f);
        SetButtonAlpha(previousButton, 0f);

        if (escHintObject != null)
            escHintObject.SetActive(false);

        if (escHintText != null)
            escHintText.text = escMessage;

        ShowPage();
        nextDelayRoutine = StartCoroutine(EnableNextAfterDelay());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && tutorialCompleted)
        {
            CloseBook();
        }
    }

    public void NextPage()
    {
        if (!nextButton.interactable) return;
        if (currentPageIndex >= pages.Length - 1) return;

        currentPageIndex++;

        if (currentPageIndex == pages.Length - 1)
        {
            tutorialCompleted = true;

            previousButton.interactable = true;
            SetButtonAlpha(previousButton, buttonVisibleAlpha);

            nextButton.interactable = true;
            SetButtonAlpha(nextButton, buttonVisibleAlpha);

            if (escHintObject != null)
                escHintObject.SetActive(true);

            StopNextCooldown();
        }

        ShowPage();

        if (!tutorialCompleted)
            RestartNextCooldown();
    }

    public void PreviousPage()
    {
        if (!tutorialCompleted) return;
        if (currentPageIndex <= 0) return;

        currentPageIndex--;
        ShowPage();

        nextButton.interactable = true;
        SetButtonAlpha(nextButton, buttonVisibleAlpha);
    }

    void ShowPage()
    {
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == currentPageIndex);

        if (!tutorialCompleted)
        {
            nextButton.interactable = false;
            SetButtonAlpha(nextButton, 0f);
        }
    }

    void RestartNextCooldown()
    {
        StopNextCooldown();
        nextDelayRoutine = StartCoroutine(EnableNextAfterDelay());
    }

    void StopNextCooldown()
    {
        if (nextDelayRoutine != null)
        {
            StopCoroutine(nextDelayRoutine);
            nextDelayRoutine = null;
        }
    }

    IEnumerator EnableNextAfterDelay()
    {
        yield return new WaitForSecondsRealtime(pageReadDelay);
        nextButton.interactable = true;
        SetButtonAlpha(nextButton, buttonVisibleAlpha);
    }

    void SetButtonAlpha(Button button, float alpha)
    {
        if (button == null) return;

        Image img = button.GetComponent<Image>();
        if (img != null)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }

        Text txt = button.GetComponentInChildren<Text>();
        if (txt != null)
        {
            Color c = txt.color;
            c.a = alpha;
            txt.color = c;
        }
    }

    void CloseBook()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}
