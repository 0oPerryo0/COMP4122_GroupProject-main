using System.Collections.Generic;
using UnityEngine;

namespace COMP4122.Combat
{
    /// <summary>
    /// Fixed-size component pool. Every instance is created once up front and afterwards
    /// is only activated/deactivated, so gameplay code never calls Instantiate or Destroy.
    /// </summary>
    public sealed class ComponentPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform container;
        private readonly Stack<T> available = new Stack<T>();
        private readonly int capacity;
        private int created;

        public ComponentPool(T prefab, Transform container, int prewarm, int capacity)
        {
            this.prefab = prefab;
            this.container = container;
            this.capacity = Mathf.Max(1, capacity);

            int initial = Mathf.Clamp(prewarm, 1, this.capacity);
            for (int i = 0; i < initial; i++)
            {
                available.Push(CreateInactive());
            }
        }

        public int AvailableCount => available.Count;

        public int CreatedCount => created;

        /// <summary>Returns an active instance, or null when the pool is exhausted.</summary>
        public T Get()
        {
            T instance = null;
            if (available.Count > 0)
            {
                instance = available.Pop();
            }
            else if (created < capacity)
            {
                instance = CreateInactive();
            }

            if (instance == null)
            {
                return null;
            }

            instance.gameObject.SetActive(true);
            return instance;
        }

        /// <summary>Deactivates an instance and keeps it for reuse.</summary>
        public void Release(T instance)
        {
            if (instance == null || !instance.gameObject.activeSelf)
            {
                return;
            }

            instance.gameObject.SetActive(false);
            available.Push(instance);
        }

        private T CreateInactive()
        {
            T instance = Object.Instantiate(prefab, container);
            instance.gameObject.SetActive(false);
            created++;
            return instance;
        }
    }
}
