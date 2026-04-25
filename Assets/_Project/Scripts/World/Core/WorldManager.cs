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
    }
}