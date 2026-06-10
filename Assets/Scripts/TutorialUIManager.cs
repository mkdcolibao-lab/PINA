using UnityEngine;
using UnityEngine.UI;

public class TutorialUIManager : MonoBehaviour
{
    public static TutorialUIManager Instance;

    [Header("UI")]
    public GameObject tutorialPanel;
    public Image tutorialImage;
    public GameObject openTutorialButton;

    [Header("Pages")]
    public Sprite[] tutorialPages;

    private int currentPage = 0;
    private bool isOpen = false;

    void Awake()
    {
        Instance = this;

        Debug.Log("TutorialUIManager Awake");
    }

    void Start()
    {
        // Make sure game is never stuck paused
        Time.timeScale = 1f;

        Debug.Log("TutorialUIManager Start");

        // Hide tutorial at start
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }

        // Hide open button at start
        if (openTutorialButton != null)
        {
            openTutorialButton.SetActive(false);
        }
    }

    // =========================
    // OPEN TUTORIAL
    // =========================
    public void OpenTutorial()
    {
        isOpen = true;

        // FREEZE ENTIRE GAME
        Time.timeScale = 0f;

        // Open tutorial panel
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
        }

        // Hide question mark button
        if (openTutorialButton != null)
        {
            openTutorialButton.SetActive(false);
        }

        currentPage = 0;

        UpdatePage();
    }

    // =========================
    // CLOSE TUTORIAL
    // =========================
    public void CloseTutorial()
    {
        isOpen = false;

        // RESUME GAME
        Time.timeScale = 1f;

        // Close tutorial panel
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }

        // Show question mark button again
        if (openTutorialButton != null)
        {
            openTutorialButton.SetActive(true);
        }
    }

    // =========================
    // NEXT PAGE
    // =========================
    public void NextPage()
    {
        Debug.Log("NEXT BUTTON CLICKED");

        if (tutorialPages == null || tutorialPages.Length == 0)
        {
            Debug.LogWarning("No tutorial pages assigned!");
            return;
        }

        if (currentPage < tutorialPages.Length - 1)
        {
            currentPage++;

            UpdatePage();
        }
    }

    // =========================
    // PREVIOUS PAGE
    // =========================
    public void PreviousPage()
    {
        Debug.Log("PREVIOUS BUTTON CLICKED");

        if (tutorialPages == null || tutorialPages.Length == 0)
        {
            Debug.LogWarning("No tutorial pages assigned!");
            return;
        }

        if (currentPage > 0)
        {
            currentPage--;

            UpdatePage();
        }
    }

    // =========================
    // UPDATE PAGE IMAGE
    // =========================
    void UpdatePage()
    {
        Debug.Log("Updating Page: " + currentPage);

        if (tutorialImage == null)
        {
            Debug.LogError("Tutorial Image is NULL!");
            return;
        }

        if (tutorialPages != null && tutorialPages.Length > 0)
        {
            tutorialImage.sprite = tutorialPages[currentPage];
        }
    }

    // =========================
    // CHECK IF OPEN
    // =========================
    public bool IsOpen()
    {
        return isOpen;
    }

    // =========================
    // SAFETY: Resume time if object destroyed
    // =========================
    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }
}