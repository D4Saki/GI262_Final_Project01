using UnityEngine;

public class CheckpointFlag : MonoBehaviour, IInteractable
{
    [Header("Visuals")]
    public SpriteRenderer flagSprite;
    public Color lockedColor = Color.red;
    public Color unlockedIdleColor = Color.white;
    public Color activatedColor = Color.green;

    [Header("Lock Settings")]
    [SerializeField] private bool isLocked = false;
    [SerializeField] private int lockID = 0;

    private bool isActivated = false;

    public bool IsLocked => isLocked;
    public int LockID => lockID;

    private void Start()
    {
        UpdateFlagColor();
    }

    public void SetLockState(bool locked, int targetLockID)
    {
        isLocked = locked;
        lockID = targetLockID;
        UpdateFlagColor();
    }

    private void UpdateFlagColor()
    {
        if (flagSprite == null) return;
        if (isActivated) flagSprite.color = activatedColor;
        else flagSprite.color = isLocked ? lockedColor : unlockedIdleColor;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ถ้าไม่ได้ล็อคไว้ เดินชนแล้วเซฟอัตโนมัติเหมือนเดิม
        if (isActivated || isLocked) return;

        if (collision.CompareTag("Player"))
        {
            ActivateCheckpoint(collision.GetComponent<PlayerStats>());
        }
    }

    public bool CanInteract() => !isActivated && isLocked;

    public string GetInteractPrompt()
    {
        return CanInteract() ? $"กด [E] เพื่อปลดล็อคเสาธง (ต้องการกุญแจรหัส {lockID})" : "";
    }

    public void Interact(GameObject interactor)
    {
        if (isActivated || !isLocked) return;

        Inventory inventory = interactor.GetComponent<Inventory>();
        if (inventory == null) return;

        KeyItem matchingKey = inventory.FindKeyForTarget(lockID);
        if (matchingKey != null)
        {
            matchingKey.Use();
            isLocked = false;
            Debug.Log("ปลดล็อคเสาธงสำเร็จ!");
            ActivateCheckpoint(interactor.GetComponent<PlayerStats>());
        }
        else
        {
            Debug.LogWarning($"เสาธงถูกล็อคอยู่! ต้องการกุญแจรหัส {lockID}");
        }
    }

    private void ActivateCheckpoint(PlayerStats stats)
    {
        if (stats == null) return;

        isActivated = true;
        stats.SetCheckpoint(transform.position);
        UpdateFlagColor();
        Debug.Log("บันทึกจุด Checkpoint เรียบร้อย!");
    }
}