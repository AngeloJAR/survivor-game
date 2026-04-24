using UnityEngine;

public class SlowEffect : MonoBehaviour
{
    private EnemyChase enemyChase;

    private float slowDuration;
    private float slowMultiplier = 1f;
    private float slowTimer;
    private bool isSlowed;

    private void Awake()
    {
        enemyChase = GetComponent<EnemyChase>();
    }

    public void ApplySlow(float duration, float multiplier)
    {
        slowDuration = duration;
        slowMultiplier = multiplier;
        slowTimer = 0f;
        isSlowed = true;

        if (enemyChase != null)
        {
            enemyChase.SetSpeedMultiplier(slowMultiplier);
        }
    }

    private void Update()
    {
        if (!isSlowed) return;

        slowTimer += Time.deltaTime;

        if (slowTimer >= slowDuration)
        {
            isSlowed = false;

            if (enemyChase != null)
            {
                enemyChase.SetSpeedMultiplier(1f);
            }
        }
    }
}