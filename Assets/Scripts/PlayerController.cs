using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashStaminaCost = 15f;

    [Header("Ground & Slope Check")]
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.8f, 0.25f); // กว้างครอบคลุมฐานเท้า แก้บั๊กทางเฉียง
    public LayerMask groundLayer;
    public float coyoteTime = 0.12f; // ช่วงผ่อนผันเวลาเดินลงเนิน
    private float coyoteTimer;

    [Header("Combat Settings")]
    public Transform attackPoint;
    public float attackRange = 0.8f;
    public LayerMask enemyLayer;
    public float attackCooldown = 0.5f;
    private float attackTimer = 0f;

    [Header("Input Actions")]
    public InputAction moveAction, jumpAction, dashAction, attackAction;

    private Rigidbody2D rb;
    private bool canDoubleJump, isDashing;
    private PlayerStats playerStats;

    // เปลี่ยนจาก OverlapCircle เป็น OverlapBox เพื่อให้ขอบซ้าย-ขวาของเท้าแตะทางเฉียงเจอเสมอ
    private bool IsGrounded => Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
    private Vector2 MoveInput => moveAction.ReadValue<Vector2>();

    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();
    }

    private void OnEnable() { moveAction.Enable(); jumpAction.Enable(); dashAction.Enable(); attackAction.Enable(); }
    private void OnDisable() { moveAction.Disable(); jumpAction.Disable(); dashAction.Disable(); attackAction.Disable(); }

    private void Update()
    {
        if (PauseMenu.GameIsPaused || isDashing) return;
        attackTimer -= Time.deltaTime;

        // อัปเดตสถานะการแตะพื้นและ Coyote Time
        if (IsGrounded)
        {
            coyoteTimer = coyoteTime;
            if (rb.linearVelocity.y <= 0.1f) canDoubleJump = true;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        // ระบบกระโดด + Double Jump (รองรับทางเฉียง)
        if (jumpAction.WasPressedThisFrame() && (coyoteTimer > 0f || canDoubleJump))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (coyoteTimer > 0f)
            {
                coyoteTimer = 0f; // ใช้สิทธิ์กระโดดจากพื้น (ยังไม่เสีย Double Jump)
            }
            else
            {
                canDoubleJump = false; // ใช้สิทธิ์กระโดดกลางอากาศ
            }
        }

        if (dashAction.WasPressedThisFrame() && playerStats.TryUseStamina(dashStaminaCost))
        {
            StartCoroutine(DashRoutine());
        }

        bool isClickingUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (attackAction.WasPressedThisFrame() && attackTimer <= 0f && !isClickingUI)
        {
            Attack();
        }

        if (MoveInput.x != 0) 
            transform.localScale = new Vector3(Mathf.Sign(MoveInput.x), 1f, 1f);
    }

    private void FixedUpdate()
    {
        if (!isDashing) rb.linearVelocity = new Vector2(MoveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    private void Attack()
    {
        attackTimer = attackCooldown;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            Enemy enemyScript = enemyCollider.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(playerStats.GetAttackDamage());
            }
        }
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        float ogGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(Mathf.Sign(transform.localScale.x) * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = ogGravity;
        isDashing = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }
    }
}