using UnityEngine;
using UnityEngine.Pool;

namespace DesignPatterns
{
    public class EnemyPool : MonoBehaviour
    {
        [SerializeField] private BaseEnemy _enemyPrefab;
        [SerializeField] private int _defaultCapacity = 10;
        [SerializeField] private int _maxSize = 30;
        [SerializeField] private bool _collectionCheck = true;

        private IObjectPool<BaseEnemy> _pool;
        private Vector3 _spawnPosition;

        private void Awake()
        {
            _pool = new ObjectPool<BaseEnemy>(
                CreateEnemy,
                OnGetFromPool,
                OnReleaseToPool,
                OnDestroyPoolObject,
                _collectionCheck,
                _defaultCapacity,
                _maxSize);
        }

        public BaseEnemy Spawn(Vector3 position)
        {
            _spawnPosition = position;

            BaseEnemy enemy = _pool.Get();
            enemy.SetPool(_pool);
            enemy.ReUse(position);

            return enemy;
        }

        private BaseEnemy CreateEnemy()
        {
            BaseEnemy enemy = Instantiate(_enemyPrefab, transform);
            enemy.gameObject.SetActive(false);

            return enemy;
        }

        private void OnGetFromPool(BaseEnemy enemy)
        {
            enemy.transform.position = _spawnPosition;
            enemy.gameObject.SetActive(true);
        }

        private void OnReleaseToPool(BaseEnemy enemy)
        {
            enemy.gameObject.SetActive(false);
        }

        private void OnDestroyPoolObject(BaseEnemy enemy)
        {
            Destroy(enemy.gameObject);
        }
    }
}
