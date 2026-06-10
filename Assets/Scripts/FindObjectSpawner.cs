 using UnityEngine;

[System.Serializable]

public class PanelObjects

{
    public Transform panel;              
    public GameObject[] possibleObjects; 
}

public class FindObjectSpawner : MonoBehaviour
{

    [Header("Panels & Objects")]
    public PanelObjects[] panels;

    [Header("Correct Quest Object")]
    public GameObject correctObject; 


    [HideInInspector] public GameObject currentCorrectObject; 
    private GameObject[] spawnedObjects; 

    public void SpawnObjects()
    {
        ClearAllObjects();
        if (panels.Length == 0)
        {
            Debug.LogError("No panels assigned!");
            return;
        }

        spawnedObjects = new GameObject[panels.Length];
        bool correctSpawned = false;

        for (int i = 0; i < panels.Length; i++)
        {
            PanelObjects panelData = panels[i];
            if (panelData.possibleObjects.Length == 0) continue;

            
            int randIndex = Random.Range(0, panelData.possibleObjects.Length);
            GameObject prefab = panelData.possibleObjects[randIndex];

            
            GameObject spawned = Instantiate(prefab, panelData.panel.position, prefab.transform.rotation, panelData.panel);
            spawnedObjects[i] = spawned;

            if (!correctSpawned && prefab == correctObject)
            {
                currentCorrectObject = spawned;
                correctSpawned = true;
            }
        }

        
        if (!correctSpawned)
        {
            int index;
            do
            {
                index = Random.Range(0, panels.Length);
            } while (panels[index].possibleObjects.Length == 0);
            Transform panel = panels[index].panel;

            
            currentCorrectObject = Instantiate(correctObject, panel.position, correctObject.transform.rotation, panel);
            spawnedObjects[index] = currentCorrectObject;
        }

        Debug.Log("📦 Objects spawned. Correct quest object: " + correctObject.name);
    }

    public void ClearAllObjects()
    {
        if (spawnedObjects != null)
        {
            foreach (GameObject obj in spawnedObjects)
                if (obj != null) Destroy(obj);
        }

        currentCorrectObject = null;
    }

    public bool IsCorrectObject(GameObject obj)
    {
        return obj == currentCorrectObject;
    }
} 