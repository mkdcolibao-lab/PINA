using UnityEngine;

public class InteractableTool : MonoBehaviour
{
    [Header("Tool Requirement")]
    public string requiredToolName; // "WateringCan" or "Broom"

    [Header("Interaction Settings")]
    public float interactionDuration = 3f; // time player animates interaction
    public bool destroysAfterInteraction = false; // true if the object disappears after interaction

    [Header("UI/Animation References")]
    public string animTrigger = "Interact"; // default animation trigger

    [HideInInspector] public bool isInteracting = false;
}
