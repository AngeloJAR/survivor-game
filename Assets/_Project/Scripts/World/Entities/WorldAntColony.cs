using System.Collections.Generic;
using UnityEngine;

namespace Game.World.Entities
{
    public class WorldAntColony
    {
        public string Id { get; private set; }

        public Vector2Int NestPosition { get; private set; }

        public float Food { get; private set; }

        private List<WorldAnt> ants = new();

        public IReadOnlyList<WorldAnt> Ants => ants;

        public WorldAntColony(Vector2Int nestPosition)
        {
            Id = System.Guid.NewGuid().ToString();
            NestPosition = nestPosition;
            Food = 50f; // comida inicial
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
    }
}