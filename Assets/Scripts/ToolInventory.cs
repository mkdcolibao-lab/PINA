using System.Collections.Generic;
using UnityEngine;

public class ToolInventory : MonoBehaviour
{
    [Header("Tool Models (attach player-hand models ONLY)")]
    public GameObject wateringCanModel; // player-hand version
    public GameObject broomStickModel;  // player-hand version
    public GameObject trashBagModel;    // player-hand version

    private List<ToolType> ownedTools = new List<ToolType>();
    private int currentIndex = 0;

    public ToolType CurrentTool
    {
        get
        {
            if (ownedTools.Count == 0)
                return ToolType.None;

            return ownedTools[currentIndex];
        }
    }

    void Update()
    {
        if (ownedTools.Count <= 1) return;

        if (Input.GetKeyDown(KeyCode.Z)) Scroll(-1);
        if (Input.GetKeyDown(KeyCode.X)) Scroll(1);
    }

    // Add tool to inventory
    public void AddTool(ToolType tool)
    {
        if (ownedTools.Contains(tool)) return;

        ownedTools.Add(tool);
        currentIndex = ownedTools.Count - 1;
        EquipCurrent();

        Debug.Log("[ToolInventory] Picked up: " + tool);
    }

    // Scroll left/right
    private void Scroll(int direction)
    {
        currentIndex += direction;

        if (currentIndex < 0) currentIndex = ownedTools.Count - 1;
        else if (currentIndex >= ownedTools.Count) currentIndex = 0;

        EquipCurrent();
    }

    // Enable equipped model only
    private void EquipCurrent()
    {
        // Disable all hand models first
        if (wateringCanModel) wateringCanModel.SetActive(false);
        if (broomStickModel) broomStickModel.SetActive(false);
        if (trashBagModel) trashBagModel.SetActive(false);

        // Enable the currently equipped tool
        switch (CurrentTool)
        {
            case ToolType.WateringCan:
                if (wateringCanModel) wateringCanModel.SetActive(true);
                break;
            case ToolType.BroomStick:
                if (broomStickModel) broomStickModel.SetActive(true);
                break;
            case ToolType.TrashBag:
                if (trashBagModel) trashBagModel.SetActive(true);
                break;
        }

        Debug.Log("Equipped tool: " + CurrentTool);
    }
}
