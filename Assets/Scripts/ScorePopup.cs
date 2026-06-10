using UnityEngine;
using TMPro;
using System.Collections;

public class ScorePopup : MonoBehaviour
{
    public static ScorePopup Instance;

    public GameObject popupObject;
    public TextMeshProUGUI popupText;

    void Awake()
    {
        Instance = this;
        popupObject.SetActive(false);
    }

    public void ShowPopup(int amount)
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine(amount));
    }

    IEnumerator ShowRoutine(int amount)
    {
        popupObject.SetActive(true);

        if (amount > 0)
        {
            popupText.text = "+" + amount;
            popupText.color = Color.green;
        }
        else
        {
            popupText.text = amount.ToString();
            popupText.color = Color.red;
        }

        yield return new WaitForSeconds(1f);

        popupObject.SetActive(false);
    }
}