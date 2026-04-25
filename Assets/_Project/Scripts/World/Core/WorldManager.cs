using Game.World.Biomes;
using Game.World.Generation;
using UnityEngine;

namespace Game.World.Core
{
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private WorldGenerator worldGenerator;

        public WorldData WorldData { get; private set; }

        private void Awake()
        {
            Instance = this;
            GenerateWorld();
        }

        private void GenerateWorld()
        {
            if (worldGenerator == null)
            {
                Debug.LogError("WorldManager: falta WorldGenerator");
                return;
            }

            WorldData = worldGenerator.GenerateWorld();

            Debug.Log("World generado correctamente");
        }

        public bool IsValidPlantTile(Vector2Int position)
        {
            if (WorldData == null)
                return false;

            if (position.x < 0 || position.y < 0)
                return false;

            if (position.x >= WorldData.Width || position.y >= WorldData.Height)
                return false;

            WorldTile tile = WorldData.Tiles[position.x, position.y];

            return tile.Biome == BiomeType.Plains
                || tile.Biome == BiomeType.Forest
                || tile.Biome == BiomeType.Jungle;
        }

        public WorldTile GetTile(Vector2Int position)
        {
            if (WorldData == null)
                return null;

            if (position.x < 0 || position.y < 0)
                return null;

            if (position.x >= WorldData.Width || position.y >= WorldData.Height)
                return null;

            return WorldData.Tiles[position.x, position.y];
        }

        public void AddFoodPheromone(Vector2Int position, float amount)
        {
            WorldTile tile = GetTile(position);

            if (tile == null)
                return;

            tile.FoodPheromone += amount;

            if (tile.FoodPheromone > 100f)
                tile.FoodPheromone = 100f;
        }

        public void AddHomePheromone(Vector2Int position, float amount)
        {
            WorldTile tile = GetTile(position);

            if (tile == null)
                return;

            tile.HomePheromone += amount;

            if (tile.HomePheromone > 100f)
                tile.HomePheromone = 100f;
        }

        
        public void EvaporatePheromones(float deltaTime)
        {
            if (WorldData == null)
                return;

            float evaporationRate = 0.98f;

            for (int x = 0; x < WorldData.Width; x++)
            {
                for (int y = 0; y < WorldData.Height; y++)
                {
                    WorldTile tile = WorldData.Tiles[x, y];

                    tile.FoodPheromone *= Mathf.Pow(evaporationRate, deltaTime * 10f);
                    tile.HomePheromone *= Mathf.Pow(evaporationRate, deltaTime * 10f);

                    if (tile.FoodPheromone < 0.05f)
                        tile.FoodPheromone = 0f;

                    if (tile.HomePheromone < 0.05f)
                        tile.HomePheromone = 0f;
                }
            }
        }

        private void Update()
        {
            EvaporatePheromones(Time.deltaTime);
        }

    }
}