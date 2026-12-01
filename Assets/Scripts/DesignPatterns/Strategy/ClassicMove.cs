using UnityEngine;

namespace DesignPatterns
{
    public class ClassicMove : MoveStrategy
    {
        private static readonly Vector2 Direction = new Vector2(-1f, 0f);

        public override Vector2 MoveVelocity(Vector3 position)
        {
            return Direction;
        }
    }
}
