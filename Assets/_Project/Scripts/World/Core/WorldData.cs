using System.Collections.Generic;
using UnityEngine;

namespace Game.World.Core
{
    public class WorldData
    {
        public int Width;
        public int Height;
        public int Seed;
        public int ChunkSize;

        public WorldTile[,] Tiles;

        public Dictionary<Vector2Int, WorldChunk> Chunks;

        public WorldData(int width, int height, int seed, int chunkSize)
        {
            Width = width;
            Height = height;
            Seed = seed;
            ChunkSize = chunkSize;

            Tiles = new WorldTile[width, height];
            Chunks = new Dictionary<Vector2Int, WorldChunk>();
        }

        public void AddTileToChunk(WorldTile tile)
        {
            int chunkX = tile.X / ChunkSize;
            int chunkY = tile.Y / ChunkSize;

            Vector2Int chunkPosition = new Vector2Int(chunkX, chunkY);

            if (!Chunks.ContainsKey(chunkPosition))
            {
                Chunks.Add(
                    chunkPosition,
                    new WorldChunk(chunkX, chunkY, ChunkSize)
                );
            }

            Chunks[chunkPosition].AddTile(tile);
        }
    }
}