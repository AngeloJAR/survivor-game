using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [SerializeField] private GameObject foodPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxFoodInWorld = 30;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-12f, -12f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(12f, 12f);

    private float lastSpawnTime;

    private void Start()
    {
        SpawnInitialFood();
    }

    private void Update()
    {
        if (foodPrefab == null) return;

        if (Time.time < lastSpawnTime + spawnInterval) return;

        int currentFoodCount = CountCurrentFood();
        if (currentFoodCount >= maxFoodInWorld) return;

        SpawnFood();
        lastSpawnTime = Time.time;
    }

    private void SpawnInitialFood()
    {
        int currentFoodCount = CountCurrentFood();

        while (currentFoodCount < maxFoodInWorld)
        {
            SpawnFood();
            currentFoodCount++;
        }
    }

    private void SpawnFood()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y),
            0f
        );

        GameObject foodObject = Instantiate(foodPrefab, spawnPosition, Quaternion.identity);

        FoodResource foodResource = foodObject.GetComponent<FoodResource>();
        if (foodResource != null)
        {
            foodResource.SetFoodType(GetRandomFoodType());
        }
    }

    private FoodType GetRandomFoodType()
    {
        int randomValue = Random.Range(0, 7);

        switch (randomValue)
        {
            case 1: return FoodType.Fire;
            case 2: return FoodType.Water;
            case 3: return FoodType.Earth;
            case 4: return FoodType.Wind;
            case 5: return FoodType.Poison;
            case 6: return FoodType.Mental;
            default: return FoodType.Normal;
        }
    }

    private int CountCurrentFood()
    {
        FoodResource[] foodObjects = FindObjectsByType<FoodResource>(FindObjectsSortMode.None);
        return foodObjects.Length;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 center = new Vector3(
            (spawnAreaMin.x + spawnAreaMax.x) * 0.5f,
            (spawnAreaMin.y + spawnAreaMax.y) * 0.5f,
            0f
        );

        Vector3 size = new Vector3(
            spawnAreaMax.x - spawnAreaMin.x,
            spawnAreaMax.y - spawnAreaMin.y,
            0f
        );

        Gizmos.DrawWireCube(center, size);
    }
}