using UnityEngine;
using Game.World.Simulation;
using Game.World.Core;

namespace Game.World.Entities
{
    public class WorldPlant : WorldEntity
    {
        private float growthTimer;
        private float reproductionTimer;

        public WorldPlant(Vector2Int position)
            : base(
    entityName: "Plant",
    entityType: WorldEntityType.Plant,
    position: position,
    maxHealth: 50f,
    maxAge: 300f
)
        {
            growthTimer = 0f;
            reproductionTimer = 0f;
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            if (!IsAlive)
                return;

            // 🌱 CRECIMIENTO
            growthTimer += deltaTime;

            if (growthTimer >= 5f)
            {
                Grow();
                growthTimer = 0f;
            }

            // ⚡ ENERGÍA (fotosíntesis)
            Energy += deltaTime * 0.5f;
            if (Energy > 100f)
                Energy = 100f;

            // 🌿 REPRODUCCIÓN
            reproductionTimer += deltaTime;

            if (reproductionTimer >= 15f && Energy > 60f)
            {
                TryReproduce();
                reproductionTimer = 0f;
                Energy -= 30f;
            }

            // ☠️ MUERTE NATURAL
            if (Age >= MaxAge || Health <= 0f)
            {
                Die();
            }
        }

        private void Grow()
        {
            Health += 2f;

            if (Health > MaxHealth)
                Health = MaxHealth;
        }

        private void TryReproduce()
        {
            if (WorldSimulationSystem.Instance == null)
                return;

            int nearby = WorldSimulationSystem.Instance.GetEntitiesNear(Position, 4);

            if (nearby >= 3)
                return;

            int offsetX = Random.Range(-2, 3);
            int offsetY = Random.Range(-2, 3);

            Vector2Int newPosition = new Vector2Int(
                Position.x + offsetX,
                Position.y + offsetY
            );

            if (newPosition == Position)
                return;
            if (WorldManager.Instance == null)
                return;

            if (!WorldManager.Instance.IsValidPlantTile(newPosition))
                return;

            int nearbyNewPosition = WorldSimulationSystem.Instance.GetEntitiesNear(newPosition, 2);

            if (nearbyNewPosition >= 2)
                return;

            WorldPlant newPlant = new WorldPlant(newPosition);

            WorldSimulationSystem.Instance.AddEntity(newPlant);
        }
    }
}