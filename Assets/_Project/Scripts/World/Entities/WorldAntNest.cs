using UnityEngine;

namespace Game.World.Entities
{
    public class WorldAntNest : WorldEntity
    {
        public WorldAntColony Colony { get; private set; }

        public WorldAntNest(Vector2Int position, WorldAntColony colony)
            : base(
                entityName: "Ant Nest",
                entityType: WorldEntityType.IntelligentCreature,
                position: position,
                maxHealth: 200f,
                maxAge: 999999f
            )
        {
            Colony = colony;
        }

        public override void Tick(float deltaTime)
        {
            // El nido por ahora no envejece ni consume energía.
        }
    }
}