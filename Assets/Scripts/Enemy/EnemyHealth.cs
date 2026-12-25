using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 2;
    Animator anim;
    Rigidbody2D rb;
    EnemyPatrol patrol;
    bool isDead;
    public bool IsDead => isDead;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        patrol = GetComponent<EnemyPatrol>();
    }

    public void TakeHit(int damage)
    {
        if (isDead) return;

        hp -= damage;

        if (hp <= 0)
        {
            Die();
            return;
        }

        if (patrol != null) patrol.OnHit();
        anim.SetTrigger("hit");
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (patrol != null) patrol.enabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        anim.SetBool("isDead", true);
        Destroy(gameObject, 0.4f);
    }
}
