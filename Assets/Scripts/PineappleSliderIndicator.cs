using UnityEngine;
using UnityEngine.UI;

public class PineappleSliderIndicator : MonoBehaviour
{
    public Slider slider;
    public RectTransform fillArea;

    private RectTransform rect;

    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (slider == null || fillArea == null) return;

        float normalized = slider.normalizedValue;

        float width = fillArea.rect.width;

        Vector2 pos = rect.anchoredPosition;

        pos.x = Mathf.Lerp(
            -width / 2f,
            width / 2f,
            normalized
        );

        rect.anchoredPosition = pos;
    }
}