using System;
using UnityEngine;
using UnityEngine.Pool;

namespace DesignPatterns
{
    public class BaseEnemy : MonoBehaviour, IDamage
    {
        [SerializeField] protected Rigidbody2D _rb;
        [SerializeField] protected int _health = 1;
        [SerializeField] protected float _speed = 1f;

        protected MoveStrategy _moveStrategy;

        private IObjectPool<BaseEnemy> _pool;
        private bool _isDead;

        public event Action<BaseEnemy> Died;

        public bool IsAlive
        {
            get { return !_isDead; }
        }

        public void SetPool(IObjectPool<BaseEnemy> pool)
        {
            _pool = pool;
        }

        public void Init(int health, float speed, MoveStrategy moveStrategy)
        {
            _health = health;
            _speed = speed;
            _moveStrategy = moveStrategy;
            _isDead = false;
        }

        public void ReUse(Vector3 position)
        {
            transform.position = position;
            _rb.position = position;
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;
        }

        public void ApplyDamage(int damage)
        {
            if (_isDead)
            {
                return;
            }

            _health -= damage;

            if (_health > 0)
            {
                OnDamaged(damage);
                return;
            }

            Kill();
        }

        public void Kill()
        {
            if (_isDead)
            {
                return;
            }

            _health = 0;
            _isDead = true;

            PreDead();
            OnDead();

            Died?.Invoke(this);
            
            _pool.Release(this);

        }

        private void FixedUpdate()
        {
            Move();
        }

        private void Move()
        {
            Vector2 direction = _moveStrategy.MoveVelocity(_rb.position);
            _rb.linearVelocity = direction * _speed;
        }

        protected virtual void OnDamaged(int damage)
        {
        }

        protected virtual void PreDead()
        {
        }

        protected virtual void OnDead()
        {
        }
    }
}
