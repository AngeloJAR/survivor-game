using Game.World.Core;

namespace Game.World.Biomes
{
    public static class BiomeResolver
    {
        public static BiomeType Resolve(WorldTile tile, WorldConfig config)
        {
            if (tile.Height < 0.20f)
    return BiomeType.Ocean;

            if (tile.Height < config.waterLevel + 0.05f)
                return BiomeType.Beach;

            if (tile.Height > config.mountainLevel)
                return BiomeType.Mountain;

            if (tile.Temperature < 0.25f)
                return BiomeType.Snow;

            if (tile.Temperature > 0.65f && tile.Moisture < 0.35f)
                return BiomeType.Desert;

            if (tile.Temperature > 0.65f && tile.Moisture > 0.65f)
                return BiomeType.Jungle;

            if (tile.Moisture > 0.55f)
                return BiomeType.Forest;

            return BiomeType.Plains;
        }
    }
}