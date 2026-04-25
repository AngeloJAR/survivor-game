using Game.World.Biomes;
using Game.World.Core;
using Game.World.Generation;
using UnityEngine;

namespace Game.World.Resources
{
    public static class WorldResourceGenerator
    {
        public static void GenerateResources(WorldData worldData)
{
    Debug.Log("Generando recursos...");

    int totalResources = 0;

    foreach (var tile in worldData.Tiles)
    {
        AssignResource(tile, worldData.Seed);

        if (tile.ResourceType != WorldResourceType.None)
        {
            totalResources++;
        }
    }

    Debug.Log($"Recursos generados: {totalResources}");
}

        private static void AssignResource(WorldTile tile, int seed)
{
    float resourceNoise = NoiseGenerator.GetNoise(tile.X, tile.Y, seed + 5000, 35f);
    float clusterNoise = NoiseGenerator.GetNoise(tile.X, tile.Y, seed + 9000, 15f);

    tile.ResourceType = WorldResourceType.None;
    tile.ResourceAmount = 0;

    switch (tile.Biome)
    {
        case BiomeType.Forest:
        case BiomeType.Jungle:
            if (resourceNoise > 0.2f && clusterNoise > 0.3f)
            {
                tile.ResourceType = WorldResourceType.Tree;
                tile.ResourceAmount = Random.Range(5, 15);
            }
            break;

        case BiomeType.Plains:
            if (resourceNoise > 0.25f && clusterNoise > 0.4f)
            {
                tile.ResourceType = WorldResourceType.Food;
                tile.ResourceAmount = Random.Range(2, 8);
            }
            break;

        case BiomeType.Mountain:
            if (resourceNoise > 0.2f && clusterNoise > 0.3f)
            {
                tile.ResourceType = WorldResourceType.Stone;
                tile.ResourceAmount = Random.Range(10, 25);
            }

            if (resourceNoise > 0.5f && clusterNoise > 0.5f)
            {
                tile.ResourceType = WorldResourceType.Iron;
                tile.ResourceAmount = Random.Range(5, 15);
            }
            break;

        case BiomeType.Desert:
            if (resourceNoise > 0.4f && clusterNoise > 0.5f)
            {
                tile.ResourceType = WorldResourceType.Stone;
                tile.ResourceAmount = Random.Range(5, 10);
            }
            break;

        case BiomeType.Ocean:
            tile.ResourceType = WorldResourceType.Water;
            tile.ResourceAmount = 999;
            break;
    }
}
    }
}