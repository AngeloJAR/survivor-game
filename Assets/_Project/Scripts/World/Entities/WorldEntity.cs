using UnityEngine;

namespace Game.World.Entities
{
    public enum WorldEntityType
    {
        Plant,
        Animal,
        IntelligentCreature
    }

    public abstract class WorldEntity
    {
        public string Id { get; private set; }
        public string EntityName { get; protected set; }
        public WorldEntityType EntityType { get; protected set; }

        public Vector2Int Position { get; protected set; }

        public float Health { get; protected set; }
        public float MaxHealth { get; protected set; }

        public float Energy { get; protected set; }
        public float Hunger { get; protected set; }
        public float Thirst { get; protected set; }

        public float Age { get; protected set; }
        public float MaxAge { get; protected set; }

        public bool IsAlive { get; protected set; }

        protected WorldEntity(
            string entityName,
            WorldEntityType entityType,
            Vector2Int position,
            float maxHealth,
            float maxAge
        )
        {
            Id = System.Guid.NewGuid().ToString();

            EntityName = entityName;
            EntityType = entityType;
            Position = position;

            MaxHealth = maxHealth;
            Health = maxHealth;

            Energy = 100f;
            Hunger = 0f;
            Thirst = 0f;

            Age = 0f;
            MaxAge = maxAge;

            IsAlive = true;
        }

        public virtual void Tick(float deltaTime)
        {
            if (!IsAlive)
                return;

            Age += deltaTime;
            Energy -= deltaTime * 0.2f;

            if (Age >= MaxAge)
            {
                Die();
                return;
            }

            if (Energy <= 0f)
            {
                TakeDamage(deltaTime);
            }
        }

        public virtual void MoveTo(Vector2Int newPosition)
        {
            if (!IsAlive)
                return;

            Position = newPosition;
            Energy -= 1f;
        }

        public virtual void Eat(float amount)
        {
            if (!IsAlive)
                return;

            Hunger = Mathf.Max(0f, Hunger - amount);
        }

        public virtual void Drink(float amount)
        {
            if (!IsAlive)
                return;

            Thirst = Mathf.Max(0f, Thirst - amount);
        }

        public virtual void Rest(float amount)
        {
            if (!IsAlive)
                return;

            Energy = Mathf.Min(100f, Energy + amount);
        }

        public virtual void TakeDamage(float amount)
        {
            if (!IsAlive)
                return;

            Health -= amount;

            if (Health <= 0f)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            IsAlive = false;
            Health = 0f;
        }
    }
}