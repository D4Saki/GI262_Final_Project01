using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Inventory/Weapon Item")]
public class WeaponItem : Item
{
    [Header("Weapon Stats")]
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private int upgradeLevel = 1;
    [SerializeField] private int damageIncreasePerLevel = 3; // ดาเมจที่เพิ่มต่อการอัปเกรด 1 ขั้น

    public int AttackDamage => attackDamage;
    public int UpgradeLevel => upgradeLevel;

    public override void Use()
    {
        if (ownerStats == null) return;

        // สั่งสวมใส่อาวุธและบวกค่า STR ทันที
        ownerStats.EquipWeapon(this);
    }

    public void Upgrade()
    {
        upgradeLevel++;
        attackDamage += damageIncreasePerLevel;
        Debug.Log($"อัปเกรด {ItemName} เป็น Lv.{upgradeLevel} (ATK: {attackDamage})");

        // หากอาวุธชิ้นนี้กำลังสวมใส่อยู่ ให้รีเฟรชค่า STR บนตัวละครทันที
        if (ownerStats != null && ownerStats.EquippedWeapon == this)
        {
            ownerStats.RefreshWeaponStats();
        }
    }
}