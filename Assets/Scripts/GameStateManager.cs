using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    public enum GameState
    {
        MainMenu,
        Cutscene,
        Gameplay
    }

    [Header("Scene Parents")]
    public GameObject mainMenuParent;
    public GameObject cutsceneParent;
    public GameObject gameplayParent;

    [Header("CANVASES")]
    public GameObject hudCanvas;
    public GameObject pauseMenuCanvas;

    [Header("Panels")]
    public GameObject pauseMenuPanel;
    public GameObject settingsPanel;

    [Header("Tutorial")]
    public TutorialUIManager tutorialUIManager;

    [Header("Cutscene")]
    public VideoPlayer cutsceneVideo;

    [Header("Audio")]
    public AudioSource bgmSource;

    [Header("Player Reference")]
    public PlayerRespawn playerRespawn;

    private GameState currentState;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        SetState(GameState.MainMenu);

        // Start fully visible
        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.fadeCanvasGroup.alpha = 0f;
        }
    }

    void Update()
    {
        if (currentState == GameState.Gameplay)
        {
            // Prevent pause while tutorial is open
            bool tutorialOpen = false;

            if (tutorialUIManager != null &&
                tutorialUIManager.tutorialPanel != null)
            {
                tutorialOpen = tutorialUIManager.tutorialPanel.activeSelf;
            }

            if (!tutorialOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    TogglePause();
                }
            }
        }
    }

    // =========================
    // GAME STATE SYSTEM
    // =========================
    public void SetState(GameState newState)
    {
        currentState = newState;

        // Disable all parents
        mainMenuParent.SetActive(false);
        cutsceneParent.SetActive(false);
        gameplayParent.SetActive(false);

        // Reset UI
        isPaused = false;

        pauseMenuCanvas.SetActive(false);
        pauseMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);

        hudCanvas.SetActive(false);

        Time.timeScale = 1;

        HandleAudio(newState);

        switch (currentState)
        {
            // =========================
            // MAIN MENU
            // =========================
            case GameState.MainMenu:

                mainMenuParent.SetActive(true);

                break;

            // =========================
            // CUTSCENE
            // =========================
            case GameState.Cutscene:

                cutsceneParent.SetActive(true);

                StartCutscene();

                break;

            // =========================
            // GAMEPLAY
            // =========================
            case GameState.Gameplay:

                gameplayParent.SetActive(true);

                hudCanvas.SetActive(true);

                // Open Tutorial Automatically
                if (tutorialUIManager != null)
                {
                    tutorialUIManager.OpenTutorial();
                }

                break;
        }
    }

    // =========================
    // PLAY GAME
    // =========================
    public void PlayGame()
    {
        Debug.Log("Play Button Clicked");

        StartCoroutine(
            ScreenFader.Instance.FadeTransition(() =>
            {
                SetState(GameState.Cutscene);
            })
        );
    }

    // =========================
    // RETRY GAME
    // =========================
    public void RetryGame()
    {
        Debug.Log("Retry Button Clicked");

        Time.timeScale = 1;

        StartCoroutine(
            ScreenFader.Instance.FadeTransition(() =>
            {
                // Skip cutscene and go directly to gameplay
                SetState(GameState.Gameplay);

                // Respawn player
                if (playerRespawn != null)
                {
                    playerRespawn.TeleportToSpawn();
                }

                // Reset Transformation Gauge
                TransformationGauge gauge = FindObjectOfType<TransformationGauge>();

                if (gauge != null)
                {
                    gauge.currentGauge = gauge.maxGauge;

                    if (gauge.gaugeSlider != null)
                    {
                        gauge.gaugeSlider.maxValue = gauge.maxGauge;
                        gauge.gaugeSlider.value = gauge.currentGauge;
                    }

                    gauge.ResetAfterFailure();

                    // Reset Time System
                    TimeManager timeManager = FindObjectOfType<TimeManager>();

                    if (timeManager != null)
                    {
                        timeManager.ResetTime();
                    }
                }

                // Resume BGM
                if (bgmSource != null)
                {
                    bgmSource.Play();
                }
            })
        );
    }

    // =========================
    // AUDIO
    // =========================
    void HandleAudio(GameState state)
    {
        if (bgmSource == null)
            return;

        // Pause during cutscene
        if (state == GameState.Cutscene)
        {
            bgmSource.Pause();
        }
        else
        {
            if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }
    }

    // =========================
    // CUTSCENE
    // =========================
    void StartCutscene()
    {
        if (cutsceneVideo != null)
        {
            cutsceneVideo.Stop();

            cutsceneVideo.Play();

            cutsceneVideo.loopPointReached -= OnCutsceneEnd;
            cutsceneVideo.loopPointReached += OnCutsceneEnd;
        }
        else
        {
            SetState(GameState.Gameplay);
        }
    }

    void OnCutsceneEnd(VideoPlayer vp)
    {
        StartCoroutine(
            ScreenFader.Instance.FadeTransition(() =>
            {
                SetState(GameState.Gameplay);

                if (bgmSource != null)
                {
                    bgmSource.Play();
                }
            })
        );
    }

    // =========================
    // PAUSE SYSTEM
    // =========================
    public void TogglePause()
    {
        isPaused = !isPaused;

        pauseMenuCanvas.SetActive(isPaused);

        pauseMenuPanel.SetActive(isPaused);

        hudCanvas.SetActive(!isPaused);

        Time.timeScale = isPaused ? 0 : 1;
    }

    // =========================
    // CONTINUE GAME
    // =========================
    public void ContinueGame()
    {
        isPaused = false;

        pauseMenuCanvas.SetActive(false);

        pauseMenuPanel.SetActive(false);

        hudCanvas.SetActive(true);

        Time.timeScale = 1;
    }

    // =========================
    // SETTINGS
    // =========================
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // =========================
    // MAIN MENU
    // =========================
    public void GoToMainMenu()
    {
        Time.timeScale = 1;

        StartCoroutine(
            ScreenFader.Instance.FadeTransition(() =>
            {
                SetState(GameState.MainMenu);
            })
        );
    }

    // =========================
    // EXIT GAME
    // =========================
    public void ExitGame()
    {
        Debug.Log("Exiting Game...");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // =========================
    // RESPAWN PLAYER
    // =========================
    public void RespawnPlayer()
    {
        Debug.Log("Respawn button clicked!");

        if (currentState != GameState.Gameplay)
        {
            Debug.Log("Not in Gameplay state");
            return;
        }

        if (playerRespawn == null)
        {
            Debug.Log("PlayerRespawn is NOT assigned");
            return;
        }

        playerRespawn.TeleportToSpawn();
    }
}