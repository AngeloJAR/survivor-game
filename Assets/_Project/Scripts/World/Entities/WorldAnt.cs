using Game.World.Core;
using Game.World.Simulation;
using UnityEngine;


namespace Game.World.Entities
{
    public class WorldAnt : WorldEntity
    {
        private float actionTimer;

        public WorldAnt(Vector2Int position)
            : base(
                entityName: "Ant",
                entityType: WorldEntityType.Animal,
                position: position,
                maxHealth: 30f,
                maxAge: 200f
            )
        {
            actionTimer = 0f;
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            if (!IsAlive)
                return;

            actionTimer += deltaTime;

            if (actionTimer >= 0.5f)
            {
                Act();
                actionTimer = 0f;
            }
            // ⚡ consumo constante
            Energy -= deltaTime * 2f;

            if (Energy <= 0f)
            {
                TakeDamage(deltaTime * 5f);
            }

            Hunger += deltaTime * 2f;

            if (Hunger >= 100f)
            {
                TakeDamage(deltaTime * 3f);
            }
        }

        private void Act()
        {
            if (WorldSimulationSystem.Instance == null)
                return;

            WorldPlant targetPlant = WorldSimulationSystem.Instance.GetNearestEntityOfType<WorldPlant>(
                Position,
                8
            );

            if (targetPlant != null)
            {
                int distanceToPlant =
                    Mathf.Abs(Position.x - targetPlant.Position.x) +
                    Mathf.Abs(Position.y - targetPlant.Position.y);

                if (distanceToPlant <= 1)
                {
                    EatPlant(targetPlant);
                }
                else
                {
                    MoveToward(targetPlant.Position);
                }

                return;
            }

            MoveRandom();
        }

        private void MoveToward(Vector2Int target)
        {
            int dx = target.x - Position.x;
            int dy = target.y - Position.y;

            Vector2Int step = Position;

            if (Mathf.Abs(dx) > Mathf.Abs(dy))
                step.x += dx > 0 ? 1 : -1;
            else if (dy != 0)
                step.y += dy > 0 ? 1 : -1;

            TryMove(step);
        }

        private void MoveRandom()
        {
            Vector2Int newPosition = new Vector2Int(
                Position.x + Random.Range(-1, 2),
                Position.y + Random.Range(-1, 2)
            );

            TryMove(newPosition);
        }

        private void TryMove(Vector2Int newPosition)
        {
            if (newPosition == Position)
                return;

            if (WorldManager.Instance == null)
                return;

            if (!WorldManager.Instance.IsValidPlantTile(newPosition))
                return;

            MoveTo(newPosition);
        }

        private void EatPlant(WorldPlant plant)
        {
            if (plant == null || !plant.IsAlive)
                return;

            plant.TakeDamage(20f);

            Eat(20f);
            Rest(10f);

            if (colony != null)
            {
                colony.AddFood(15f);
            }
        }

        private WorldAntColony colony;

        public void SetColony(WorldAntColony newColony)
        {
            colony = newColony;
        }
        
    }
}