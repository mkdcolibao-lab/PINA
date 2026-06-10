using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Time Settings")]
    public int startHour = 6;
    public int endHour = 26; // 2 AM next day
    public float realSecondsPerGameHour = 43f;
    [Range(0.1f, 10f)] public float timeMultiplier = 1f;

    [Header("UI Display")]
    public TMP_Text clockText;

    [Header("Lighting Settings")]
    public Light directionalLight;
    public Gradient lightColor;
    public float baseLightTransitionSpeed = 1f;

    [Header("Sleep / Cutscene")]
    [Tooltip("Hour (24h) after which player auto-transforms if not slept (e.g. 21 = 9 PM)")]
    public float sleepDeadlineHour = 21f;
    public VideoPlayer pineappleCutscene; // optional
    public GameObject retryButton; // optional panel/button

    // runtime
    private float _currentTime;
    public float CurrentTime => _currentTime; // read-only for other scripts

    private float nextDisplayTime;
    private float currentLightLerp = 0f;
    private bool isSleeping = false;
    private bool hasTransformed = false;
    private bool hasSleptThisDay = false;

    void Start()
    {
        _currentTime = startHour;
        nextDisplayTime = startHour;
        UpdateClockUI();
        UpdateLighting();

        if (retryButton != null) retryButton.SetActive(false);
        if (pineappleCutscene != null) pineappleCutscene.loopPointReached += OnCutsceneEnd;
    }

    void Update()
    {
        // If cutscene is playing or sleeping, stop normal progression
        if (isSleeping || hasTransformed) return;

        // Advance time
        _currentTime += (Time.deltaTime / realSecondsPerGameHour) * timeMultiplier;

        // Loop to next day (keep value continuous but wrapped for display)
        if (_currentTime >= endHour)
        {
            // new day
            _currentTime = startHour;
            hasSleptThisDay = false;
        }

        // Lighting & UI
        UpdateLighting();

        if (_currentTime >= nextDisplayTime)
        {
            UpdateClockUI();
            nextDisplayTime += (10f / 60f); // 10 minutes step
        }

        // Sleep deadline check (use mod24 to map >24 hours correctly)
        float hour24 = _currentTime % 24f;
        if (!hasSleptThisDay && !hasTransformed && hour24 >= sleepDeadlineHour)
        {
            // player stayed up too late
            TriggerPineappleTransformation();
        }
    }

    // -------------------------
    // Public sleep API (bed calls this)
    // -------------------------
    public void GoToNextDay()
    {
        // Only callable when allowed by SleepSystem (bed script enforces allowed time)
        isSleeping = true;

        _currentTime = startHour; // reset to morning
        nextDisplayTime = startHour;
        hasSleptThisDay = true;

        UpdateClockUI();
        UpdateLighting();

        isSleeping = false;
        Debug.Log("[TimeManager] Player slept -> new day (6 AM)");
    }

    // -------------------------
    // Pineapple / Cutscene
    // -------------------------
    private void TriggerPineappleTransformation()
    {
        hasTransformed = true;
        isSleeping = true;
        Debug.Log("[TimeManager] Missed sleep deadline -> auto-transforming");

        if (pineappleCutscene != null)
        {
            pineappleCutscene.gameObject.SetActive(true);
            pineappleCutscene.Play();
        }
        else
        {
            // fallback: show retry immediately
            if (retryButton != null) retryButton.SetActive(true);
            Time.timeScale = 0f; // pause game if desired
        }
    }

    void OnCutsceneEnd(VideoPlayer vp)
    {
        if (retryButton != null) retryButton.SetActive(true);
        // don't automatically un-pause here; let retry handle scene reload
    }

    public void RetryGame()
    {
        // unpause, reload scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // -------------------------
    // UI & Lighting (included so no missing method errors)
    // -------------------------
    void UpdateClockUI()
    {
        int hours = Mathf.FloorToInt(_currentTime);
        int minutes = Mathf.FloorToInt((_currentTime - hours) * 60f);
        string suffix = (hours >= 12 && hours < 24) ? "PM" : "AM";

        int displayHour = hours % 12;
        if (displayHour == 0) displayHour = 12;

        if (clockText != null)
            clockText.text = $"{displayHour:00}:{minutes:00} {suffix}";
    }

    void UpdateLighting()
    {
        if (directionalLight == null) return;

        // Map hour to 0-24 normalized easily:
        float hour = _currentTime % 24f;

        // Sun rotation: visible from 6 to 18
        float sunAngle;
        if (hour >= 6f && hour <= 18f)
        {
            // dayNorm 0..1 between 6AM and 6PM
            float dayNorm = (hour - 6f) / 12f;
            sunAngle = Mathf.Lerp(-15f, 195f, dayNorm);
        }
        else if (hour < 6f)
        {
            sunAngle = -15f; // before sunrise: low under-horizon
        }
        else
        {
            sunAngle = 195f; // after sunset: under-horizon
        }
        directionalLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

        // Intensity based on discrete time ranges (guarantees 6AM visible)
        float targetIntensity;
        if (hour >= 5f && hour < 6f) // pre-dawn
            targetIntensity = Mathf.Lerp(0.05f, 0.3f, (hour - 5f) / 1f);
        else if (hour >= 6f && hour < 8f) // sunrise
            targetIntensity = Mathf.Lerp(0.3f, 1f, (hour - 6f) / 2f);
        else if (hour >= 8f && hour < 17f) // full day
            targetIntensity = 1f;
        else if (hour >= 17f && hour < 19f) // sunset
            targetIntensity = Mathf.Lerp(1f, 0.2f, (hour - 17f) / 2f);
        else // night
            targetIntensity = 0.05f;

        // Smoothly move intensity (keeps transitions neat when timeMultiplier changes)
        directionalLight.intensity = Mathf.MoveTowards(directionalLight.intensity, targetIntensity,
            Time.deltaTime * baseLightTransitionSpeed * Mathf.Max(1f, timeMultiplier));

        // Color: for day use gradient between 6-18, else pick night color
        float colorT;
        if (hour >= 6f && hour <= 18f)
            colorT = (hour - 6f) / 12f; // 0..1
        else if (hour < 6f)
            colorT = 0f;
        else
            colorT = 1f;

        if (lightColor != null)
            directionalLight.color = lightColor.Evaluate(colorT);
    }

    public void ResetTime()
    {
        // Reset time back to morning
        _currentTime = startHour;
        nextDisplayTime = startHour;

        // Reset states
        isSleeping = false;
        hasTransformed = false;
        hasSleptThisDay = false;

        // Hide retry button
        if (retryButton != null)
        {
            retryButton.SetActive(false);
        }

        // Stop cutscene
        if (pineappleCutscene != null)
        {
            pineappleCutscene.Stop();
            pineappleCutscene.gameObject.SetActive(false);
        }

        // Restore UI + lighting
        UpdateClockUI();
        UpdateLighting();

        Debug.Log("[TimeManager] Time reset to morning");
    }

}
