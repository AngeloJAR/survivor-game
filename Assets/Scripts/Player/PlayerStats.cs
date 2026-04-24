using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Combat")]
    public int projectileDamage = 10;
    public float attackCooldown = 1f;
    public float attackRange = 6f;

    [Header("Health")]
    public int maxHealth = 100;
}