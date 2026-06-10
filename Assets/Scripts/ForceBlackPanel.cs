using UnityEngine;
using UnityEngine.UI;

public class ForceBlackPanel : MonoBehaviour
{
    void Start()
    {
        Image img = GetComponent<Image>();

        if (img != null)
        {
            // Force solid black
            img.color = Color.black;

            // Force fully opaque
            Color c = img.color;
            c.a = 1f;
            img.color = c;

            // Disable raycast issues
            img.raycastTarget = false;
        }

        // Stretch fullscreen automatically
        RectTransform rt = GetComponent<RectTransform>();

        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}