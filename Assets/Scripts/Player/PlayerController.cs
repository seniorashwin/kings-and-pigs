using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 4f;
    public float jumpForce = 5f;

    [Header("Combat")]
    [SerializeField] Collider2D attackHitbox;

    int groundLayer;

    Rigidbody2D rb;
    Animator anim;
    PlayerInputActions inputActions;
    readonly HashSet<Collider2D> groundContacts = new HashSet<Collider2D>();

    Vector2 moveInput;
    bool grounded;
    bool isAttacking;
    bool isHurt;
    bool isLocked;
    bool isDead;
    public bool IsDead => isDead;
    public bool IsLocked => isLocked;

    void Awake()
    {
        groundLayer = LayerMask.NameToLayer("Ground");
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Player.Jump.performed += OnJump;
        inputActions.Player.Attack.performed += OnAttack;
        if (!isDead) inputActions.Player.Enable();
    }

    void OnDisable()
    {
        inputActions.Player.Jump.performed -= OnJump;
        inputActions.Player.Attack.performed -= OnAttack;
        inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        inputActions.Dispose();
    }

    void Update()
    {
        if (isDead || isLocked) return;

        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        anim.SetBool("isMoving", !isAttacking && !isHurt && Mathf.Abs(moveInput.x) > 0.1f);
        anim.SetBool("isGrounded", grounded);
        anim.SetFloat("verticalVelocity", rb.linearVelocity.y);

        if (!isAttacking && !isHurt && Mathf.Abs(moveInput.x) > 0.01f)
            transform.localScale = new Vector3(Mathf.Sign(moveInput.x), 1f, 1f);
    }

    void FixedUpdate()
    {
        if (isDead || isLocked) return;
        if (isHurt) return; // keep knockback velocity
        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }
        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
    }

    void OnJump(InputAction.CallbackContext _)
    {
        if (isDead || isLocked || isAttacking || isHurt || !grounded) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        grounded = false;
        anim.SetTrigger("jump");
    }

    void OnAttack(InputAction.CallbackContext _)
    {
        if (isDead || isLocked || isAttacking || isHurt) return;

        isAttacking = true;
        anim.SetTrigger("attack");
    }

    public void SetHurtState(bool hurt)
    {
        isHurt = hurt;
        if (!hurt) return;

        isAttacking = false;
        DisableHitbox();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (IsGround(col.collider)) UpdateGroundContact(col);
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (IsGround(col.collider)) UpdateGroundContact(col);
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (!IsGround(col.collider)) return;

        groundContacts.Remove(col.collider);
        if (groundContacts.Count == 0) grounded = false;
    }

    void UpdateGroundContact(Collision2D col)
    {
        bool onTop = false;
        for (int i = 0; i < col.contactCount; i++)
        {
            if (col.GetContact(i).normal.y > 0.5f)
            {
                onTop = true;
                break;
            }
        }

        // rising off the ground keeps us airborne even while still touching a wall on the same collider
        if (onTop && rb.linearVelocity.y <= 0.1f)
        {
            groundContacts.Add(col.collider);
            grounded = true;
            return;
        }

        groundContacts.Remove(col.collider);
        if (groundContacts.Count == 0) grounded = false;
    }

    bool IsGround(Collider2D col) => col.gameObject.layer == groundLayer;

    void PlayLocomotion()
    {
        if (!grounded)
        {
            anim.Play(rb.linearVelocity.y > 0f ? PlayerAnim.Jump : PlayerAnim.Fall);
            return;
        }
        bool moving = !isHurt && Mathf.Abs(moveInput.x) > 0.1f;
        anim.Play(moving ? PlayerAnim.Run : PlayerAnim.Idle);
    }

    // ===== Animation Events =====

    public void EnableHitbox()
    {
        if (attackHitbox != null && isAttacking && !isDead && !isHurt)
            attackHitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        if (attackHitbox != null)
            attackHitbox.enabled = false;
    }

    public void OnAttackEnd()
    {
        if (isDead || isHurt) return;

        isAttacking = false;
        PlayLocomotion();
    }

    public void OnLandEnd()
    {
        if (isDead) return;

        PlayLocomotion();
    }

    public void LockForDoor(bool doorIn)
    {
        if (isDead || isLocked) return;

        isLocked = true;
        isAttacking = false;
        isHurt = false;
        moveInput = Vector2.zero;
        DisableHitbox();
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("isMoving", false);
        anim.SetTrigger(doorIn ? "doorIn" : "doorOut");
    }

    public void UnlockFromDoor()
    {
        if (isDead) return;
        isLocked = false;
    }

    public void OnDeath()
    {
        if (isDead) return;

        isDead = true;
        isLocked = false;
        isAttacking = false;
        isHurt = false;
        moveInput = Vector2.zero;
        DisableHitbox();
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("isMoving", false);
        inputActions.Player.Disable();
    }

    public void ResetState()
    {
        isDead = false;
        isLocked = false;
        isAttacking = false;
        isHurt = false;
        grounded = false;
        moveInput = Vector2.zero;
        groundContacts.Clear();

        if (inputActions != null) inputActions.Player.Enable();
        if (anim != null)
        {
            anim.SetBool("isMoving", false);
            anim.SetBool("isGrounded", false);
            anim.SetBool("isDead", false);
            anim.SetFloat("verticalVelocity", 0f);
            anim.Play(PlayerAnim.Idle);
        }
    }
}
