using UnityEngine;

public class ShopController : MonoBehaviour
{
    [Header("UI")]
    public GameObject shopCanvas;

    [Header("Player")]
    public MonoBehaviour playerController;

    [Header("Systems to Pause")]
    public TimeManager timeManager;
    public TransformationGauge gauge;
    public MonoBehaviour sunOrLightSystem;
    public SimpleInventory inventory;

    private bool isPlayerNearby = false;

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            OpenShop();
        }

        if (shopCanvas.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            Debug.Log("Press E to open shop");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }

    public void OpenShop()
    {
        shopCanvas.SetActive(true);
        PauseGame();
        UnlockCursorForUI();
    }

    public void CloseShop()
    {
        shopCanvas.SetActive(false);
        ResumeGame();
    }

    // 🔥 ONE FUNCTION FOR ALL SHOPS (VEG + FRUIT)
    public void BuyItem(string itemName)
    {
        if (inventory == null)
        {
            Debug.LogError("Inventory missing!");
            return;
        }

        inventory.AddItem(itemName);

        ErrandManager errandManager = FindObjectOfType<ErrandManager>();
        if (errandManager != null)
        {
            errandManager.CollectItem(itemName);
        }

        Debug.Log("🛒 Bought item: " + itemName);
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;

        if (playerController != null) playerController.enabled = false;
        if (timeManager != null) timeManager.enabled = false;
        if (gauge != null) gauge.enabled = false;
        if (sunOrLightSystem != null) sunOrLightSystem.enabled = false;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;

        if (playerController != null) playerController.enabled = true;
        if (timeManager != null) timeManager.enabled = true;
        if (gauge != null) gauge.enabled = true;
        if (sunOrLightSystem != null) sunOrLightSystem.enabled = true;

        LockCursorForGameplay();
    }

    private void UnlockCursorForUI()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void LockCursorForGameplay()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
