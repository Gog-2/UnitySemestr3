using UnityEngine;

namespace DesignPatterns
{
    public abstract class MoveStrategy : IMover
    {
        public abstract Vector2 MoveVelocity(Vector3 position);
    }
}
