using System.Collections.Generic;
using UnityEngine;

public class SimpleInventory : MonoBehaviour
{
    public List<string> items = new List<string>();

    public void AddItem(string itemName)
    {
        items.Add(itemName);
        Debug.Log("Inventory added: " + itemName);
    }

    public void ClearInventory()
    {
        items.Clear();
        Debug.Log("Inventory cleared");
    }

    public bool HasItems()
    {
        return items.Count > 0;
    }
}
