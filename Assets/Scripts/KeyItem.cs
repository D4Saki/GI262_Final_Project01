using UnityEngine;

[CreateAssetMenu(fileName = "New Key", menuName = "Inventory/Key Item")]
public class KeyItem : Item
{
    [Header("Key Settings")]
    [SerializeField] private int unlockTargetID;

    public int UnlockTargetID => unlockTargetID;

    public override void Use()
    {
        Debug.Log($"ใช้กุญแจ [{ItemName}] สำหรับปลดล็อครหัส {unlockTargetID}");

        // ใช้แล้วให้ลบกุญแจดอกนี้ออกจากกระเป๋าทันที
        if (ownerInventory != null)
        {
            ownerInventory.RemoveItem(this);
        }
    }
}