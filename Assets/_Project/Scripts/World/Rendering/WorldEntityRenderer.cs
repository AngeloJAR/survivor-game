using System.Collections.Generic;
using Game.World.Core;
using Game.World.Entities;
using Game.World.Simulation;
using Game.World.Streaming;
using UnityEngine;

namespace Game.World.Rendering
{
    public class WorldEntityRenderer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WorldSimulationSystem simulationSystem;
        [SerializeField] private WorldManager worldManager;
        [SerializeField] private WorldStreamingSystem streamingSystem;

        [Header("Prefabs")]
        [SerializeField] private GameObject plantPrefab;
        [SerializeField] private GameObject antPrefab;
        [SerializeField] private GameObject antNestPrefab;

        private readonly Dictionary<string, GameObject> entityObjects = new();

        private void Update()
        {
            if (simulationSystem == null || worldManager == null || streamingSystem == null)
                return;

            if (worldManager.WorldData == null)
                return;

            RenderEntities();
        }

        private void RenderEntities()
        {
            foreach (WorldEntity entity in simulationSystem.Entities)
            {
                if (!entity.IsAlive)
                {
                    HideEntity(entity);
                    continue;
                }

                if (!IsEntityInLoadedChunk(entity))
                {
                    HideEntity(entity);
                    continue;
                }

                if (!entityObjects.ContainsKey(entity.Id))
                {
                    CreateEntityObject(entity);
                }

                GameObject obj = entityObjects[entity.Id];

                if (obj == null)
                    continue;

                obj.SetActive(true);
                obj.transform.position = new Vector3(
                    entity.Position.x + 0.5f,
                    entity.Position.y + 0.5f,
                    -1f
                );
            }
        }

        private bool IsEntityInLoadedChunk(WorldEntity entity)
        {
            int chunkX = Mathf.FloorToInt((float)entity.Position.x / worldManager.WorldData.ChunkSize);
            int chunkY = Mathf.FloorToInt((float)entity.Position.y / worldManager.WorldData.ChunkSize);

            Vector2Int entityChunk = new Vector2Int(chunkX, chunkY);

            return streamingSystem.LoadedChunks.Contains(entityChunk);
        }

        private void HideEntity(WorldEntity entity)
        {
            if (!entityObjects.ContainsKey(entity.Id))
                return;

            GameObject obj = entityObjects[entity.Id];

            if (obj != null)
                obj.SetActive(false);
        }

        private void CreateEntityObject(WorldEntity entity)
        {
            GameObject prefab = GetPrefabForEntity(entity);

            if (prefab == null)
                return;

            GameObject obj = Instantiate(prefab);
            obj.name = entity.EntityName;
            entityObjects.Add(entity.Id, obj);
        }

        private GameObject GetPrefabForEntity(WorldEntity entity)
        {
            if (entity is WorldPlant)
                return plantPrefab;

            if (entity is WorldAnt)
                return antPrefab;

            if (entity is WorldAntNest)
                return antNestPrefab;

            return null;
        }
    }
}