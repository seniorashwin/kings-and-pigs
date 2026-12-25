using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    public int damage = 1;
    PlayerController player;

    void Awake()
    {
        player = GetComponentInParent<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (player != null && player.IsDead) return;
        if (!other.CompareTag("PigEnemy")) return;

        other.GetComponent<EnemyHealth>()?.TakeHit(damage);
    }
}
