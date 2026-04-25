using System.Collections.Generic;
using Game.World.Core;
using Game.World.Rendering;
using UnityEngine;

namespace Game.World.Streaming
{
    public class WorldStreamingSystem : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform target;

        [Header("Streaming")]
        [SerializeField] private int viewDistanceInChunks = 2;

        private WorldData worldData;
        private WorldChunkRenderer chunkRenderer;

        private readonly HashSet<Vector2Int> loadedChunks = new();

        private Vector2Int lastTargetChunk = new(int.MinValue, int.MinValue);

        // 👇 IMPORTANTE (esto es lo nuevo)
        public HashSet<Vector2Int> LoadedChunks => loadedChunks;

        public void Initialize(WorldData data, WorldChunkRenderer renderer)
        {
            worldData = data;
            chunkRenderer = renderer;

            if (target != null)
            {
                target.position = new Vector3(worldData.Width / 2f, worldData.Height / 2f, -10f);
            }

            UpdateVisibleChunks(true);
        }

        private void Update()
        {
            if (worldData == null || chunkRenderer == null || target == null)
                return;

            Vector2Int currentChunk = GetChunkFromWorldPosition(target.position);

            if (currentChunk != lastTargetChunk)
            {
                UpdateVisibleChunks(false);
            }
        }

        private void UpdateVisibleChunks(bool force)
        {
            Vector2Int centerChunk = GetChunkFromWorldPosition(target.position);

            if (!force && centerChunk == lastTargetChunk)
                return;

            lastTargetChunk = centerChunk;

            HashSet<Vector2Int> chunksToKeep = new();

            for (int x = -viewDistanceInChunks; x <= viewDistanceInChunks; x++)
            {
                for (int y = -viewDistanceInChunks; y <= viewDistanceInChunks; y++)
                {
                    Vector2Int chunkPos = new Vector2Int(centerChunk.x + x, centerChunk.y + y);

                    if (!worldData.Chunks.ContainsKey(chunkPos))
                        continue;

                    chunksToKeep.Add(chunkPos);

                    if (!loadedChunks.Contains(chunkPos))
                    {
                        chunkRenderer.RenderChunk(worldData.Chunks[chunkPos]);
                        loadedChunks.Add(chunkPos);
                    }
                }
            }

            List<Vector2Int> chunksToUnload = new();

            foreach (Vector2Int loadedChunk in loadedChunks)
            {
                if (!chunksToKeep.Contains(loadedChunk))
                {
                    chunksToUnload.Add(loadedChunk);
                }
            }

            foreach (Vector2Int chunkPos in chunksToUnload)
            {
                chunkRenderer.ClearChunk(worldData.Chunks[chunkPos]);
                loadedChunks.Remove(chunkPos);
            }
        }

        private Vector2Int GetChunkFromWorldPosition(Vector3 position)
        {
            int tileX = Mathf.FloorToInt(position.x);
            int tileY = Mathf.FloorToInt(position.y);

            int chunkX = Mathf.FloorToInt((float)tileX / worldData.ChunkSize);
            int chunkY = Mathf.FloorToInt((float)tileY / worldData.ChunkSize);

            return new Vector2Int(chunkX, chunkY);
        }
    }
}