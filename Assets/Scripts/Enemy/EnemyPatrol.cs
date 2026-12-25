using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 1.5f;
    public float patrolTime = 2f;
    public float idlePauseTime = 0.6f;

    [Header("Combat")]
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private BoxCollider2D playerDetector;
    [SerializeField] private Collider2D attackHitbox;

    int groundMask;
    int wallMask;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Collider2D body;
    BoxCollider2D attackBox;

    float patrolTimer;
    float attackTimer;
    float hitTimer;

    int direction = -1; // sprite faces LEFT by default
    bool isPausing;
    bool playerDetected;
    bool isAttacking;

    float detectorOffsetX;
    float hitboxOffsetX;
    

    void Awake()
    {
        groundMask = LayerMask.GetMask("Ground");
        wallMask = LayerMask.GetMask("Ground", "Default");
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            if (!col.isTrigger)
            {
                body = col;
                break;
            }
        }
        attackBox = attackHitbox as BoxCollider2D;

        // store base detector offset (constant)
        detectorOffsetX = playerDetector != null ? Mathf.Abs(playerDetector.offset.x) : 0f;
        hitboxOffsetX = attackBox != null ? Mathf.Abs(attackBox.offset.x) : 0f;
    }

    void OnEnable()
    {
        CancelInvoke(nameof(EndIdlePause));
        DisableHitBox();
        patrolTimer = patrolTime;
        attackTimer = 0f;
        hitTimer = 0f;
        isPausing = false;
        isAttacking = false;
        playerDetected = false;

        SetDirection(direction);
        anim.SetBool("isMoving", true);
        anim.SetBool("isAttacking", false);
    }

    void OnDisable()
    {
        CancelInvoke(nameof(EndIdlePause));
        DisableHitBox();
    }

    void FixedUpdate()
    {
        if (hitTimer > 0f) hitTimer -= Time.fixedDeltaTime;

        // ---------- ATTACK LOOP ----------
        if (playerDetected && !isAttacking && hitTimer <= 0f)
        {
            attackTimer -= Time.fixedDeltaTime;

            if (attackTimer <= 0f)
            {
                StartAttack();
                attackTimer = attackCooldown;
            }
        }

        // ---------- HARD STOP STATES ----------
        if (isAttacking || playerDetected || isPausing || hitTimer > 0f)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (!isAttacking) anim.SetBool("isMoving", false);
            return;
        }

        // ---------- PATROL ----------
        if (ShouldTurnAround())
        {
            direction *= -1;
            SetDirection(direction);
        }

        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        anim.SetBool("isMoving", true);

        patrolTimer -= Time.fixedDeltaTime;
        if (patrolTimer <= 0f)
            StartIdlePause();
    }

    bool ShouldTurnAround()
    {
        if (body == null || Mathf.Abs(rb.linearVelocity.y) > 0.5f) return false;

        Bounds b = body.bounds;
        Vector2 ledgeCheck = new Vector2(b.center.x + direction * (b.extents.x + 0.08f), b.min.y + 0.1f);
        if (Physics2D.Raycast(ledgeCheck, Vector2.down, 0.25f, groundMask).collider == null)
            return true;

        Vector2 wallCheck = new Vector2(b.center.x + direction * (b.extents.x + 0.02f), b.center.y);
        RaycastHit2D wall = Physics2D.Raycast(wallCheck, Vector2.right * direction, 0.1f, wallMask);
        return wall.collider != null && !wall.collider.isTrigger;
    }
    
    // PATROL TURN
    
    void StartIdlePause()
    {
        isPausing = true;
        anim.SetBool("isMoving", false);
        rb.linearVelocity = Vector2.zero;

        Invoke(nameof(EndIdlePause), idlePauseTime);
    }

    void EndIdlePause()
    {
        direction *= -1;
        SetDirection(direction);

        patrolTimer = patrolTime;
        isPausing = false;
        anim.SetBool("isMoving", true);
    }
    
    // DIRECTION + DETECTOR

    void SetDirection(int dir)
    {
        // visual flip
        sr.flipX = dir > 0;

        // detector flip
        if (playerDetector != null)
        {
            Vector2 detectorOffset = playerDetector.offset;
            detectorOffset.x = detectorOffsetX * dir;
            playerDetector.offset = detectorOffset;
        }

        // attack hitbox flip
        if (attackBox != null)
        {
            Vector2 hitboxOffset = attackBox.offset;
            hitboxOffset.x = hitboxOffsetX * dir;
            attackBox.offset = hitboxOffset;
        }
    }

    
    // ATTACK
    void StartAttack()
    {
        isAttacking = true;
        anim.SetBool("isAttacking", true);
        anim.SetBool("isMoving", false);

        // hard restart attack animation (guarantees replay)
        anim.Play("pig_Attack", 0, 0f);
    }

    // Animation Event (LAST FRAME of pig_Attack)
    public void OnAttackEnd()
    {
        isAttacking = false;
        anim.SetBool("isAttacking", false);

        if (!playerDetected)
            anim.SetBool("isMoving", true);
    }

    // pig_Hit interrupts pig_Attack, so its end event never fires
    public void OnHit()
    {
        isAttacking = false;
        hitTimer = 0.15f; // roughly pig_Hit's 0.1s clip plus transition
        anim.SetBool("isAttacking", false);
        DisableHitBox();
        attackTimer = attackCooldown;
    }
    
    // DETECTOR CALLBACKS

    public void OnPlayerEnter()
    {
        if (isPausing)
        {
            CancelInvoke(nameof(EndIdlePause));
            isPausing = false;
        }
        playerDetected = true;
        attackTimer = 0f; // immediate attack
    }

    public void OnPlayerExit()
    {
        playerDetected = false;
    }
    
    public void EnableHitBox()
    {
        if (!enabled || !isAttacking || attackHitbox == null) return;
        attackHitbox.enabled = true;
    }

    public void DisableHitBox()
    {
        if (attackHitbox != null)
            attackHitbox.enabled = false;
    }
    
}
