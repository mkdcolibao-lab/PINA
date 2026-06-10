using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawnManager : MonoBehaviour
{
    public static PlayerSpawnManager Instance;

    // next spawn ID to use when a scene loads
    private string nextSpawnID = "";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        // cleanup subscription
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Call this before loading the new scene.
    public void SetNextSpawnID(string spawnID)
    {
        nextSpawnID = spawnID;
        PlayerPrefs.SetString("LastSpawnID", spawnID); // optional persistent backup
        Debug.Log($"[PlayerSpawnManager] SetNextSpawnID -> '{spawnID}'");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(HandleSpawnAfterLoad());
    }

    private IEnumerator HandleSpawnAfterLoad()
    {
        if (string.IsNullOrEmpty(nextSpawnID))
            nextSpawnID = PlayerPrefs.GetString("LastSpawnID", "");

        if (string.IsNullOrEmpty(nextSpawnID))
        {
            Debug.Log("[PlayerSpawnManager] No nextSpawnID set, aborting spawn handling.");
            yield break;
        }

        Debug.Log($"[PlayerSpawnManager] Looking for spawn ID: '{nextSpawnID}' in scene '{SceneManager.GetActiveScene().name}'");

        SpawnPoint[] spawnPoints = null;
        GameObject player = null;
        int tries = 0;

        // wait until spawn points and player exist in the scene (longer wait for safety)
        while (tries < 300) // ~5 seconds at 60fps
        {
            tries++;

#if UNITY_2023_1_OR_NEWER
            spawnPoints = Object.FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
#else
            spawnPoints = FindObjectsOfType<SpawnPoint>();
#endif

            // Try to find by tag first
            var playersByTag = GameObject.FindGameObjectsWithTag("Player");
            if (playersByTag != null && playersByTag.Length > 0)
            {
                player = playersByTag[0];
            }

            // fallback: find by a common player script (if your player uses PlayerMovement)
            if (player == null)
            {
                var pmComp = FindObjectOfType<PlayerMovement>();
                if (pmComp != null)
                    player = pmComp.gameObject;
            }

            // additional fallback: find by name "Player"
            if (player == null)
            {
                var found = GameObject.Find("Player");
                if (found != null) player = found;
            }

            if (spawnPoints != null && spawnPoints.Length > 0 && player != null)
                break;

            yield return null;
        }

        // debug listing of found spawn points
        if (spawnPoints != null)
        {
            Debug.Log($"[PlayerSpawnManager] Found {spawnPoints.Length} SpawnPoint(s) in scene:");
            foreach (var sp in spawnPoints)
            {
                Debug.Log($"  - SpawnPoint id='{sp.spawnPointID}' at {sp.transform.position} (active={sp.gameObject.activeInHierarchy})");
            }
        }
        else
        {
            Debug.Log("[PlayerSpawnManager] No SpawnPoints found (spawnPoints == null).");
        }

        if (player == null)
        {
            Debug.LogWarning("[PlayerSpawnManager] Player object with tag 'Player' or PlayerMovement not found after scene load. " +
                             "Check that your player is present and tagged 'Player', or that a persistent player exists (not duplicated).");
            // show list of root objects (quick check)
            var roots = SceneManager.GetActiveScene().GetRootGameObjects();
            Debug.Log($"[PlayerSpawnManager] Root objects in scene ({roots.Length}):");
            foreach (var r in roots) Debug.Log("  - " + r.name);
            yield break;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("[PlayerSpawnManager] No SpawnPoint objects found in scene.");
            yield break;
        }

        // find matching spawn point
        foreach (var sp in spawnPoints)
        {
            if (sp.spawnPointID == nextSpawnID)
            {
                player.transform.position = sp.transform.position;
                player.transform.rotation = sp.transform.rotation;

                // try to reassign camera target if it exists
                var cameraOrbit = Camera.main?.GetComponent<CameraOrbitHorizontalyOnly>();
                if (cameraOrbit != null)
                {
                    cameraOrbit.target = player.transform;
                    Debug.Log("[PlayerSpawnManager] Camera target updated to new player.");
                }

                Debug.Log($"[PlayerSpawnManager] Teleported player to spawn ID '{nextSpawnID}' in scene '{SceneManager.GetActiveScene().name}'.");
                nextSpawnID = "";
                PlayerPrefs.DeleteKey("LastSpawnID");
                yield break;
            }
        }

        Debug.LogWarning($"[PlayerSpawnManager] SpawnPoint with ID '{nextSpawnID}' not found in the scene.");
    }
}
