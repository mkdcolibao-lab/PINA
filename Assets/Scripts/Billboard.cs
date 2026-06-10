using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        // SAFE CAMERA GET
        if (Camera.main != null)
        {
            cam = Camera.main.transform;
        }
        else
        {
            Debug.LogWarning("[Billboard] No MainCamera found!");
        }
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            // try again in case camera spawns later
            if (Camera.main != null)
                cam = Camera.main.transform;
            else
                return;
        }

        transform.LookAt(transform.position + cam.forward);
    }
}