using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlaneObjectPair
{
    public GameObject plane;   
    public GameObject prefab;  
}

public class QuestManager : MonoBehaviour
{
    [Header("Quest Settings")]
    public List<PlaneObjectPair> planeObjectPairs;
    [HideInInspector] public bool questActive = false;
    [HideInInspector] public string targetItemName;

    private GameObject spawnedTargetObject;
    private List<GameObject> spawnedObjects = new List<GameObject>(); 

    [Header("References")]
    public SimpleInventory playerInventory;
    public TransformationGauge gauge;
    public QuestUI questUI;

    // -------------------------
    // START QUEST
    // -------------------------
    public void StartQuest()
    {
        if (planeObjectPairs.Count == 0) return;

        questActive = true;

        // Get valid objects
        List<PlaneObjectPair> available = planeObjectPairs.FindAll(p => p.prefab != null);
        if (available.Count == 0)
        {
            Debug.LogWarning("No objects available to spawn!");
            return;
        }

        // 🔹 Shuffle planes/objects
        Shuffle(available);

        // 🔹 Pick random target
        PlaneObjectPair chosen = available[Random.Range(0, available.Count)];
        targetItemName = chosen.prefab.name;

        // 🔹 Spawn objects
        foreach (PlaneObjectPair pair in available)
        {
            Transform plane = pair.plane.transform;

            Vector3 spawnPos = GetSpawnPosition(plane, pair.prefab);

            GameObject obj = Instantiate(pair.prefab, spawnPos, Quaternion.identity);
            spawnedObjects.Add(obj);

            if (pair == chosen)
                spawnedTargetObject = obj;
        }

        // Double gauge drain
        gauge.SetDrainMultiplier(2f);

        Debug.Log("[QuestManager] Quest started! Find: " + targetItemName);
    }

    // -------------------------
    // COLLECT ITEM
    // -------------------------
    public void CollectItem(string itemName, GameObject itemObject)
    {
        if (!questActive) return;

        if (itemName == targetItemName)
        {
            gauge.AddGauge(40f);

            // CORRECT ITEM SCORE
            ScoreManager.Instance.AddScore(15);
            ScorePopup.Instance.ShowPopup(15);
            ReminderManager.Instance.ShowCorrectItemMessage();

            EndQuest();
            Debug.Log("[QuestManager] Correct item delivered!");
        }
        else
        {
            // WRONG ITEM PENALTY
            ScoreManager.Instance.RemoveScore(5);
            ScorePopup.Instance.ShowPopup(-5);
            ReminderManager.Instance.ShowWrongItemMessage();

            Debug.Log("[QuestManager] Wrong item.");
        }
    }

    // -------------------------
    // END QUEST
    // -------------------------
    public void EndQuest()
    {
        questActive = false;
        gauge.ResetDrainSpeed();

        // 🔥 Proper destroy (no more Find bug)
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawnedObjects.Clear();

        Debug.Log("[QuestManager] Quest ended.");
    }

    // -------------------------
    // HEIGHT FIX (IMPORTANT)
    // -------------------------
    Vector3 GetSpawnPosition(Transform plane, GameObject prefab)
    {
        Collider planeCol = plane.GetComponent<Collider>();
        if (planeCol == null)
        {
            Debug.LogError("Plane missing collider!");
            return plane.position;
        }

        float planeTop = planeCol.bounds.max.y;

        Collider objCol = prefab.GetComponentInChildren<Collider>();
        float objectHeight = 0.5f;

        if (objCol != null)
            objectHeight = objCol.bounds.extents.y;

        return new Vector3(plane.position.x, planeTop + objectHeight, plane.position.z);
    }

    // -------------------------
    // SHUFFLE
    // -------------------------
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }
}