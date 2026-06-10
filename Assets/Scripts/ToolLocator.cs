using UnityEngine;

public class ToolLocator : MonoBehaviour
{
    public static ToolLocator Instance;

    [Header("Drag your tool objects from scene here")]
    public Transform wateringCan;
    public Transform broomStick;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Get tool by name
    public Transform GetTool(string toolName)
    {
        switch (toolName)
        {
            case "WateringCan":
                return wateringCan;
            case "Broom":
                return broomStick;
            default:
                return null;
        }
    }
}
