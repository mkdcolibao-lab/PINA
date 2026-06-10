using UnityEngine;

public class AutoCameraSwitcher : MonoBehaviour
{
    [Header("Camera References")]
    public Camera mainCamera;        // Outside/orbit camera
    public Camera interiorCamera;    // Inside/house camera

    private void Start()
    {
        if (interiorCamera != null)
            interiorCamera.gameObject.SetActive(false); // Start off
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (mainCamera != null)
                mainCamera.gameObject.SetActive(false);

            if (interiorCamera != null)
                interiorCamera.gameObject.SetActive(true);

            Debug.Log("[AutoCameraSwitcher] Player entered building -> Interior camera ON");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (mainCamera != null)
                mainCamera.gameObject.SetActive(true);

            if (interiorCamera != null)
                interiorCamera.gameObject.SetActive(false);

            Debug.Log("[AutoCameraSwitcher] Player exited building -> Exterior camera ON");
        }
    }
}
