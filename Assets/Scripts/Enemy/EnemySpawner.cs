using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnDistance = 12f;

    private float lastSpawnTime;

    private void Update()
    {
        if (enemyPrefab == null || player == null) return;

        if (Time.time < lastSpawnTime + spawnInterval) return;

        SpawnEnemy();
        lastSpawnTime = Time.time;
    }

    private void SpawnEnemy()
    {
        Vector2 randomDirection = Random.insideUnitCircle;

        if (randomDirection == Vector2.zero)
        {
            randomDirection = Vector2.right;
        }

        randomDirection.Normalize();

        Vector2 spawnPosition = (Vector2)player.position + randomDirection * spawnDistance;

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}