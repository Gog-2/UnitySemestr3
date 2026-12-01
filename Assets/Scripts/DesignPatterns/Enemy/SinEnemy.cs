using UnityEngine;

namespace DesignPatterns.Enemy
{
    public class SinEnemy : BaseEnemy
    {
        protected override void OnDamaged(int damage)
        {
            Debug.Log("Enemy damaged: " + damage, this);
        }

        protected override void PreDead()
        {
            Debug.Log("Enemy is dying", this);
        }
    }
}
