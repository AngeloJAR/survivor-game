using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageCooldown = 1f;

    private float lastDamageTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < lastDamageTime + damageCooldown) return;

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            lastDamageTime = Time.time;
            return;
        }

        NestHealth nestHealth = collision.gameObject.GetComponent<NestHealth>();
        if (nestHealth != null)
        {
            nestHealth.TakeDamage(damage);
            lastDamageTime = Time.time;
        }
    }
}