using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class DirtSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject dirtPrefab;
    public int initialDirtCount = 2;
    public float respawnCooldown = 30f; // seconds

    [Header("Spawn Areas")]
    public Transform[] spawnPlanes; // now you can assign multiple planes in Inspector
    private Vector3[] planeSizes;

    [Header("Arrow & Tool References")]
    public GameObject toolArrowPrefab; // prefab canvas with arrow image
    public Transform requiredTool;     // the broom in scene

    private List<DirtObject> activeDirts = new List<DirtObject>();

    void Start()
    {
        if (spawnPlanes == null || spawnPlanes.Length == 0)
        {
            Debug.LogError("No spawn planes assigned!");
            return;
        }

        // Calculate plane sizes
        planeSizes = new Vector3[spawnPlanes.Length];
        for (int i = 0; i < spawnPlanes.Length; i++)
        {
            Renderer planeRenderer = spawnPlanes[i].GetComponent<Renderer>();
            if (planeRenderer != null)
                planeSizes[i] = planeRenderer.bounds.size;
            else
                planeSizes[i] = Vector3.one * 5f; // fallback size
        }

        // Spawn initial dirts
        for (int i = 0; i < initialDirtCount; i++)
            SpawnDirt();
    }

    void SpawnDirt()
    {
        // Pick a random plane
        int planeIndex = Random.Range(0, spawnPlanes.Length);
        Transform plane = spawnPlanes[planeIndex];
        Vector3 planeSize = planeSizes[planeIndex];

        // Random position on this plane
        Vector3 spawnPos = GetRandomPointInPlane(plane, planeSize);

        GameObject newDirt = Instantiate(dirtPrefab, spawnPos, Quaternion.identity);
        DirtObject dirtScript = newDirt.GetComponent<DirtObject>();

        if (dirtScript != null)
        {
            // Assign arrow & tool references
            if (toolArrowPrefab != null)
            {
                GameObject arrow = Instantiate(toolArrowPrefab, newDirt.transform);
                arrow.transform.localPosition = Vector3.up * 2f; // above dirt
                dirtScript.toolArrow = arrow;
            }

            dirtScript.requiredTool = requiredTool;

            dirtScript.OnCleaned += () =>
            {
                activeDirts.Remove(dirtScript);
                StartCoroutine(RespawnAfterCooldown(dirtScript));
            };
        }

        activeDirts.Add(dirtScript);
    }

    private IEnumerator RespawnAfterCooldown(DirtObject dirt)
    {
        yield return new WaitForSeconds(respawnCooldown);
        SpawnDirt();
    }

    private Vector3 GetRandomPointInPlane(Transform plane, Vector3 planeSize)
    {
        float x = Random.Range(-planeSize.x / 2f, planeSize.x / 2f);
        float z = Random.Range(-planeSize.z / 2f, planeSize.z / 2f);
        return new Vector3(plane.position.x + x, plane.position.y, plane.position.z + z);
    }
}
