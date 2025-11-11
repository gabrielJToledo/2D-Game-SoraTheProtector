using UnityEngine;

namespace SoraTheProtector.Enemies
{




    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class BossEnemy : Enemy
    {
        [Header("Boss Settings")]
        [SerializeField] private string bossName = "Boss";
        [SerializeField] private float healthMultiplier = 3f;
        [SerializeField] private float damageMultiplier = 1.5f;
        
        private bool hasSpawnedPortal = false;
        



        public override void TakeDamage(float damageAmount, float weaponKnockbackForce = 0f, float weaponKnockbackDuration = 0f)
        {

            

            base.TakeDamage(damageAmount, weaponKnockbackForce, weaponKnockbackDuration);
            

            

            if (health <= 0 && !hasSpawnedPortal)
            {
                hasSpawnedPortal = true;
                

                

                var dungeonManager = FindFirstObjectByType<Managers.DungeonManager>();
                if (dungeonManager != null)
                {
                    dungeonManager.OnBossDefeated(transform.position);
                }
                else
                {

                }
            }
        }
    }
}
