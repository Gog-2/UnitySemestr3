using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns
{
    public class FabricEnemy : MonoBehaviour
    {
        [Serializable]
        public struct PoolEntry
        {
            public EnemySO Data;
            public EnemyPool Pool;
        }

        [SerializeField] private List<PoolEntry> _entries = new List<PoolEntry>();

        private readonly Dictionary<EnemySO, EnemyPool> _pools = new Dictionary<EnemySO, EnemyPool>();

        private void Awake()
        {
            foreach (PoolEntry entry in _entries)
            {
                _pools.Add(entry.Data, entry.Pool);
            }
        }

        public BaseEnemy Create(EnemySO data, Vector3 position)
        {
            EnemyPool pool = _pools[data];
            BaseEnemy enemy = pool.Spawn(position);
            enemy.Init(data.Health, data.MoveSpeed, data.CreateMoveStrategy());

            return enemy;
        }
    }
}
