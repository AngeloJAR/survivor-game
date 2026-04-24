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
    [SerializeField] private float soldierDefenseRadius = 12f;

    [Header("Fire")]
    [SerializeField] private float fireBurnDuration = 3f;
    [SerializeField] private float fireBurnTickInterval = 1f;
    [SerializeField] private int fireBurnDamagePerTick = 2;

    [Header("Water")]
    [SerializeField] private float waterSlowDuration = 2f;
    [SerializeField] private float waterSlowMultiplier = 0.5f;

    [Header("Movement Separation")]
    [SerializeField] private float separationRadius = 0.8f;
    [SerializeField] private float separationStrength = 2f;

    [Header("Idle Around Nest")]
    [SerializeField] private float idleRadius = 2.2f;
    [SerializeField] private float idlePointReachDistance = 0.25f;
    [SerializeField] private float idlePointRefreshTime = 2f;

    [Header("Anti Stuck")]
    [SerializeField] private float stuckCheckTime = 1f;
    [SerializeField] private float stuckMinDistance = 0.05f;

    private Rigidbody2D rb;
    private Nest homeNest;
    private FoodResource targetFood;
    private EnemyHealth targetEnemy;
    private bool carryingFood;

    private FoodType carriedFoodType = FoodType.Normal;
    private int carriedFoodAmount;

    private float moveSpeed;
    private int carryAmount;
    private WorkerType workerType = WorkerType.Normal;
    private float lastAttackTime;

    private Vector2 idleTargetPoint;
    private float idleTimer;
    private bool hasIdleTarget;

    private Vector2 lastPosition;
    private float stuckTimer;

    public void Initialize(Nest nest, WorkerType type = WorkerType.Normal)
    {
        homeNest = nest;
        workerType = type;

        ApplyTypeStats();
        ApplyVisual();
        PickNewIdlePoint();

        lastPosition = transform.position;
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
        lastPosition = transform.position;
    }

    private void FixedUpdate()
    {
        if (homeNest == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        CheckIfStuck();

        if (IsCombatWorker())
        {
            HandleCombatBehavior();
            return;
        }

        HandleWorkerBehavior();
    }

    private bool IsCombatWorker()
    {
        return workerType == WorkerType.Soldier ||
               workerType == WorkerType.Fire ||
               workerType == WorkerType.Water;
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

    private void HandleCombatBehavior()
    {
        if (homeNest != null && homeNest.IsInDanger())
        {
            targetEnemy = FindClosestEnemyNearNest();

            if (targetEnemy != null)
            {
                float distanceToEnemy = Vector2.Distance(transform.position, targetEnemy.transform.position);

                if (distanceToEnemy > soldierAttackRange)
                {
                    MoveToPosition(targetEnemy.transform.position);
                }
                else
                {
                    rb.linearVelocity = CalculateSeparationForce() * moveSpeed;
                    TryAttackEnemy();
                }

                return;
            }

            MoveToPosition(homeNest.transform.position);
            return;
        }

        if (targetEnemy == null)
        {
            targetEnemy = FindClosestEnemy();
        }

        if (targetEnemy != null)
        {
            float enemyDistanceToNest = Vector2.Distance(
                targetEnemy.transform.position,
                homeNest.transform.position
            );

            if (enemyDistanceToNest > soldierDefenseRadius)
            {
                targetEnemy = null;
                HandleIdleAroundNest();
                return;
            }

            float distanceToEnemy = Vector2.Distance(transform.position, targetEnemy.transform.position);

            if (distanceToEnemy > soldierAttackRange)
            {
                MoveToPosition(targetEnemy.transform.position);
            }
            else
            {
                rb.linearVelocity = CalculateSeparationForce() * moveSpeed;
                TryAttackEnemy();
            }

            return;
        }

        HandleIdleAroundNest();
    }

    private void HandleIdleAroundNest()
    {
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

    private void CheckIfStuck()
    {
        stuckTimer += Time.fixedDeltaTime;

        if (stuckTimer < stuckCheckTime) return;

        float movedDistance = Vector2.Distance(rb.position, lastPosition);

        if (movedDistance < stuckMinDistance)
        {
            targetFood = null;
            targetEnemy = null;
            PickNewIdlePoint();
        }

        lastPosition = rb.position;
        stuckTimer = 0f;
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
                soldierDefenseRadius = 12f;
                break;

            case WorkerType.Fire:
                moveSpeed += 0.3f;
                carryAmount = 0;
                soldierDamage = 18;
                soldierDefenseRadius = 12f;
                break;

            case WorkerType.Water:
                moveSpeed += 0.4f;
                carryAmount = 0;
                soldierDamage = 8;
                soldierDefenseRadius = 12f;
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
        float closestDistanceToWorker = Mathf.Infinity;

        foreach (FoodResource food in allFood)
        {
            if (food == null) continue;

            float distanceToWorker = Vector2.Distance(transform.position, food.transform.position);
            float distanceToNest = Vector2.Distance(food.transform.position, homeNest.transform.position);

            if (distanceToWorker > searchRadius) continue;
            if (distanceToNest > searchRadius * 1.5f) continue;

            if (distanceToWorker < closestDistanceToWorker)
            {
                closestDistanceToWorker = distanceToWorker;
                closest = food;
            }
        }

        return closest;
    }

    private EnemyHealth FindClosestEnemy()
    {
        EnemyHealth[] allEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        EnemyHealth closest = null;
        float closestDistanceToNest = Mathf.Infinity;

        foreach (EnemyHealth enemy in allEnemies)
        {
            if (enemy == null) continue;

            float distanceToNest = Vector2.Distance(
                enemy.transform.position,
                homeNest.transform.position
            );

            if (distanceToNest > soldierDefenseRadius) continue;

            if (distanceToNest < closestDistanceToNest)
            {
                closestDistanceToNest = distanceToNest;
                closest = enemy;
            }
        }

        return closest;
    }

    private EnemyHealth FindClosestEnemyNearNest()
    {
        EnemyHealth[] allEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        EnemyHealth closest = null;
        float closestDistanceToNest = Mathf.Infinity;

        foreach (EnemyHealth enemy in allEnemies)
        {
            if (enemy == null) continue;

            float distanceToNest = Vector2.Distance(
                enemy.transform.position,
                homeNest.transform.position
            );

            if (distanceToNest < closestDistanceToNest)
            {
                closestDistanceToNest = distanceToNest;
                closest = enemy;
            }
        }

        return closest;
    }

    private void MoveToPosition(Vector2 targetPosition)
    {
        Vector2 desiredDirection = targetPosition - rb.position;

        if (desiredDirection.magnitude <= 0.05f)
        {
            rb.linearVelocity = CalculateSeparationForce() * moveSpeed;
            return;
        }

        desiredDirection.Normalize();

        Vector2 separation = CalculateSeparationForce();
        Vector2 finalDirection = desiredDirection + separation;

        if (finalDirection.sqrMagnitude <= 0.001f)
        {
            finalDirection = desiredDirection;
        }
        else
        {
            finalDirection.Normalize();
        }

        rb.linearVelocity = finalDirection * moveSpeed;
    }

    private Vector2 CalculateSeparationForce()
    {
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector2 separationForce = Vector2.zero;

        foreach (Collider2D hit in nearby)
        {
            if (hit == null) continue;
            if (hit.attachedRigidbody == rb) continue;

            WorkerAnt otherWorker = hit.GetComponent<WorkerAnt>();
            if (otherWorker == null) continue;

            Vector2 diff = rb.position - (Vector2)hit.transform.position;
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
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsCombatWorker()) return;
        if (carryingFood) return;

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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsCombatWorker()) return;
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