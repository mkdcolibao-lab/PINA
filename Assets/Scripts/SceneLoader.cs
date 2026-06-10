using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public Animator fadeAnimator;
    public string sceneToLoad;

    public void FadeToScene()
    {
        Debug.Log("Play button clicked, FadeOut triggered!");
        fadeAnimator.SetTrigger("FadeOut");
    }


    // Called by Animation Event
    public void OnFadeOutComplete()
    {
        SceneManager.LoadScene(sceneToLoad);
    }


}
