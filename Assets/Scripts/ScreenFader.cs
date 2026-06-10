using System;
using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    [Header("Fade Settings")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 1f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =========================
    // FADE OUT
    // =========================
    public IEnumerator FadeOut()
    {
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;

            fadeCanvasGroup.alpha =
                Mathf.Lerp(0f, 1f, time / fadeDuration);

            yield return null;
        }

        fadeCanvasGroup.alpha = 1f;
    }

    // =========================
    // FADE IN
    // =========================
    public IEnumerator FadeIn()
    {
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;

            fadeCanvasGroup.alpha =
                Mathf.Lerp(1f, 0f, time / fadeDuration);

            yield return null;
        }

        fadeCanvasGroup.alpha = 0f;
    }

    // =========================
    // FULL TRANSITION
    // =========================
    public IEnumerator FadeTransition(Action action)
    {
        yield return StartCoroutine(FadeOut());

        action?.Invoke();

        yield return StartCoroutine(FadeIn());
    }
}