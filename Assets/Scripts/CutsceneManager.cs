using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class CutsceneManager : MonoBehaviour
{
    [Header("Video")]
    public VideoPlayer cutscenePlayer;

    [Header("UI")]
    public GameObject retryButton;
    public GameObject cutscenePanel;

    void Start()
    {
        // Hide retry button at start
        if (retryButton != null)
        {
            retryButton.SetActive(false);
        }

        // Subscribe to cutscene end event
        if (cutscenePlayer != null)
        {
            cutscenePlayer.loopPointReached += OnCutsceneEnd;
        }
    }

    void OnCutsceneEnd(VideoPlayer vp)
    {
        Debug.Log("Cutscene finished!");

        // Show retry button
        if (retryButton != null)
        {
            retryButton.SetActive(true);
        }
    }

    // =========================
    // RETRY GAME
    // =========================
    public void RetryGame()
    {
        Debug.Log("Retry button clicked!");

        // Hide retry button
        if (retryButton != null)
        {
            retryButton.SetActive(false);
        }

        // Hide entire cutscene panel
        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }

        // Stop cutscene video
        if (cutscenePlayer != null)
        {
            cutscenePlayer.Stop();
        }

        // Retry gameplay directly
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.RetryGame();
        }
    }

    void OnDestroy()
    {
        // Cleanup event
        if (cutscenePlayer != null)
        {
            cutscenePlayer.loopPointReached -= OnCutsceneEnd;
        }
    }
}