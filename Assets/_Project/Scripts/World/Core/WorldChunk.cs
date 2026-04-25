using System.Collections.Generic;

namespace Game.World.Core
{
    public class WorldChunk
    {
        public int ChunkX { get; private set; }
        public int ChunkY { get; private set; }

        public int Size { get; private set; }

        public List<WorldTile> Tiles { get; private set; }

        public WorldChunk(int chunkX, int chunkY, int size)
        {
            ChunkX = chunkX;
            ChunkY = chunkY;
            Size = size;
            Tiles = new List<WorldTile>(size * size);
        }

        public void AddTile(WorldTile tile)
        {
            Tiles.Add(tile);
        }
    }
}