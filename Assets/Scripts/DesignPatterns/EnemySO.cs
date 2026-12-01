using UnityEngine;

namespace DesignPatterns
{
    public enum MoveType
    {
        Base,
        Sin
    }

    [CreateAssetMenu(menuName = "DesignPatterns/Enemy Data", fileName = "EnemyData")]
    public class EnemySO : ScriptableObject
    {
        [SerializeField] private MoveType _moveType;
        [SerializeField] private int _health = 1;
        [SerializeField] private float _moveSpeed = 2f;

        public int Health
        {
            get { return _health; }
        }

        public float MoveSpeed
        {
            get { return _moveSpeed; }
        }

        public MoveStrategy CreateMoveStrategy()
        {
            if (_moveType == MoveType.Sin)
            {
                return new SinMove();
            }

            return new ClassicMove();
        }
    }
}
