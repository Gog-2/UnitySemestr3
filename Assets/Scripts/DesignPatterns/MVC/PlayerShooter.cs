using System.Threading;
using Cysharp.Threading.Tasks;
using SpaceInveidors.Bullet;
using UnityEngine;

namespace DesignPatterns.MVC
{
    public class PlayerShooter
    {
        private readonly IBulletProvider _bulletProvider;
        private readonly Transform _shootPoint;
        private readonly int _damage;
        private readonly float _bulletSpeed;
        private readonly float _shotCooldown;

        private bool _canShoot = true;

        public bool CanShoot => _canShoot;

        public PlayerShooter(
            IBulletProvider bulletProvider,
            Transform shootPoint,
            int damage,
            float bulletSpeed,
            float shotCooldown)
        {
            _bulletProvider = bulletProvider;
            _shootPoint = shootPoint;
            _damage = damage;
            _bulletSpeed = bulletSpeed;
            _shotCooldown = shotCooldown;
        }

        public void Shoot(CancellationToken token)
        {
            if (!_canShoot || _bulletProvider == null || _shootPoint == null)
            {
                return;
            }

            _bulletProvider.SpawnPlayerBullet(_shootPoint.position, _damage, _bulletSpeed);

            _canShoot = false;
            ResetCooldownAsync(token).Forget();
        }

        private async UniTaskVoid ResetCooldownAsync(CancellationToken token)
        {
            bool isCanceled = await UniTask
                .WaitForSeconds(_shotCooldown, cancellationToken: token)
                .SuppressCancellationThrow();

            if (isCanceled)
            {
                return;
            }

            _canShoot = true;
        }
    }
}
