using Game.World.Core;
using Game.World.Generation;
using Game.World.Streaming;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.World.Rendering
{
    public class WorldTilemapRenderer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WorldManager worldManager;
        [SerializeField] private Tilemap groundTilemap;
        [SerializeField] private Tilemap resourcesTilemap;
        [SerializeField] private WorldStreamingSystem streamingSystem;

        [Header("Biome Tiles")]
        [SerializeField] private TileBase oceanTile;
        [SerializeField] private TileBase beachTile;
        [SerializeField] private TileBase plainsTile;
        [SerializeField] private TileBase forestTile;
        [SerializeField] private TileBase jungleTile;
        [SerializeField] private TileBase desertTile;
        [SerializeField] private TileBase snowTile;
        [SerializeField] private TileBase mountainTile;

        [Header("Resource Sprites")]
        [SerializeField] private Sprite treeSprite;
        [SerializeField] private Sprite stoneSprite;
        [SerializeField] private Sprite ironSprite;
        [SerializeField] private Sprite foodSprite;
        [SerializeField] private Sprite waterSprite;

        private WorldChunkRenderer chunkRenderer;

        private void Start()
        {
            chunkRenderer = new WorldChunkRenderer(
                groundTilemap,
                resourcesTilemap,
                oceanTile,
                beachTile,
                plainsTile,
                forestTile,
                jungleTile,
                desertTile,
                snowTile,
                mountainTile,
                treeSprite,
                stoneSprite,
                ironSprite,
                foodSprite,
                waterSprite
            );

            GenerateAndRender();
        }

        public void GenerateAndRender()
{
    WorldData worldData = worldManager.WorldData;

    groundTilemap.ClearAllTiles();
    resourcesTilemap.ClearAllTiles();

    if (streamingSystem != null)
    {
        streamingSystem.Initialize(worldData, chunkRenderer);
        return;
    }

    RenderAllChunks(worldData);
}

        private void RenderAllChunks(WorldData worldData)
        {
            foreach (var chunk in worldData.Chunks.Values)
            {
                chunkRenderer.RenderChunk(chunk);
            }
        }
    }
}