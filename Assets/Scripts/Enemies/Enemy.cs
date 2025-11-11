using UnityEngine;
using System.Collections;
using SoraTheProtector.UI;

namespace SoraTheProtector.Enemies
{



    public enum EnemyType
    {
        Melee,   // Corre direto pro player, ataque corpo a corpo
        Ranged,  // Mantém distância, atira projéteis
        Fast,    // Rápido, movimento zigzag
        Tank     // Lento, muito HP, empurra player
    }
    
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class Enemy : MonoBehaviour
    {
        [Header("Enemy Type")]
        [SerializeField] private EnemyType enemyType = EnemyType.Melee;
        
        [Header("Stats")]
        [SerializeField] protected float health = 50f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float damage = 10f;
        
        [Header("Attack Settings")]
        [SerializeField] private float attackCooldown = 1f;
        private float lastAttackTime;
        
        [Header("Detection")]
        [SerializeField] private float detectionRange = 10f;
        
        [Header("Ranged Enemy Settings (Only for Ranged type)")]
        [SerializeField] private float preferredDistance = 5f; // Distância ideal do player
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float shootCooldown = 2f;
        private float lastShootTime;
        
        [Header("Fast Enemy Settings (Only for Fast type)")]
        [SerializeField] private float zigzagAmplitude = 2f; // Amplitude do zigzag
        [SerializeField] private float zigzagFrequency = 2f; // Frequência do zigzag
        private float zigzagTime = 0f;
        
        [Header("Flee Settings")]
        [SerializeField] private float fleeHealthPercentage = 0.2f; // Foge quando HP < 20%
        [SerializeField] private float fleeSpeedMultiplier = 1.3f; // Velocidade ao fugir
        private bool isFleeing = false;
        
        [Header("Anti-Stacking")]
        [SerializeField] private float separationRadius = 1f; // Raio para detectar outros inimigos
        [SerializeField] private float separationForce = 2f; // Força para se afastar
        
        [Header("Damage Flash")]
        [SerializeField] private Color damageFlashColor = Color.red;
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private int flashCount = 2;
        
        [Header("UI")]
        [SerializeField] private GameObject healthBarPrefab;
        [SerializeField] private GameObject damagePopupPrefab;
        [SerializeField] private Vector3 damagePopupOffset = new Vector3(0, 1f, 0);
        
        private Transform playerTransform;
        private Rigidbody2D rb;
        private Vector2 moveDirection;
        private bool isChasing = false;
        private EnemyHealthBar healthBar;
        private float maxHealth;
        private bool isInitialized = false;
        private bool isKnockedBack = false;
        private SpriteRenderer spriteRenderer;
        private Color originalColor;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            
            maxHealth = health;
            
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }
        
        private void Start()
        {
            if (isInitialized) return;
            isInitialized = true;
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            
            if (healthBarPrefab != null)
            {
                GameObject healthBarObj = Instantiate(healthBarPrefab);
                healthBar = healthBarObj.GetComponent<EnemyHealthBar>();
                if (healthBar != null)
                {
                    healthBar.Setup(transform, maxHealth);
                }
                else
                {
                    Destroy(healthBarObj);
                }
            }
        }
        
        private void Update()
        {
            if (playerTransform == null) return;
            
            float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
            

            CheckFleeState();
            

            if (distanceToPlayer <= detectionRange)
            {
                isChasing = true;
                

                switch (enemyType)
                {
                    case EnemyType.Melee:
                        UpdateMeleeBehavior(distanceToPlayer);
                        break;
                    
                    case EnemyType.Ranged:
                        UpdateRangedBehavior(distanceToPlayer);
                        break;
                    
                    case EnemyType.Fast:
                        UpdateFastBehavior(distanceToPlayer);
                        break;
                    
                    case EnemyType.Tank:
                        UpdateTankBehavior(distanceToPlayer);
                        break;
                }
            }
            else
            {
                isChasing = false;
                moveDirection = Vector2.zero;
            }
        }
        
        private void FixedUpdate()
        {
            if (isKnockedBack)
            {
                return;
            }
            

            Vector2 separation = CalculateSeparation();
            
            if (isChasing)
            {

                float currentSpeed = isFleeing ? moveSpeed * fleeSpeedMultiplier : moveSpeed;
                rb.linearVelocity = (moveDirection * currentSpeed) + (separation * separationForce);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
        



        private void CheckFleeState()
        {
            float healthPercent = health / maxHealth;
            isFleeing = healthPercent <= fleeHealthPercentage;
        }
        



        private void UpdateMeleeBehavior(float distanceToPlayer)
        {
            if (isFleeing)
            {

                Vector2 direction = (transform.position - playerTransform.position).normalized;
                moveDirection = direction;
            }
            else
            {

                Vector2 direction = (playerTransform.position - transform.position).normalized;
                moveDirection = direction;
            }
        }
        



        private void UpdateRangedBehavior(float distanceToPlayer)
        {
            if (isFleeing)
            {

                Vector2 direction = (transform.position - playerTransform.position).normalized;
                moveDirection = direction;
                return;
            }
            
            Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
            

            if (distanceToPlayer > preferredDistance + 1f)
            {
                moveDirection = directionToPlayer;
            }

            else if (distanceToPlayer < preferredDistance - 1f)
            {
                moveDirection = -directionToPlayer;
            }

            else
            {
                moveDirection = Vector2.zero;
                TryShoot();
            }
        }
        



        private void UpdateFastBehavior(float distanceToPlayer)
        {
            if (isFleeing)
            {
                Vector2 direction = (transform.position - playerTransform.position).normalized;
                moveDirection = direction;
                return;
            }
            

            Vector2 baseDirection = (playerTransform.position - transform.position).normalized;
            

            zigzagTime += Time.deltaTime * zigzagFrequency;
            float zigzagOffset = Mathf.Sin(zigzagTime) * zigzagAmplitude;
            Vector2 perpendicular = new Vector2(-baseDirection.y, baseDirection.x);
            
            moveDirection = (baseDirection + perpendicular * zigzagOffset).normalized;
        }
        



        private void UpdateTankBehavior(float distanceToPlayer)
        {

            Vector2 direction = (playerTransform.position - transform.position).normalized;
            moveDirection = direction;
        }
        



        private void TryShoot()
        {
            if (projectilePrefab == null) return;
            if (Time.time < lastShootTime + shootCooldown) return;
            
            lastShootTime = Time.time;
            

            Vector2 direction = (playerTransform.position - transform.position).normalized;
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            

            Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
            if (projRb != null)
            {
                projRb.linearVelocity = direction * 5f; // Velocidade do projétil
            }
        }
        



        private Vector2 CalculateSeparation()
        {
            Vector2 separationForceVector = Vector2.zero;
            

            Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(transform.position, separationRadius);
            
            int count = 0;
            foreach (Collider2D col in nearbyEnemies)
            {

                if (col.gameObject == gameObject) continue;
                

                Enemy otherEnemy = col.GetComponent<Enemy>();
                if (otherEnemy != null)
                {

                    Vector2 awayFromOther = (transform.position - col.transform.position).normalized;
                    float distance = Vector2.Distance(transform.position, col.transform.position);
                    

                    float strength = 1f - (distance / separationRadius);
                    separationForceVector += awayFromOther * strength;
                    count++;
                }
            }
            
            if (count > 0)
            {
                separationForceVector /= count;
            }
            
            return separationForceVector;
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    AttackPlayer(collision.gameObject);
                    lastAttackTime = Time.time;
                }
            }
        }
        
        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    AttackPlayer(collision.gameObject);
                    lastAttackTime = Time.time;
                }
            }
        }
        
        private void AttackPlayer(GameObject player)
        {
            var playerController = player.GetComponent<Controllers.PlayerController>();
            if (playerController != null)
            {

                playerController.TakeDamage((int)damage, transform.position);
            }
        }
        
        public virtual void TakeDamage(float damageAmount, float weaponKnockbackForce = 0f, float weaponKnockbackDuration = 0f)
        {
            health -= damageAmount;
            
            if (healthBar != null)
            {
                healthBar.UpdateHealth(health);
            }
            
            if (damagePopupPrefab != null)
            {
                Vector3 popupPosition = transform.position + damagePopupOffset;
                GameObject popupObj = Instantiate(damagePopupPrefab, popupPosition, Quaternion.identity);
                DamagePopup popup = popupObj.GetComponent<DamagePopup>();
                if (popup != null)
                {
                    popup.Setup(damageAmount, popupPosition);
                }
                else
                {
                    Destroy(popupObj);
                }
            }
            
           
            if (weaponKnockbackForce > 0f && playerTransform != null)
            {
                Vector2 knockbackDirection = (transform.position - playerTransform.position).normalized;
                StartCoroutine(ApplyKnockback(knockbackDirection, weaponKnockbackForce, weaponKnockbackDuration));
            }
            
           
            StartCoroutine(FlashDamage());
            
            if (health <= 0)
            {
                Die();
            }
        }
        
        private void Die()
        {
            if (healthBar != null)
            {
                healthBar.DestroyBar();
            }
            
            var playerHUD = FindFirstObjectByType<PlayerHUD>();
            if (playerHUD != null)
            {
                playerHUD.AddKill();
            }
            
            Destroy(gameObject);
        }
        
        private IEnumerator ApplyKnockback(Vector2 direction, float force, float duration)
        {
            isKnockedBack = true;
            
            rb.linearVelocity = direction * force;
            
            yield return new WaitForSeconds(duration);
            
            rb.linearVelocity = Vector2.zero;
            isKnockedBack = false;
        }
        
        private IEnumerator FlashDamage()
        {
            if (spriteRenderer == null) yield break;
            
            for (int i = 0; i < flashCount; i++)
            {
                spriteRenderer.color = damageFlashColor;
                yield return new WaitForSeconds(flashDuration);
                
                spriteRenderer.color = originalColor;
                yield return new WaitForSeconds(flashDuration);
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
