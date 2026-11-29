using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Level & Equipment")]
    public int currentLevel = 1;
    private WeaponItem equippedWeapon;
    private float currentWeaponModifier = 0f;

    public WeaponItem EquippedWeapon => equippedWeapon;

    [Header("Base Stats Settings")]
    public float startingVIT = 10f;
    public float startingSTR = 10f;
    public float startingDEF = 5f;
    public float startingSTA = 50f;

    // Dictionary เก็บค่า Stats ทั้ง 4 อ้างอิงด้วย Enum ทำให้ O(1) ในการค้นหา
    public Dictionary<StatType, CharacterStat> stats;

    [Header("Current Status")]
    public float currentHealth;
    public float currentStamina;

    [Header("Stamina Regen Settings")]
    public float staminaRegenRate = 5f;
    public float staminaRegenDelay = 1.5f;
    private float lastStaminaUseTime;

    private Vector3 respawnPosition;

    private void Awake()
    {
        stats = new Dictionary<StatType, CharacterStat>()
        {
            { StatType.VIT, new CharacterStat(startingVIT) },
            { StatType.STR, new CharacterStat(startingSTR) },
            { StatType.DEF, new CharacterStat(startingDEF) },
            { StatType.STA, new CharacterStat(startingSTA) }
        };

        currentHealth = GetMaxHealth();
        currentStamina = GetMaxStamina();
    }

    private void Start()
    {
        respawnPosition = transform.position;
    }

    private void Update()
    {
        HandleStaminaRegen();
    }

    // ฟังก์ชันแปลง Stat เป็นตัวเลขใช้งานจริง
    public float GetMaxHealth() => stats[StatType.VIT].GetValue() * 10f;
    public float GetMaxStamina() => stats[StatType.STA].GetValue();
    public float GetAttackDamage() => stats[StatType.STR].GetValue();
    public float GetDefense() => stats[StatType.DEF].GetValue();

    // --- ระบบสวมใส่อาวุธ (บวก/ลบ STR ผ่าน CharacterStat) ---
    public bool EquipWeapon(WeaponItem newWeapon)
    {
        if (newWeapon == null) return false;

        // เช็กเงื่อนไขเลเวลขั้นต่ำ
        if (currentLevel < newWeapon.RequiredLevel)
        {
            Debug.LogWarning($"เลเวลไม่ถึง! ต้องการ Lv.{newWeapon.RequiredLevel} เพื่อสวมใส่ {newWeapon.ItemName}");
            return false;
        }

        // ถอดโบนัสดาเมจของอาวุธเก่าออกก่อน (ถ้ามี)
        if (equippedWeapon != null)
        {
            stats[StatType.STR].RemoveModifier(currentWeaponModifier);
        }

        // สวมใส่อาวุธใหม่และบวกค่า STR ทันที
        equippedWeapon = newWeapon;
        currentWeaponModifier = newWeapon.AttackDamage;
        stats[StatType.STR].AddModifier(currentWeaponModifier);

        Debug.Log($"สวมใส่ [{newWeapon.ItemName}] สำเร็จ! STR รวมตอนนี้คือ: {GetAttackDamage()}");
        return true;
    }

    // เรียกใช้เมื่ออาวุธที่ใส่อยู่ถูกกด Upgrade()
    public void RefreshWeaponStats()
    {
        if (equippedWeapon == null) return;

        stats[StatType.STR].RemoveModifier(currentWeaponModifier);
        currentWeaponModifier = equippedWeapon.AttackDamage;
        stats[StatType.STR].AddModifier(currentWeaponModifier);

        Debug.Log($"อัปเดตพลังโจมตีใหม่! STR รวมตอนนี้คือ: {GetAttackDamage()}");
    }

    public void UnequipWeapon()
    {
        if (equippedWeapon == null) return;

        stats[StatType.STR].RemoveModifier(currentWeaponModifier);
        equippedWeapon = null;
        currentWeaponModifier = 0f;
    }

    // ระบบใช้ Stamina
    public bool TryUseStamina(float amount)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;
            lastStaminaUseTime = Time.time;
            return true;
        }
        return false;
    }

    private void HandleStaminaRegen()
    {
        if (currentStamina < GetMaxStamina() && Time.time >= lastStaminaUseTime + staminaRegenDelay)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            if (currentStamina > GetMaxStamina()) currentStamina = GetMaxStamina();
        }
    }

    // ระบบรับดาเมจ
    public void TakeDamage(float incomingDamage)
    {
        float actualDamage = Mathf.Max(incomingDamage - GetDefense(), 1f);
        currentHealth -= actualDamage;
        Debug.Log("Player โดนดาเมจไป: " + actualDamage + " | เลือดเหลือ: " + currentHealth);

        if (currentHealth <= 0)
        {
            Respawn();
        }
    }

    public void SetCheckpoint(Vector3 newPos)
    {
        respawnPosition = newPos;
    }

    public void Respawn()
    {
        currentHealth = GetMaxHealth();
        currentStamina = GetMaxStamina();
        transform.position = respawnPosition;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        Debug.Log("Player เกิดใหม่ที่จุด Checkpoint!");
    }
}