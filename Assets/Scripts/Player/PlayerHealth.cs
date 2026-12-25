using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnTime = 0.8f;
    [SerializeField] private float knockbackForce = 6f;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDamaged;
    public event Action OnDied;

    int currentHealth;
    bool isInvulnerable;
    bool isDead;

    Animator anim;
    Rigidbody2D rb;
    PlayerController controller;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public bool IsInvulnerable => isInvulnerable;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        ResetHealth();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        isInvulnerable = false;
        if (controller != null) controller.SetHurtState(false);
    }

    public void TakeDamage(int damage, Vector2 hitDirection)
    {
        if (damage <= 0 || isDead || isInvulnerable) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDamaged?.Invoke();

        if (currentHealth == 0)
        {
            Die();
            return;
        }

        if (controller != null) controller.SetHurtState(true);
        ApplyKnockback(hitDirection);
        if (anim != null) anim.SetTrigger("hit");
        StartCoroutine(Invulnerability());
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || isDead || currentHealth >= maxHealth) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        StopAllCoroutines();
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
        isInvulnerable = false;
        isDead = false;

        if (anim != null) anim.SetBool("isDead", false);
        if (controller != null) controller.ResetState();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void ApplyKnockback(Vector2 hitDirection)
    {
        if (rb == null) return;

        rb.linearVelocity = Vector2.zero;
        if (hitDirection.sqrMagnitude > 0f)
            rb.AddForce(hitDirection.normalized * knockbackForce, ForceMode2D.Impulse);
    }

    IEnumerator Invulnerability()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnTime);
        isInvulnerable = false;
        if (controller != null) controller.SetHurtState(false);
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        isInvulnerable = true;
        StopAllCoroutines();

        if (anim != null) anim.SetBool("isDead", true);
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (controller != null) controller.OnDeath();

        OnDied?.Invoke();
    }
}
