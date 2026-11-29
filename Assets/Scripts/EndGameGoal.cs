using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameGoal : MonoBehaviour, IInteractable
{
    [Header("UI Settings")]
    [Tooltip("ชื่อของ Panel หน้าต่างจบด่านที่อยู่ภายใต้ Canvas")]
    public string uiPanelName = "EndGameUI";
    public GameObject stageClearUI;

    [Header("Lock Settings")]
    [SerializeField] private bool isLocked = false;
    [SerializeField] private int lockID = 0;

    private bool isTriggered = false;

    public bool IsLocked => isLocked;
    public int LockID => lockID;

    private void Start()
    {
        if (stageClearUI == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                Transform uiTransform = canvas.transform.Find(uiPanelName);
                if (uiTransform != null)
                {
                    stageClearUI = uiTransform.gameObject;
                }
            }
        }

        if (stageClearUI != null)
        {
            stageClearUI.SetActive(false);
        }
    }

    public void SetLockState(bool locked, int targetLockID)
    {
        isLocked = locked;
        lockID = targetLockID;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ถ้าไม่ได้ล็อคไว้ เดินชนแล้วจบด่านทันทีเหมือนเดิม
        if (isTriggered || isLocked) return;

        if (collision.CompareTag("Player"))
        {
            TriggerStageClear();
        }
    }

    public bool CanInteract() => !isTriggered && isLocked;

    public string GetInteractPrompt()
    {
        return CanInteract() ? $"กด [E] เพื่อไขประตูสู่ปราสาท (ต้องการกุญแจรหัส {lockID})" : "";
    }

    public void Interact(GameObject interactor)
    {
        if (isTriggered || !isLocked) return;

        Inventory inventory = interactor.GetComponent<Inventory>();
        if (inventory == null) return;

        KeyItem matchingKey = inventory.FindKeyForTarget(lockID);
        if (matchingKey != null)
        {
            matchingKey.Use();
            isLocked = false;
            Debug.Log("ปลดล็อคประตูเส้นชัยสำเร็จ!");
            TriggerStageClear();
        }
        else
        {
            Debug.LogWarning($"ประตูเส้นชัยถูกล็อคอยู่! ต้องการกุญแจรหัส {lockID}");
        }
    }

    private void TriggerStageClear()
    {
        isTriggered = true;
        Debug.Log("เคลียร์ด่านสำเร็จ (Stage Clear)!");

        if (stageClearUI != null)
        {
            stageClearUI.SetActive(true);
            Time.timeScale = 0f;
            PauseMenu.GameIsPaused = true;
        }
        else
        {
            Debug.LogWarning($"ไม่พบ UI ชื่อ '{uiPanelName}' ใน Canvas! ระบบจะโหลดด่านใหม่แทน");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}