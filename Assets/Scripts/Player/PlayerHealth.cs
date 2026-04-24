using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private int currentHealth;
    private PlayerStats stats;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => stats != null ? stats.maxHealth : 100;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        currentHealth = stats != null ? stats.maxHealth : 100;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

        Debug.Log("Vida jugador: " + currentHealth);
    }

    public void HealToFull()
    {
        currentHealth = MaxHealth;
    }

    private void Die()
    {
        Debug.Log("El jugador ha muerto");
        gameObject.SetActive(false);
    }
}