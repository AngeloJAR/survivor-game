using UnityEngine;

public class BurnEffect : MonoBehaviour
{
    private EnemyHealth enemyHealth;

    private float burnDuration;
    private float burnTickInterval;
    private int burnDamagePerTick;

    private float burnTimer;
    private float tickTimer;
    private bool isBurning;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    public void ApplyBurn(float duration, float tickInterval, int damagePerTick)
    {
        burnDuration = duration;
        burnTickInterval = tickInterval;
        burnDamagePerTick = damagePerTick;

        burnTimer = 0f;
        tickTimer = 0f;
        isBurning = true;
    }

    private void Update()
    {
        if (!isBurning || enemyHealth == null) return;

        burnTimer += Time.deltaTime;
        tickTimer += Time.deltaTime;

        if (tickTimer >= burnTickInterval)
        {
            enemyHealth.TakeDamage(burnDamagePerTick);
            tickTimer = 0f;
        }

        if (burnTimer >= burnDuration)
        {
            isBurning = false;
        }
    }
}