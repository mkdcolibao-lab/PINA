using UnityEngine;

public class AutoAddCollider : MonoBehaviour
{
    void Start()
    {
        // Check if object already has a collider
        Collider col = GetComponent<Collider>();

        // If it has a mesh and no collider, add one
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        if (meshFilter != null && col == null)
        {
            MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
            meshCollider.convex = false; // convex = true only for moving objects
        }

        // Special case: if it's a terrain, add a TerrainCollider
        Terrain terrain = GetComponent<Terrain>();
        if (terrain != null && col == null)
        {
            gameObject.AddComponent<TerrainCollider>();
        }
    }
}
