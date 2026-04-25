using UnityEngine;

namespace Game.World.Core
{
    [CreateAssetMenu(fileName = "WorldConfig", menuName = "Game/World/World Config")]
    public class WorldConfig : ScriptableObject
    {
        [Header("World Size")]
        public int width = 200;
        public int height = 200;

        [Header("Chunks")]
        public int chunkSize = 16;

        [Header("Seed")]
        public bool useRandomSeed = true;
        public int seed = 12345;

        [Header("Noise Scale")]
        public float heightScale = 40f;
        public float moistureScale = 35f;
        public float temperatureScale = 45f;

        [Header("Water")]
        [Range(0f, 1f)] public float waterLevel = 0.35f;

        [Header("Mountains")]
        [Range(0f, 1f)] public float mountainLevel = 0.78f;
    }
}