using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class TransformationGauge : MonoBehaviour
{
    [Header("Gauge Settings")]
    public float maxGauge = 100f;
    public float currentGauge;
    public float drainSpeed = 5f;

    private float baseDrainSpeed;

    [Header("UI")]
    public Slider gaugeSlider;
    public GameObject gaugeUIRoot; // IMPORTANT: parent of your gauge UI

    [Header("Cutscene")]
    public GameObject cutsceneUI;
    private VideoPlayer videoPlayer;

    [Header("Gameplay Root (optional but recommended)")]
    public GameObject gameplayRoot;

    private bool hasPlayed = false;

    void Awake()
    {
        baseDrainSpeed = drainSpeed;
        currentGauge = maxGauge;
    }

    void Start()
    {
        InitializeUI();
    }

    void OnEnable()
    {
        StartCoroutine(RebindAfterFrame());
    }

    IEnumerator RebindAfterFrame()
    {
        yield return null;
        InitializeUI();
    }

    void InitializeUI()
    {
        // 🔁 Re-find slider if missing
        if (gaugeSlider == null)
            gaugeSlider = FindObjectOfType<Slider>();

        if (gaugeSlider != null)
        {
            gaugeSlider.maxValue = maxGauge;
            gaugeSlider.value = currentGauge;
        }

        // 🎮 Ensure UI root is active when gameplay is active
        if (gaugeUIRoot != null && !hasPlayed)
        {
            gaugeUIRoot.SetActive(true);
        }

        // 🎬 Cutscene setup
        if (cutsceneUI != null)
        {
            videoPlayer = cutsceneUI.GetComponentInChildren<VideoPlayer>(true);
            cutsceneUI.SetActive(false);
        }
    }

    void Update()
    {
        if (hasPlayed) return;

        currentGauge -= drainSpeed * Time.deltaTime;
        currentGauge = Mathf.Clamp(currentGauge, 0f, maxGauge);

        if (gaugeSlider != null)
            gaugeSlider.value = currentGauge;

        if (currentGauge <= 0f)
        {
            PlayCutscene();
        }
    }

    public void AddGauge(float amount)
    {
        currentGauge += amount;
        currentGauge = Mathf.Clamp(currentGauge, 0f, maxGauge);

        if (gaugeSlider != null)
            gaugeSlider.value = currentGauge;
    }

    public void SetDrainMultiplier(float multiplier)
    {
        drainSpeed = baseDrainSpeed * multiplier;
    }

    public void ResetDrainSpeed()
    {
        drainSpeed = baseDrainSpeed;
    }

    void PlayCutscene()
    {
        hasPlayed = true;

        // 🧍 Lock player
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerMovement != null)
            playerMovement.LockMovement(true);

        // 🎵 Stop BGM
        if (BGMController.Instance != null)
            BGMController.Instance.FadeOut();

        // 🎮 Hide gameplay UI safely
        if (gaugeUIRoot != null)
            gaugeUIRoot.SetActive(false);

        // 🎬 Show cutscene
        if (cutsceneUI != null)
        {
            cutsceneUI.SetActive(true);

            if (videoPlayer != null)
            {
                videoPlayer.Stop();
                videoPlayer.Play();

                videoPlayer.loopPointReached -= EndCutscene;
                videoPlayer.loopPointReached += EndCutscene;
            }
        }
    }

    void EndCutscene(VideoPlayer vp)
    {
        // 🧍 Unlock player
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerMovement != null)
            playerMovement.LockMovement(false);

        // 🎵 Resume BGM
        if (BGMController.Instance != null)
            BGMController.Instance.FadeInMusic();

        // 🎮 Restore gameplay UI
        if (gaugeUIRoot != null)
            gaugeUIRoot.SetActive(true);

        StartCoroutine(RefreshUIAfterCutscene());
    }

    IEnumerator RefreshUIAfterCutscene()
    {
        yield return null;

        if (gaugeSlider != null)
        {
            gaugeSlider.maxValue = maxGauge;
            gaugeSlider.value = currentGauge;
        }

        Canvas.ForceUpdateCanvases();
    }

    public void ResetAfterFailure()
    {
        hasPlayed = false;

        currentGauge = maxGauge;

        if (gaugeSlider != null)
        {
            gaugeSlider.maxValue = maxGauge;
            gaugeSlider.value = currentGauge;
        }

        // Hide transformation cutscene UI
        if (cutsceneUI != null)
        {
            cutsceneUI.SetActive(false);
        }

        // Restore gameplay UI
        if (gaugeUIRoot != null)
        {
            gaugeUIRoot.SetActive(true);
        }

        // Unlock player
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();

        if (playerMovement != null)
        {
            playerMovement.LockMovement(false);
        }

        // Stop video if still playing
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
    }

}