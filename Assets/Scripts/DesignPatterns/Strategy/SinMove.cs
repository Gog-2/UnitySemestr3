using UnityEngine;

namespace DesignPatterns
{
    public class SinMove : MoveStrategy
    {
        public override Vector2 MoveVelocity(Vector3 position)
        {
            return new Vector2(-1f, Mathf.Sin(position.x));
        }
    }
}
