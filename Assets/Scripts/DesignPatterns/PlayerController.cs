using System.Threading;
using Cysharp.Threading.Tasks;
using DesignPatterns.MVC;
using SpaceInveidors.Bullet;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DesignPatterns
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 3;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _shotCooldown = 0.2f;

        [SerializeField] private Rigidbody2D _rigidbody2D;
        [SerializeField] private float _speed = 5f;

        [SerializeField] private Transform _startPoint;
        [SerializeField] private float _speedBullet = 10f;

        [SerializeField] private PlayerView _view;

        private PlayerModel _model;
        private PlayerShooter _shooter;
        private IBulletProvider _bulletProvider;
        private InputSystem_Actions _actions;
        private CancellationToken _destroyToken;

        private void Awake()
        {
            _actions = new InputSystem_Actions();
            _bulletProvider = BulletService.Instance;

            _model = new PlayerModel(_maxHealth, _damage);
            _model.Dead += HandleDead;

            _destroyToken = this.GetCancellationTokenOnDestroy();

            _shooter = new PlayerShooter(
                _bulletProvider,
                _startPoint,
                _model.Damage,
                _speedBullet,
                _shotCooldown);

            _view.Bind(_model);
        }

        private void FixedUpdate()
        {
            if (_model.IsDead)
            {
                return;
            }

            Move();
        }

        private void Move()
        {
            Vector2 input = _actions.Player.Move.ReadValue<Vector2>();
            _rigidbody2D.linearVelocityY = input.y * _speed;
        }

        private void OnEnable()
        {
            _actions.Enable();
            _actions.Player.Attack.performed += OnShootPerformed;
        }

        private void OnDisable()
        {
            _actions.Player.Attack.performed -= OnShootPerformed;
            _actions.Disable();
        }

        private void OnDestroy()
        {
            _actions.Dispose();
            _model.Dead -= HandleDead;
        }

        private void OnShootPerformed(InputAction.CallbackContext context)
        {
            if (_model.IsDead)
            {
                return;
            }

            _shooter.Shoot(_destroyToken);
        }

        public void ApplyDamage(int damage)
        {
            _model.TakeDamage(damage);
        }

        private void HandleDead()
        {
            _rigidbody2D.linearVelocity = Vector2.zero;
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
