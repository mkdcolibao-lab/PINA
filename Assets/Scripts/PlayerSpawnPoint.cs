using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
    public static Vector3 spawnPosition;
    public static Quaternion spawnRotation;

    void Start()
    {
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;

        Debug.Log("Spawn saved at: " + spawnPosition);
    }

    public static void SaveSpawn(Transform t)
    {
        spawnPosition = t.position;
        spawnRotation = t.rotation;
    }


}