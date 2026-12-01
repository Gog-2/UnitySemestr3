using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace DesignPatterns
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private FabricEnemy _fabric;
        [SerializeField] private EnemySO[] _enemyData;
        [SerializeField] private Transform _pointA;
        [SerializeField] private Transform _pointB;
        [SerializeField] private float _interval = 2f;
        [SerializeField] private int _maxAlive = 10;

        private readonly List<BaseEnemy> _alive = new List<BaseEnemy>();

        private void Start()
        {
            SpawnLoopAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        private async UniTaskVoid SpawnLoopAsync(CancellationToken token)
        {
            while (true)
            {
                if (_alive.Count < _maxAlive)
                {
                    Spawn();
                }

                await UniTask.WaitForSeconds(_interval, cancellationToken: token);
            }
        }

        private void Spawn()
        {
            Vector3 position = Vector3.Lerp(_pointA.position, _pointB.position, Random.value);
            BaseEnemy enemy = _fabric.Create(
                _enemyData[Random.Range(0,_enemyData.Length)], 
                position);

            enemy.Died += HandleEnemyDied;
            _alive.Add(enemy);
        }

        private void HandleEnemyDied(BaseEnemy enemy)
        {
            enemy.Died -= HandleEnemyDied;
            _alive.Remove(enemy);
        }
    }
}
