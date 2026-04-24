using UnityEngine;

public class NestHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 200;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Nest nest = GetComponent<Nest>();
        if (nest != null)
        {
            nest.NotifyDamageTaken();
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

        Debug.Log("Vida nido: " + currentHealth + "/" + maxHealth);
    }

    private void Die()
    {
        Debug.Log("El nido fue destruido");
        Destroy(gameObject);
    }
}