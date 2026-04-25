using Game.World.Biomes;
using Game.World.Resources;


namespace Game.World.Core
{
    [System.Serializable]
    public class WorldTile
    {
        public float FoodPheromone;
        public float HomePheromone;
        public int X;
        public int Y;

        public float Height;
        public float Moisture;
        public float Temperature;

        public BiomeType Biome;

        public bool IsWalkable;
        public bool HasWater;

public WorldResourceType ResourceType;
        public int ResourceAmount;
    }
}