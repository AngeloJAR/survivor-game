using System.Collections.Generic;
using Game.World.Entities;
using UnityEngine;

namespace Game.World.Simulation
{
    public class WorldSimulationSystem : MonoBehaviour
    {
        public static WorldSimulationSystem Instance { get; private set; }

        private readonly List<WorldEntity> entities = new();
        private readonly List<WorldEntity> pendingEntities = new();

        public IReadOnlyList<WorldEntity> Entities => entities;

        public int GetEntitiesNear(Vector2Int position, int radius)
        {
            int count = 0;

            for (int i = 0; i < entities.Count; i++)
            {
                var e = entities[i];

                if (!e.IsAlive)
                    continue;

                int dist = Mathf.Max(
            Mathf.Abs(e.Position.x - position.x),
            Mathf.Abs(e.Position.y - position.y)
        );
                if (dist <= radius)
                    count++;
            }

            return count;
        }


        public T GetNearestEntityOfType<T>(Vector2Int position, int radius) where T : WorldEntity
        {
            T nearest = null;
            int bestDistance = int.MaxValue;

            foreach (WorldEntity entity in entities)
            {
                if (!entity.IsAlive)
                    continue;

                if (entity is not T typedEntity)
                    continue;

                int dist = Mathf.Abs(entity.Position.x - position.x) +
                        Mathf.Abs(entity.Position.y - position.y);

                if (dist > radius)
                    continue;

                if (dist < bestDistance)
                {
                    bestDistance = dist;
                    nearest = typedEntity;
                }
            }

            return nearest;
        }

        [Header("Debug")]
        [SerializeField] private bool logEntityCount = true;
        [SerializeField] private float logInterval = 5f;

        private float logTimer;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            TickEntities(deltaTime);
            AddPendingEntities();
            DebugLog();
        }

        public void AddEntity(WorldEntity entity)
        {
            if (entity == null)
                return;

            pendingEntities.Add(entity);
        }

        private void TickEntities(float deltaTime)
        {
            for (int i = entities.Count - 1; i >= 0; i--)
            {
                WorldEntity entity = entities[i];

                entity.Tick(deltaTime);

                if (!entity.IsAlive)
                {
                    entities.RemoveAt(i);
                }
            }
        }

        private void AddPendingEntities()
        {
            if (pendingEntities.Count == 0)
                return;

            entities.AddRange(pendingEntities);
            pendingEntities.Clear();
        }

        private void DebugLog()
        {
            if (!logEntityCount)
                return;

            logTimer += Time.deltaTime;

            if (logTimer >= logInterval)
            {
                Debug.Log($"Entidades vivas: {entities.Count}");
                logTimer = 0f;
            }
        }
    }
}