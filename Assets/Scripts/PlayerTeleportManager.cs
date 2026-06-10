using UnityEngine;

public class PlayerTeleportManager : MonoBehaviour
{
    public static bool justTeleported = false;

    // Call this to start cooldown
    public static void StartTeleportCooldown(float duration = 0.3f)
    {
        justTeleported = true;
        // Reset after duration
        Instance.Invoke(nameof(ResetTeleport), duration);
    }

    private static PlayerTeleportManager _instance;
    public static PlayerTeleportManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<PlayerTeleportManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("PlayerTeleportManager");
                    _instance = go.AddComponent<PlayerTeleportManager>();
                }
            }
            return _instance;
        }
    }

    private void ResetTeleport()
    {
        justTeleported = false;
    }
}
