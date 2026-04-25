using System.Linq;
using Game.World.Biomes;
using Game.World.Core;
using Game.World.Entities;
using UnityEngine;

namespace Game.World.Simulation
{
    public class WorldPlantSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WorldSimulationSystem simulationSystem;
        [SerializeField] private WorldManager worldManager;

        [Header("Config")]
        [SerializeField] private int plantsToSpawn = 200;
        [SerializeField] private int antsToSpawn = 10;

        private WorldAntColony colony;

        private void Start()
        {
            SpawnPlants();
            SpawnAntColony();
        }

        private void SpawnPlants()
        {
            int spawned = SpawnPlantsInternal(plantsToSpawn);
            Debug.Log($"Plantas generadas (random real): {spawned}");
        }

        private void SpawnAntColony()
        {
            if (simulationSystem == null || worldManager == null)
            {
                Debug.LogError("Faltan referencias en WorldPlantSpawner");
                return;
            }

            WorldTile nestTile = GetRandomValidTile();

            if (nestTile == null)
            {
                Debug.LogError("No se pudo crear colonia: no hay tile válido.");
                return;
            }

            Vector2Int nestPosition = new Vector2Int(nestTile.X, nestTile.Y);
            colony = new WorldAntColony(nestPosition);
            WorldAntNest nest = new WorldAntNest(nestPosition, colony);
            simulationSystem.AddEntity(nest);

            int spawned = 0;
            int attempts = 0;
            int maxAttempts = antsToSpawn * 20;

            while (spawned < antsToSpawn && attempts < maxAttempts)
            {
                attempts++;

                Vector2Int position = new Vector2Int(
                    nestPosition.x + Random.Range(-3, 4),
                    nestPosition.y + Random.Range(-3, 4)
                );

                if (!worldManager.IsValidPlantTile(position))
                    continue;

                WorldAnt ant = new WorldAnt(position);
                colony.AddAnt(ant);
                simulationSystem.AddEntity(ant);

                spawned++;
            }

            Debug.Log($"Colonia creada en: {nestPosition} | Hormigas: {spawned}");
        }

        private int SpawnPlantsInternal(int amount)
        {
            if (simulationSystem == null || worldManager == null)
                return 0;

            int spawned = 0;
            int attempts = 0;
            int maxAttempts = amount * 20;

            while (spawned < amount && attempts < maxAttempts)
            {
                attempts++;

                WorldTile tile = GetRandomValidTile();

                if (tile == null)
                    continue;

                Vector2Int position = new Vector2Int(tile.X, tile.Y);
                simulationSystem.AddEntity(new WorldPlant(position));

                spawned++;
            }

            return spawned;
        }

        private WorldTile GetRandomValidTile()
        {
            WorldData worldData = worldManager.WorldData;

            if (worldData == null)
                return null;

            int attempts = 0;
            int maxAttempts = 500;

            while (attempts < maxAttempts)
            {
                attempts++;

                WorldChunk chunk = worldData.Chunks.Values.ElementAt(
                    Random.Range(0, worldData.Chunks.Count)
                );

                WorldTile tile = chunk.Tiles[
                    Random.Range(0, chunk.Tiles.Count)
                ];

                if (IsValidTile(tile))
                    return tile;
            }

            return null;
        }

        private bool IsValidTile(WorldTile tile)
        {
            return tile.Biome == BiomeType.Plains
                || tile.Biome == BiomeType.Forest
                || tile.Biome == BiomeType.Jungle;
        }
    }
}