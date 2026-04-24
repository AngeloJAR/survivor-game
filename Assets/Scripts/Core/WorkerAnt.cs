using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WorkerAnt : MonoBehaviour
{
    [SerializeField] private float baseMoveSpeed = 2.5f;
    [SerializeField] private float searchRadius = 8f;
    [SerializeField] private int baseCarryAmount = 5;

    [Header("Soldier")]
    [SerializeField] private float soldierAttackRange = 0.8f;
    [SerializeField] private int soldierDamage = 10;
    [SerializeField] private float soldierAttackCooldown = 1f;
    [SerializeField] private float soldierDefenseRadius = 6f;

    [Header("Fire")]
    [SerializeField] private float fireBurnDuration = 3f;
    [SerializeField] private float fireBurnTickInterval = 1f;
    [SerializeField] private int fireBurnDamagePerTick = 2;

    [Header("Water")]
    [SerializeField] private float waterSlowDuration = 2f;
    [SerializeField] private float waterSlowMultiplier = 0.5f;

    [Header("Movement Separation")]
    [SerializeField] private float separationRadius = 0.7f;
    [SerializeField] private float separationStrength = 2f;

    [Header("Idle Around Nest")]
    [SerializeField] private float idleRadius = 2.2f;
    [SerializeField] private float idlePointReachDistance = 0.2f;
    [SerializeField] private float idlePointRefreshTime = 2f;

    private Rigidbody2D rb;
    private Nest homeNest;
    private FoodResource targetFood;
    private EnemyHealth targetEnemy;
    private bool carryingFood;

    private FoodType carriedFoodType = FoodType.Normal;
    private int carriedFoodAmount = 0;

    private float moveSpeed;
    private int carryAmount;
    private WorkerType workerType = WorkerType.Normal;
    private float lastAttackTime;

    private Vector2 idleTargetPoint;
    private float idleTimer;
    private bool hasIdleTarget;

    public void Initialize(Nest nest, WorkerType type = WorkerType.Normal)
    {
        homeNest = nest;
        workerType = type;
        ApplyTypeStats();
        ApplyVisual();
        PickNewIdlePoint();
    }

    public Nest GetHomeNest()
    {
        return homeNest;
    }

    public WorkerType GetWorkerType()
    {
        return workerType;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        moveSpeed = baseMoveSpeed;
        carryAmount = baseCarryAmount;
    }

    private void FixedUpdate()
    {
        if (homeNest == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (workerType == WorkerType.Soldier || workerType == WorkerType.Fire || workerType == WorkerType.Water)
        {
            HandleSoldierBehavior();
            return;
        }

        HandleWorkerBehavior();
    }

    private void HandleWorkerBehavior()
    {
        if (carryingFood)
        {
            MoveToPosition(homeNest.transform.position);
            return;
        }

        if (targetFood == null)
        {
            targetFood = FindClosestFood();
        }

        if (targetFood != null)
        {
            MoveToPosition(targetFood.transform.position);
        }
        else
        {
            HandleIdleAroundNest();
        }
    }

    private void HandleSoldierBehavior()
    {
        if (targetEnemy == null)
        {
            targetEnemy = FindClosestEnemy();
        }

        if (targetEnemy != null)
        {
            float distance = Vector2.Distance(transform.position, targetEnemy.transform.position);

            if (distance > soldierAttackRange)
            {
                MoveToPosition(targetEnemy.transform.position);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                TryAttackEnemy();
            }

            return;
        }

        HandleIdleAroundNest();
    }

    private void HandleIdleAroundNest()
    {
        if (homeNest == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        idleTimer += Time.fixedDeltaTime;

        if (!hasIdleTarget || idleTimer >= idlePointRefreshTime)
        {
            PickNewIdlePoint();
        }

        float distanceToIdlePoint = Vector2.Distance(rb.position, idleTargetPoint);

        if (distanceToIdlePoint <= idlePointReachDistance)
        {
            PickNewIdlePoint();
        }

        MoveToPosition(idleTargetPoint);
    }

    private void PickNewIdlePoint()
    {
        if (homeNest == null) return;

        Vector2 offset = Random.insideUnitCircle * idleRadius;
        idleTargetPoint = (Vector2)homeNest.transform.position + offset;
        idleTimer = 0f;
        hasIdleTarget = true;
    }

    private void ApplyTypeStats()
    {
        moveSpeed = baseMoveSpeed;
        carryAmount = baseCarryAmount;

        switch (workerType)
        {
            case WorkerType.Fast:
                moveSpeed += 1.5f;
                break;

            case WorkerType.Strong:
                moveSpeed -= 0.5f;
                carryAmount = baseCarryAmount + 5;
                break;

            case WorkerType.Soldier:
                moveSpeed += 0.5f;
                carryAmount = 0;
                soldierDamage = 10;
                soldierDefenseRadius = 6f;
                break;

            case WorkerType.Fire:
                moveSpeed += 0.3f;
                carryAmount = 0;
                soldierDamage = 18;
                soldierDefenseRadius = 7f;
                break;

            case WorkerType.Water:
                moveSpeed += 0.4f;
                carryAmount = 0;
                soldierDamage = 8;
                soldierDefenseRadius = 7f;
                break;

            case WorkerType.Normal:
            default:
                break;
        }
    }

    private void ApplyVisual()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) return;

        switch (workerType)
        {
            case WorkerType.Fast:
                spriteRenderer.color = Color.yellow;
                break;

            case WorkerType.Strong:
                spriteRenderer.color = Color.red;
                break;

            case WorkerType.Soldier:
                spriteRenderer.color = Color.cyan;
                break;

            case WorkerType.Fire:
                spriteRenderer.color = new Color(1f, 0.5f, 0f);
                break;

            case WorkerType.Water:
                spriteRenderer.color = Color.blue;
                break;

            case WorkerType.Normal:
            default:
                spriteRenderer.color = Color.white;
                break;
        }
    }

    private FoodResource FindClosestFood()
    {
        FoodResource[] allFood = FindObjectsByType<FoodResource>(FindObjectsSortMode.None);

        FoodResource closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (FoodResource food in allFood)
        {
            if (food == null) continue;

            float distance = Vector2.Distance(transform.position, food.transform.position);

            if (distance <= searchRadius && distance < closestDistance)
            {
                closestDistance = distance;
                closest = food;
            }
        }

        return closest;
    }

    private EnemyHealth FindClosestEnemy()
    {
        EnemyHealth[] allEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        EnemyHealth closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (EnemyHealth enemy in allEnemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= soldierDefenseRadius && distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy;
            }
        }

        return closest;
    }

    private void MoveToPosition(Vector2 targetPosition)
    {
        Vector2 desiredDirection = (targetPosition - rb.position).normalized;
        Vector2 separation = CalculateSeparationForce();
        Vector2 finalDirection = (desiredDirection + separation).normalized;

        if (finalDirection == Vector2.zero)
        {
            finalDirection = desiredDirection;
        }

        rb.linearVelocity = finalDirection * moveSpeed;
    }

    private Vector2 CalculateSeparationForce()
    {
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector2 separationForce = Vector2.zero;

        foreach (Collider2D hit in nearby)
        {
            if (hit.attachedRigidbody == rb) continue;

            WorkerAnt otherWorker = hit.GetComponent<WorkerAnt>();
            if (otherWorker == null) continue;

            Vector2 diff = (Vector2)transform.position - (Vector2)hit.transform.position;
            float distance = diff.magnitude;

            if (distance <= 0.001f) continue;

            separationForce += diff.normalized / distance;
        }

        return separationForce * separationStrength;
    }

    private void TryAttackEnemy()
    {
        if (targetEnemy == null) return;

        if (Time.time < lastAttackTime + soldierAttackCooldown) return;

        targetEnemy.TakeDamage(soldierDamage);

        if (workerType == WorkerType.Fire)
        {
            BurnEffect burnEffect = targetEnemy.GetComponent<BurnEffect>();
            if (burnEffect != null)
            {
                burnEffect.ApplyBurn(fireBurnDuration, fireBurnTickInterval, fireBurnDamagePerTick);
            }
        }

        if (workerType == WorkerType.Water)
        {
            SlowEffect slowEffect = targetEnemy.GetComponent<SlowEffect>();
            if (slowEffect != null)
            {
                slowEffect.ApplySlow(waterSlowDuration, waterSlowMultiplier);
            }
        }

        lastAttackTime = Time.time;

        if (targetEnemy == null || targetEnemy.gameObject == null)
        {
            targetEnemy = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (workerType == WorkerType.Soldier) return;

        if (!carryingFood)
        {
            FoodResource food = collision.GetComponent<FoodResource>();

            if (food != null && food == targetFood)
            {
                carryingFood = true;
                carriedFoodType = food.GetFoodType();
                carriedFoodAmount = food.GetFood();

                targetFood = null;
                Destroy(food.gameObject);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (workerType == WorkerType.Soldier) return;
        if (!carryingFood) return;

        Nest nest = collision.gameObject.GetComponent<Nest>();

        if (nest != null && nest == homeNest)
        {
            ColonyInventory inventory = homeNest.GetInventory();

            if (inventory != null)
            {
                inventory.AddFood(carriedFoodType, carriedFoodAmount);
            }

            carryingFood = false;
            carriedFoodType = FoodType.Normal;
            carriedFoodAmount = 0;
            PickNewIdlePoint();
        }
    }
}