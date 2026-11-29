using System.Collections.Generic;
using UnityEngine;

public class TreasureChest : MonoBehaviour, IInteractable
{
    [Header("Chest Contents")]
    [SerializeField] private List<Item> containedItems = new List<Item>();

    [Header("Lock Settings")]
    [SerializeField] private bool isLocked = false;
    [SerializeField] private int lockID = 0;

    [Header("Visuals (Optional)")]
    [SerializeField] private SpriteRenderer chestRenderer;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openSprite;

    private bool isOpened = false;

    public bool IsLocked => isLocked;
    public int LockID => lockID;

    private void Start()
    {
        if (chestRenderer != null && closedSprite != null)
        {
            chestRenderer.sprite = closedSprite;
        }
    }

    // เผื่อใช้ในระยะที่ 5 กรณี MapGenerator สั่งเสกกุญแจกันด่านตันใส่หีบใบนี้
    public void AddItemToChest(Item item, bool lockChest = false, int targetLockID = 0)
    {
        if (item != null) containedItems.Add(item);
        if (lockChest)
        {
            isLocked = true;
            lockID = targetLockID;
        }
    }

    public bool CanInteract() => !isOpened;

    public string GetInteractPrompt()
    {
        if (isOpened) return "";
        if (isLocked) return $"กด [E] เพื่อปลดล็อคหีบ (ต้องการกุญแจรหัส {lockID})";
        return "กด [E] เพื่อเปิดหีบสมบัติ";
    }

    public void Interact(GameObject interactor)
    {
        if (isOpened) return;

        Inventory inventory = interactor.GetComponent<Inventory>();
        if (inventory == null) return;

        // กรณีหีบถูกล็อคอยู่
        if (isLocked)
        {
            KeyItem matchingKey = inventory.FindKeyForTarget(lockID);
            if (matchingKey != null)
            {
                matchingKey.Use(); // เรียกใช้กุญแจและลบออกจากกระเป๋า
                isLocked = false;
                Debug.Log("ปลดล็อคหีบสมบัติสำเร็จ!");
            }
            else
            {
                Debug.LogWarning($"หีบถูกล็อคอยู่! ต้องการกุญแจรหัส {lockID}");
                return;
            }
        }

        OpenChest(inventory);
    }

    private void OpenChest(Inventory inventory)
    {
        isOpened = true;

        if (chestRenderer != null && openSprite != null)
        {
            chestRenderer.sprite = openSprite;
        }

        if (containedItems.Count == 0)
        {
            Debug.Log("เปิดหีบแล้ว... แต่ข้างในว่างเปล่า!");
            return;
        }

        foreach (Item item in containedItems)
        {
            inventory.AddItem(item);
        }
    }
}