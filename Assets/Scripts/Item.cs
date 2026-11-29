using UnityEngine;

public abstract class Item : ScriptableObject
{
    [Header("Base Item Info")]
    [SerializeField] private int itemID;
    [SerializeField] private string itemName;
    [SerializeField] private int requiredLevel = 1;
    [SerializeField] private Sprite icon; // เผื่อใช้แสดงรูปในช่องกระเป๋า UI

    // Read-Only Properties ให้คลาสอื่นอ่านค่าได้โดยไม่เสียหลัก Encapsulation
    public int ItemID => itemID;
    public string ItemName => itemName;
    public int RequiredLevel => requiredLevel;
    public Sprite Icon => icon;

    // เก็บ Reference ของเจ้าของไอเทมตอนอยู่ในกระเป๋า (ถูกส่งเข้ามาตอน AddItem)
    protected PlayerStats ownerStats;
    protected Inventory ownerInventory;

    public void Initialize(PlayerStats stats, Inventory inventory)
    {
        ownerStats = stats;
        ownerInventory = inventory;
    }

    // ตรงตาม Class Diagram: public virtual Use() : void
    public virtual void Use()
    {
        Debug.Log($"ใช้งานไอเทม: {itemName}");
    }
}