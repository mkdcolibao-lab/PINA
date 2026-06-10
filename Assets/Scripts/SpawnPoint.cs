using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public string spawnPointID; // must match portal’s target ID

    private void OnDrawGizmos()
    {
        // This part is safe for builds
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        // This part is ONLY for the Editor
#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, spawnPointID);
#endif
    }
}