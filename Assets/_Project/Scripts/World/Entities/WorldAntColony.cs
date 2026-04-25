using System.Collections.Generic;
using UnityEngine;
using Game.World.Simulation;
using Game.World.Core;

namespace Game.World.Entities
{
    public class WorldAntColony
    {

    private float reproductionTimer = 0f;
    private const float REPRODUCTION_INTERVAL = 8f;
    private const float ANT_COST = 25f;
    private const int MAX_ANTS = 80;

    private float starvationTimer = 0f;

    private const float FOOD_CONSUMPTION_PER_ANT = 0.005f;
    private const float STARVATION_DAMAGE_INTERVAL = 10f;

        public string Id { get; private set; }

        public Vector2Int NestPosition { get; private set; }

        public float Food { get; private set; }

        private List<WorldAnt> ants = new();

        public IReadOnlyList<WorldAnt> Ants => ants;

        public WorldAntColony(Vector2Int nestPosition)
        {
            Id = System.Guid.NewGuid().ToString();
            NestPosition = nestPosition;
            Food = 150f;
        }

        public void AddAnt(WorldAnt ant)
        {
            if (ant == null)
                return;

            ants.Add(ant);
            ant.SetColony(this);
        }

        public void RemoveAnt(WorldAnt ant)
        {
            if (ant == null)
                return;

            ants.Remove(ant);
        }

        public void AddFood(float amount)
        {
            Food += amount;

            if (Food > 200f)
                Food = 200f;
        }

        public bool ConsumeFood(float amount)
        {
            if (Food < amount)
                return false;

            Food -= amount;
            return true;
        }

        public void Tick(float deltaTime)
        {
            CleanDeadAnts();

            ConsumeColonyFood(deltaTime);

            reproductionTimer += deltaTime;

            if (reproductionTimer >= REPRODUCTION_INTERVAL)
            {
                TrySpawnAnt();
                reproductionTimer = 0f;
            }
        }

        private void TrySpawnAnt()
        {
            if (ants.Count >= MAX_ANTS)
                return;

            if (WorldSimulationSystem.Instance == null)
                return;

            Vector2Int spawnPosition = NestPosition + new Vector2Int(
                Random.Range(-1, 2),
                Random.Range(-1, 2)
            );

            if (WorldManager.Instance == null)
                return;

            if (!WorldManager.Instance.IsValidPlantTile(spawnPosition))
                return;

            if (!ConsumeFood(ANT_COST))
                return;

            WorldAnt newAnt = new WorldAnt(spawnPosition);

            AddAnt(newAnt);

            WorldSimulationSystem.Instance.AddEntity(newAnt);

            Debug.Log($"Nueva hormiga creada. Total: {ants.Count} | Comida: {Food}");
        }

        private void ConsumeColonyFood(float deltaTime)
        {
            if (ants.Count <= 0)
                return;

            Food -= ants.Count * FOOD_CONSUMPTION_PER_ANT * deltaTime;

            if (Food < 0f)
                Food = 0f;

            if (Food > 0f)
            {
                starvationTimer = 0f;
                return;
            }

            starvationTimer += deltaTime;

            if (starvationTimer >= STARVATION_DAMAGE_INTERVAL)
            {
                KillOneAntFromStarvation();
                starvationTimer = 0f;
            }
        }

        private void KillOneAntFromStarvation()
        {
            if (ants.Count == 0)
                return;

            WorldAnt ant = ants[Random.Range(0, ants.Count)];

            if (ant == null || !ant.IsAlive)
            {
                CleanDeadAnts();
                return;
            }

            ant.TakeDamage(9999f);

            Debug.Log($"Hormiga murió por hambre de colonia. Hormigas: {ants.Count} | Comida: {Food}");
        }

        private void CleanDeadAnts()
        {
            ants.RemoveAll(ant => ant == null || !ant.IsAlive);
        }
    }
}