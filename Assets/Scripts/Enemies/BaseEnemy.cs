using UnityEngine;

namespace SoraTheProtector.Enemies
{





    [RequireComponent(typeof(Rigidbody2D))]
    public class BaseEnemy : MonoBehaviour
    {
        [Header("Enemy Stats")]
        [SerializeField] protected int maxHealth = 50;
        [SerializeField] protected int currentHealth;
        [SerializeField] protected float moveSpeed = 2f;
        [SerializeField] protected int damage = 10;
        
        [Header("Combat")]
        [SerializeField] protected float attackRange = 1.5f;
        [SerializeField] protected float attackCooldown = 1f;
        [SerializeField] protected LayerMask playerLayer;
        
        [Header("Loot")]
        [SerializeField] protected GameObject lootPrefab;
        [SerializeField] protected float lootDropChance = 0.3f;
        
        [Header("AI Behavior")]
        [SerializeField] protected float detectionRange = 10f;
        [SerializeField] protected bool isAggressive = true;
        
        protected Rigidbody2D rb;
        protected Animator animator;
        protected Transform target;
        protected bool isDead = false;
        protected float lastAttackTime;
        
        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            currentHealth = maxHealth;
        }
        
        protected virtual void Start()
        {
            FindPlayer();
        }
        
        protected virtual void Update()
        {
            if (isDead) return;
            
            if (target != null)
            {
                float distanceToTarget = Vector2.Distance(transform.position, target.position);
                
                if (distanceToTarget <= attackRange)
                {
                    AttackTarget();
                }
                else if (distanceToTarget <= detectionRange && isAggressive)
                {
                    MoveTowardsTarget();
                }
            }
        }
        



        protected virtual void FindPlayer()
        {
            var player = FindObjectOfType<Controllers.PlayerController>();
            if (player != null)
            {
                target = player.transform;
            }
        }
        



        protected virtual void MoveTowardsTarget()
        {
            if (target == null) return;
            
            Vector2 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
            

            if (animator != null)
            {
                animator.SetFloat("MoveX", direction.x);
                animator.SetFloat("MoveY", direction.y);
                animator.SetBool("IsMoving", true);
            }
        }
        



        protected virtual void AttackTarget()
        {
            if (Time.time < lastAttackTime + attackCooldown) return;
            
            lastAttackTime = Time.time;
            rb.linearVelocity = Vector2.zero;
            

            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }
            

            var player = target.GetComponent<Controllers.PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
        



        public virtual void TakeDamage(int damageAmount)
        {
            if (isDead) return;
            
            currentHealth -= damageAmount;
            currentHealth = Mathf.Max(0, currentHealth);
            

            if (animator != null)
            {
                animator.SetTrigger("Hit");
            }
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        



        protected virtual void Die()
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            

            if (animator != null)
            {
                animator.SetTrigger("Death");
            }
            

            if (Random.value <= lootDropChance && lootPrefab != null)
            {
                Instantiate(lootPrefab, transform.position, Quaternion.identity);
            }
            

            Destroy(gameObject, 2f);
        }
        



        public virtual void Heal(int amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }
        



        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
        

        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
