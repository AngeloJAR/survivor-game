using UnityEngine;

namespace Game.World.Generation
{
    public static class NoiseGenerator
    {
        public static float GetNoise(int x, int y, int seed, float scale)
        {
            if (scale <= 0)
                scale = 0.0001f;

            float offsetX = seed * 0.1234f;
            float offsetY = seed * 0.5678f;

            float sampleX = (x + offsetX) / scale;
            float sampleY = (y + offsetY) / scale;

            return Mathf.PerlinNoise(sampleX, sampleY);
        }
    }
}