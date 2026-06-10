using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Rigidbody rb;

    public void TeleportToSpawn()
    {
        transform.position = PlayerSpawnPoint.spawnPosition;
        transform.rotation = PlayerSpawnPoint.spawnRotation;

        // Only reset physics if Rigidbody exists
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.Sleep();
        }
        Debug.Log("Teleporting to: " + PlayerSpawnPoint.spawnPosition);
    }

}