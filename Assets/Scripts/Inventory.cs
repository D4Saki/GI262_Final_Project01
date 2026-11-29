using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> items = new List<Item>();

    // เปิดให้อ่านรายการไอเทมได้อย่างเดียว (สำหรับ UI และ SaveSystem)
    public IReadOnlyList<Item> Items => items;

    private PlayerStats playerStats;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    public void AddItem(Item item)
    {
        if (item == null) return;

        // สร้างสำเนา (Runtime Instance) เพื่อไม่ให้การ Upgrade() ไปแก้ทับไฟล์ ScriptableObject ต้นฉบับ
        Item runtimeItem = Instantiate(item);
        runtimeItem.Initialize(playerStats, this);

        items.Add(runtimeItem);
        Debug.Log($"เก็บไอเทม [{runtimeItem.ItemName}] เข้ากระเป๋าแล้ว!");

        // ถ้าไอเทมที่เก็บเป็นอาวุธ ให้เรียก Use() เพื่อสวมใส่และบวก STR ทันที
        if (runtimeItem is WeaponItem weapon)
        {
            weapon.Use();
        }
    }

    public void RemoveItem(Item item)
    {
        if (item == null || !items.Contains(item)) return;

        // ถ้าลบอาวุธที่กำลังสวมใส่อยู่ ให้ถอดค่าโบนัส STR ออกด้วย
        if (playerStats != null && playerStats.EquippedWeapon == item)
        {
            playerStats.UnequipWeapon();
        }

        items.Remove(item);
        Destroy(item); // ทำลายสำเนา Runtime ScriptableObject ทิ้ง
    }

    // เมธอดตัวช่วยสำหรับระยะที่ 4: ค้นหากุญแจในกระเป๋าที่ปลดล็อคเป้าหมาย ID นั้นได้
    public KeyItem FindKeyForTarget(int targetID)
    {
        foreach (Item item in items)
        {
            if (item is KeyItem key && key.UnlockTargetID == targetID)
            {
                return key;
            }
        }
        return null;
    }
}