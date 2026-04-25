using Game.World.Core;
using Game.World.Streaming;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.World.Rendering
{
    public class WorldPheromoneDebugRenderer : MonoBehaviour
    {
        [SerializeField] private WorldManager worldManager;
        [SerializeField] private WorldStreamingSystem streamingSystem;
        [SerializeField] private Tilemap groundTilemap;

        private void Update()
        {
            if (worldManager == null || worldManager.WorldData == null)
                return;

            RenderPheromones();
        }

        private void RenderPheromones()
        {
            foreach (var chunkPos in streamingSystem.LoadedChunks)
            {
                if (!worldManager.WorldData.Chunks.TryGetValue(chunkPos, out var chunk))
                    continue;

                foreach (var tile in chunk.Tiles)
                {
                    Vector3Int pos = new Vector3Int(tile.X, tile.Y, 0);

                    groundTilemap.SetTileFlags(pos, TileFlags.None);
                    groundTilemap.SetColor(pos, GetColor(tile));
                }
            }
        }

        private Color GetColor(WorldTile tile)
        {
            float food = Mathf.Clamp01(tile.FoodPheromone / 100f);
            float home = Mathf.Clamp01(tile.HomePheromone / 100f);

            if (food <= 0f && home <= 0f)
                return Color.white;

            Color foodColor = Color.Lerp(Color.white, Color.yellow, food);
            Color homeColor = Color.Lerp(Color.white, Color.cyan, home);

            return Color.Lerp(foodColor, homeColor, home);
        }
    }
}