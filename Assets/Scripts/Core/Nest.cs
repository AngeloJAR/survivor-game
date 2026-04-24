using UnityEngine;

public class Nest : MonoBehaviour
{
    [SerializeField] private GameObject workerPrefab;
    [SerializeField] private GameObject eggPrefab;
    [SerializeField] private int initialWorkerCount = 3;
    [SerializeField] private float spawnRadius = 1.5f;

    [Header("Danger")]
    [SerializeField] private float dangerDuration = 5f;

    [Header("Costs")]
    [SerializeField] private int normalWorkerFoodCost = 10;
    [SerializeField] private int fastWorkerFoodCost = 15;
    [SerializeField] private int strongWorkerFoodCost = 20;
    [SerializeField] private int soldierWorkerFoodCost = 25;

    [Header("Elemental Costs")]
    [SerializeField] private int fireWorkerNormalFoodCost = 10;
    [SerializeField] private int fireWorkerFireFoodCost = 5;
    [SerializeField] private int waterWorkerNormalFoodCost = 10;
    [SerializeField] private int waterWorkerWaterFoodCost = 5;

    private ColonyInventory colonyInventory;
    private float lastDamageTime = -999f;

    public void Initialize(ColonyInventory inventory)
    {
        colonyInventory = inventory;
        SpawnInitialWorkers();
    }

    public ColonyInventory GetInventory()
    {
        return colonyInventory;
    }

    public void NotifyDamageTaken()
    {
        lastDamageTime = Time.time;
    }

    public bool IsInDanger()
    {
        return Time.time < lastDamageTime + dangerDuration;
    }

    public bool TryCreateEgg(WorkerType type)
    {
        if (colonyInventory == null) return false;
        if (eggPrefab == null) return false;
        if (workerPrefab == null) return false;

        bool spent = SpendCostForType(type);
        if (!spent)
        {
            Debug.Log("No hay suficiente comida para crear " + type);
            return false;
        }

        SpawnEgg(type);
        Debug.Log("Huevo creado: " + type);
        return true;
    }

    private bool SpendCostForType(WorkerType type)
    {
        switch (type)
        {
            case WorkerType.Fast:
                return colonyInventory.SpendFood(fastWorkerFoodCost);

            case WorkerType.Strong:
                return colonyInventory.SpendFood(strongWorkerFoodCost);

            case WorkerType.Soldier:
                return colonyInventory.SpendFood(soldierWorkerFoodCost);

            case WorkerType.Fire:
                return colonyInventory.SpendCombinedFood(
                    fireWorkerNormalFoodCost,
                    FoodType.Fire,
                    fireWorkerFireFoodCost
                );

            case WorkerType.Water:
                return colonyInventory.SpendCombinedFood(
                    waterWorkerNormalFoodCost,
                    FoodType.Water,
                    waterWorkerWaterFoodCost
                );

            case WorkerType.Normal:
            default:
                return colonyInventory.SpendFood(normalWorkerFoodCost);
        }
    }

    private void SpawnInitialWorkers()
    {
        for (int i = 0; i < initialWorkerCount; i++)
        {
            SpawnWorker(WorkerType.Normal);
        }

        Debug.Log("Obreras iniciales creadas: " + initialWorkerCount);
    }

    private void SpawnWorker(WorkerType type)
    {
        Vector2 offset = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPosition = transform.position + new Vector3(offset.x, offset.y, 0f);

        GameObject workerObj = Instantiate(workerPrefab, spawnPosition, Quaternion.identity);

        WorkerAnt worker = workerObj.GetComponent<WorkerAnt>();
        if (worker != null)
        {
            worker.Initialize(this, type);
        }
    }

    private void SpawnEgg(WorkerType type)
    {
        Vector2 offset = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPosition = transform.position + new Vector3(offset.x, offset.y, 0f);

        GameObject eggObj = Instantiate(eggPrefab, spawnPosition, Quaternion.identity);

        AntEgg egg = eggObj.GetComponent<AntEgg>();
        if (egg != null)
        {
            egg.Initialize(this, workerPrefab, type);
        }
    }
}