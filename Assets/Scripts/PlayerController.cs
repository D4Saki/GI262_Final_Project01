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
    public Vector2 groundCheckSize = new Vector2(0.8f, 0.25f);
    public LayerMask groundLayer;
    public float coyoteTime = 0.12f;
    private float coyoteTimer;

    [Header("Combat Settings")]
    public Transform attackPoint;
    public float attackRange = 0.8f;
    public LayerMask enemyLayer;
    public float attackCooldown = 0.5f;
    private float attackTimer = 0f;

    [Header("Interaction Settings")]
    public float interactRange = 1.5f;
    public LayerMask interactLayer = -1; // ค่าเริ่มต้นค้นหาทุก Layer (สามารถปรับเจาะจงทีหลังได้)
    private IInteractable currentInteractable;

    // เปิดให้ระบบ UI ในระยะที่ 6 ดึงข้อความแจ้งเตือนไปแสดงบนหน้าจอได้
    public IInteractable CurrentInteractable => currentInteractable;

    [Header("Input Actions")]
    public InputAction moveAction, jumpAction, dashAction, attackAction, interactAction;

    private Rigidbody2D rb;
    private bool canDoubleJump, isDashing;
    private PlayerStats playerStats;

    private bool IsGrounded => Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
    private Vector2 MoveInput => moveAction.ReadValue<Vector2>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        dashAction.Enable();
        attackAction.Enable();
        interactAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        dashAction.Disable();
        attackAction.Disable();
        interactAction.Disable();
    }

    private void Update()
    {
        if (PauseMenu.GameIsPaused || isDashing) return;
        attackTimer -= Time.deltaTime;

        // 1. ระบบตรวจจับพื้นและ Coyote Time
        if (IsGrounded)
        {
            coyoteTimer = coyoteTime;
            if (rb.linearVelocity.y <= 0.1f) canDoubleJump = true;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        // 2. ระบบกระโดด + Double Jump
        if (jumpAction.WasPressedThisFrame() && (coyoteTimer > 0f || canDoubleJump))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (coyoteTimer > 0f)
            {
                coyoteTimer = 0f;
            }
            else
            {
                canDoubleJump = false;
            }
        }

        // 3. ระบบ Dash
        if (dashAction.WasPressedThisFrame() && playerStats.TryUseStamina(dashStaminaCost))
        {
            StartCoroutine(DashRoutine());
        }

        // 4. ระบบโจมตี
        bool isClickingUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (attackAction.WasPressedThisFrame() && attackTimer <= 0f && !isClickingUI)
        {
            Attack();
        }

        // 5. ระบบตรวจจับและกดโต้ตอบวัตถุรอบตัว (ปุ่ม E)
        DetectInteractable();
        if (interactAction.WasPressedThisFrame() && currentInteractable != null)
        {
            currentInteractable.Interact(gameObject);
        }

        if (MoveInput.x != 0)
            transform.localScale = new Vector3(Mathf.Sign(MoveInput.x), 1f, 1f);
    }

    private void FixedUpdate()
    {
        if (!isDashing) rb.linearVelocity = new Vector2(MoveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    private void DetectInteractable()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, interactLayer);
        IInteractable closest = null;
        float minDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            IInteractable interactable = hit.GetComponentInParent<IInteractable>();
            if (interactable != null && interactable.CanInteract())
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = interactable;
                }
            }
        }

        currentInteractable = closest;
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

        // วาดวงกลมสีเหลืองแสดงระยะกดปุ่มโต้ตอบ
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}