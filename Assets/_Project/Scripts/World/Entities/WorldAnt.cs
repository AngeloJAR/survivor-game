using Game.World.Core;
using Game.World.Simulation;
using UnityEngine;

namespace Game.World.Entities
{
    public class WorldAnt : WorldEntity
    {
        private const float ACTION_INTERVAL = 0.5f;
        private const float FOOD_PHEROMONE_AMOUNT = 40f;
        private const float EXPLORATION_CHANCE = 0.15f;
        private const float MIN_PHEROMONE_TO_FOLLOW = 12f;

        private float actionTimer;

        private WorldAntColony colony;
        private bool isCarryingFood = false;
        private Vector2Int previousPosition;

        public WorldAnt(Vector2Int position)
            : base(
                entityName: "Ant",
                entityType: WorldEntityType.Animal,
                position: position,
                maxHealth: 30f,
                maxAge: 900f
            )
        {
            actionTimer = 0f;
            previousPosition = position;
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            if (!IsAlive)
                return;

            actionTimer += deltaTime;

            if (actionTimer >= ACTION_INTERVAL)
            {
                Act();
                actionTimer = 0f;
            }

            Energy -= deltaTime * 0.05f;

            if (Energy <= 0f)
                TakeDamage(deltaTime);

            Hunger += deltaTime * 0.08f;

            if (Hunger >= 100f)
                TakeDamage(deltaTime);
        }

        private void Act()
        {
            if (WorldSimulationSystem.Instance == null)
                return;

            if (isCarryingFood && colony != null)
            {
                ReturnToNest();
                return;
            }

            WorldPlant closePlant = WorldSimulationSystem.Instance.GetNearestEntityOfType<WorldPlant>(
                Position,
                3
            );

            if (closePlant != null)
            {
                MoveToOrEatPlant(closePlant);
                return;
            }

            if (Random.value > EXPLORATION_CHANCE && TryFollowFoodPheromone())
                return;

            WorldPlant targetPlant = WorldSimulationSystem.Instance.GetNearestEntityOfType<WorldPlant>(
                Position,
                12
            );

            if (targetPlant != null)
            {
                MoveToOrEatPlant(targetPlant);
                return;
            }

            MoveRandom();
        }

        private void ReturnToNest()
        {
            WorldManager.Instance?.AddFoodPheromone(Position, FOOD_PHEROMONE_AMOUNT);

            Vector2Int nestPosition = colony.NestPosition;

            int distanceToNest =
                Mathf.Abs(Position.x - nestPosition.x) +
                Mathf.Abs(Position.y - nestPosition.y);

            if (distanceToNest <= 1)
            {
                DeliverFood();
                return;
            }

            MoveToward(nestPosition);
        }

        private void MoveToOrEatPlant(WorldPlant plant)
        {
            if (plant == null || !plant.IsAlive)
                return;

            int distanceToPlant =
                Mathf.Abs(Position.x - plant.Position.x) +
                Mathf.Abs(Position.y - plant.Position.y);

            if (distanceToPlant <= 1)
            {
                EatPlant(plant);
                return;
            }

            MoveToward(plant.Position);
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
            Vector2Int newPosition = Position;

            for (int i = 0; i < 5; i++)
            {
                newPosition = new Vector2Int(
                    Position.x + Random.Range(-1, 2),
                    Position.y + Random.Range(-1, 2)
                );

                if (newPosition != previousPosition)
                    break;
            }

            TryMove(newPosition);
        }

        private bool TryFollowFoodPheromone()
        {
            if (WorldManager.Instance == null)
                return false;

            Vector2Int bestPosition = Position;
            float bestPheromone = 0f;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (x == 0 && y == 0)
                        continue;

                    Vector2Int checkPosition = new Vector2Int(Position.x + x, Position.y + y);

                    if (checkPosition == previousPosition)
                        continue;

                    if (!WorldManager.Instance.IsValidPlantTile(checkPosition))
                        continue;

                    WorldTile tile = WorldManager.Instance.GetTile(checkPosition);

                    if (tile == null)
                        continue;

                    if (tile.FoodPheromone > bestPheromone)
                    {
                        bestPheromone = tile.FoodPheromone;
                        bestPosition = checkPosition;
                    }
                }
            }

            if (bestPheromone < MIN_PHEROMONE_TO_FOLLOW)
                return false;

            TryMove(bestPosition);
            return true;
        }

        private void TryMove(Vector2Int newPosition)
        {
            if (newPosition == Position)
                return;

            if (WorldManager.Instance == null)
                return;

            if (!WorldManager.Instance.IsValidPlantTile(newPosition))
                return;

            previousPosition = Position;
            MoveTo(newPosition);
        }

        private void EatPlant(WorldPlant plant)
        {
            if (plant == null || !plant.IsAlive)
                return;

            plant.TakeDamage(20f);

            Eat(20f);
            Rest(10f);

            isCarryingFood = true;
        }

        private void DeliverFood()
        {
            if (colony == null)
                return;

            colony.AddFood(15f);
            isCarryingFood = false;

            Debug.Log($"Entregando comida al nido. Comida colonia: {colony.Food}");
        }

        public void SetColony(WorldAntColony newColony)
        {
            colony = newColony;
        }
    }
}