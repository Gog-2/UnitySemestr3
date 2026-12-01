using UnityEngine;

namespace DesignPatterns
{
    public class EnemyDamageZone : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private int _damagePerEnemy = 1;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            BaseEnemy enemy = other.GetComponent<BaseEnemy>();

            if (enemy == null || !enemy.IsAlive)
            {
                return;
            }

            enemy.Kill();
            
            _player.ApplyDamage(_damagePerEnemy);

        }
    }
}
