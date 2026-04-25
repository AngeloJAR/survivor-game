using Game.World.Biomes;
using Game.World.Core;
using UnityEngine;
using Game.World.Resources;


namespace Game.World.Generation
{
    public class WorldGenerator : MonoBehaviour
    {
        [SerializeField] private WorldConfig config;

        public WorldData CurrentWorld { get; private set; }

        public WorldData GenerateWorld()
        {
            int finalSeed = config.useRandomSeed
                ? Random.Range(0, int.MaxValue)
                : config.seed;

            CurrentWorld = new WorldData(config.width, config.height, finalSeed, config.chunkSize);

            for (int x = 0; x < config.width; x++)
            {
                for (int y = 0; y < config.height; y++)
                {
                    WorldTile tile = GenerateTile(x, y, finalSeed);
                    CurrentWorld.Tiles[x, y] = tile;
                CurrentWorld.AddTileToChunk(tile);
                }
            }
            WorldResourceGenerator.GenerateResources(CurrentWorld);

            Debug.Log($"World generated with seed: {finalSeed}");
Debug.Log($"Chunks generated: {CurrentWorld.Chunks.Count}");
            return CurrentWorld;
        }

        private WorldTile GenerateTile(int x, int y, int seed)
        {
            float height = NoiseGenerator.GetNoise(x, y, seed, config.heightScale);
            float moisture = NoiseGenerator.GetNoise(x, y, seed + 1000, config.moistureScale);
            float temperature = NoiseGenerator.GetNoise(x, y, seed + 2000, config.temperatureScale);

            WorldTile tile = new WorldTile
            {
                X = x,
                Y = y,
                Height = height,
                Moisture = moisture,
                Temperature = temperature
            };

            tile.Biome = BiomeResolver.Resolve(tile, config);
            tile.HasWater = tile.Biome == BiomeType.Ocean;
            tile.IsWalkable = tile.Biome != BiomeType.Ocean;

            return tile;
        }
    }
}