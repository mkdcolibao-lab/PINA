using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    public string sceneToLoad;
    public string targetSpawnPointID;

    private bool playerNearby = false;

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log($"[ScenePortal] Player pressed E. Preparing to load scene '{sceneToLoad}' with target spawn '{targetSpawnPointID}'");

            if (PlayerSpawnManager.Instance != null)
            {
                PlayerSpawnManager.Instance.SetNextSpawnID(targetSpawnPointID);
                Debug.Log($"[ScenePortal] SetNextSpawnID called with '{targetSpawnPointID}'");
            }
            else
            {
                PlayerPrefs.SetString("LastSpawnID", targetSpawnPointID);
                Debug.Log($"[ScenePortal] No PlayerSpawnManager found, saved '{targetSpawnPointID}' to PlayerPrefs");
            }

            Debug.Log($"[ScenePortal] Loading scene '{sceneToLoad}'...");
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("[ScenePortal] Player entered portal trigger");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            Debug.Log("[ScenePortal] Player left portal trigger");
        }
    }
}
