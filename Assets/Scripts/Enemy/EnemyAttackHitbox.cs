using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    EnemyHealth owner;

    void Awake()
    {
        owner = GetComponentInParent<EnemyHealth>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (owner != null && owner.IsDead) return;
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null) return;

        Vector2 hitDir = (other.transform.position - transform.position).normalized;
        health.TakeDamage(damage, hitDir);
    }
}
