using UnityEngine;
using System.Collections;
using SoraTheProtector.Data;
using SoraTheProtector.Managers;

namespace SoraTheProtector.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private PlayerStats stats = new PlayerStats();
        
        [Header("Movement")]
        [SerializeField] private float currentMoveSpeed = 5f;
        
        [Header("Combat")]
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private float attackCooldown = 0.5f;
        
        [Header("Damage Effects")]
        [SerializeField] private Color damageFlashColor = Color.red;
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private int flashCount = 3;
        [SerializeField] private float knockbackForce = 8f;
        [SerializeField] private float knockbackDuration = 0.3f;
        [SerializeField] private float damageCameraShakeIntensity = 0.1f;
        [SerializeField] private float damageCameraShakeDuration = 0.15f;
        
        [Header("Weapon")]
        [SerializeField] private WeaponData currentWeapon;
        private GameObject currentWeaponInstance;
        private Collider2D weaponCollider;
        private Animator weaponAnimator;
        private Vector2 lastMoveDirection = Vector2.right;
        
        [Header("Inventory")]
        private bool hasBossKey = false;
        
        [Header("References")]
        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private Color originalColor;
        private Vector2 moveInput;
        private bool canAttack = true;
        private float lastAttackTime;
        private bool isKnockedBack = false;
        
        private int moveXHash;
        private int moveYHash;
        private int isMovingHash;
        
        public System.Action<PlayerStats> OnStatsChanged;
        public System.Action<WeaponData> OnWeaponChanged;
        public System.Action OnPlayerDeath;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            moveXHash = Animator.StringToHash("MoveX");
            moveYHash = Animator.StringToHash("MoveY");
            isMovingHash = Animator.StringToHash("IsMoving");
            
            stats.currentHealth = stats.maxHealth;
            stats.currentMana = stats.maxMana;
            currentMoveSpeed = stats.baseMovementSpeed;
            
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }
        
        private void Start()
        {
            UpdateStatsUI();
            UpdateHealthUI();
        }
        
        private void Update()
        {
            RegenerateMana();
            
            #if UNITY_EDITOR || UNITY_STANDALONE
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            
            moveInput = new Vector2(horizontal, vertical).normalized;
            #endif
            
            if (!canAttack && Time.time >= lastAttackTime + GetCurrentAttackCooldown())
            {
                canAttack = true;
            }
            
            #if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.Space))
            {
                PerformAttack();
            }
            #endif
        }
        
        private void FixedUpdate()
        {
            if (isKnockedBack)
            {
                return;
            }
            
            if (moveInput != Vector2.zero)
            {
                rb.linearVelocity = moveInput * currentMoveSpeed;
                
                lastMoveDirection = moveInput;
                
                if (animator != null)
                {
                    animator.SetFloat(moveXHash, moveInput.x);
                    animator.SetFloat(moveYHash, moveInput.y);
                    animator.SetBool(isMovingHash, true);
                }
                
                UpdateWeaponPosition();
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (animator != null)
                {
                    animator.SetBool(isMovingHash, false);
                }
            }
        }
        
        public void SetMoveInput(Vector2 input)
        {
            moveInput = input.normalized;
        }
        
        public void PerformAttack()
        {
            if (!canAttack || weaponCollider == null) return;
            
            canAttack = false;
            lastAttackTime = Time.time;
            
            if (weaponAnimator != null)
            {
                weaponAnimator.SetTrigger("Attack");
            }
            
            AudioManager.Instance?.PlayAttack();
            
            StartCoroutine(ActivateWeaponHitbox());
        }
        
        private System.Collections.IEnumerator ActivateWeaponHitbox()
        {
            var spriteRenderer = currentWeaponInstance?.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }
            
            yield return new WaitForSeconds(0.1f);
            
            weaponCollider.enabled = true;
            
            Collider2D[] hits = new Collider2D[10];
            ContactFilter2D filter = new ContactFilter2D 
            { 
                layerMask = enemyLayer, 
                useTriggers = false 
            };
            
            int hitCount = weaponCollider.Overlap(filter, hits);
            
            float damage = CalculateDamage();
            

            float knockbackForce = currentWeapon != null ? currentWeapon.knockbackForce : 0f;
            float knockbackDuration = currentWeapon != null ? currentWeapon.knockbackDuration : 0f;
            

            
            for (int i = 0; i < hitCount; i++)
            {
                var enemy = hits[i].GetComponent<Enemies.Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, knockbackForce, knockbackDuration);

                }
            }
            
            yield return new WaitForSeconds(0.1f);
            weaponCollider.enabled = false;
            
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = false;
            }
        }
        
        public void EquipWeapon(WeaponData newWeapon)
        {
            if (currentWeapon != null)
            {
                DropCurrentWeapon();
            }
            
            if (currentWeaponInstance != null)
            {
                Destroy(currentWeaponInstance);
            }
            
            currentWeapon = newWeapon;
            
            if (currentWeapon != null && currentWeapon.weaponPrefab != null)
            {
                currentWeaponInstance = Instantiate(currentWeapon.weaponPrefab, transform);
                currentWeaponInstance.transform.localPosition = Vector3.zero;
                
                weaponCollider = currentWeaponInstance.GetComponent<Collider2D>();
                weaponAnimator = currentWeaponInstance.GetComponent<Animator>();
                
                if (weaponCollider != null)
                {
                    weaponCollider.enabled = false;
                    weaponCollider.isTrigger = true;
                }
                
                var spriteRenderer = currentWeaponInstance.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = false;
                }
                
                UpdateWeaponPosition();
            }
            
            stats.ResetToBase();
            if (currentWeapon != null)
            {
                stats.ApplyWeaponBonuses(currentWeapon);
            }
            
            UpdateMoveSpeed();
            
            OnWeaponChanged?.Invoke(currentWeapon);
            UpdateStatsUI();
            
            if (newWeapon != null)
            {
                UIManager.Instance?.ShowWeaponPickupNotification(newWeapon);
                AudioManager.Instance?.PlayWeaponPickup();
            }
        }
        
        private void DropCurrentWeapon()
        {
            if (currentWeapon == null) return;
        }
        
        public void TakeDamage(int damage)
        {
            bool isDead = stats.TakeDamage(damage);
            
            UpdateHealthUI();
            AudioManager.Instance?.PlayPlayerHit();
            

            ApplyDamageEffects();
            
            if (isDead)
            {
                Die();
            }
        }
        
        public void TakeDamage(int damage, Vector2 damageSourcePosition)
        {
            bool isDead = stats.TakeDamage(damage);
            
            UpdateHealthUI();
            AudioManager.Instance?.PlayPlayerHit();
            

            ApplyDamageEffects(damageSourcePosition);
            
            if (isDead)
            {
                Die();
            }
        }
        
        private void ApplyDamageEffects(Vector2? damageSourcePosition = null)
        {

            StartCoroutine(FlashDamage());
            

            var cameraShake = UnityEngine.Camera.main?.GetComponent<CameraEffects.CameraShake>();
            if (cameraShake != null)
            {
                cameraShake.Shake(damageCameraShakeIntensity, damageCameraShakeDuration);
            }
            

            var vignette = FindFirstObjectByType<UI.DamageVignette>();
            if (vignette != null)
            {
                vignette.ShowDamageFlash();
            }
            

            if (damageSourcePosition.HasValue)
            {
                Vector2 knockbackDirection = (transform.position - (Vector3)damageSourcePosition.Value).normalized;
                StartCoroutine(ApplyKnockback(knockbackDirection));
            }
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
        
        private IEnumerator ApplyKnockback(Vector2 direction)
        {
            isKnockedBack = true;
            
            rb.linearVelocity = direction * knockbackForce;
            
            yield return new WaitForSeconds(knockbackDuration);
            
            rb.linearVelocity = Vector2.zero;
            isKnockedBack = false;
        }
        
        public void Heal(int amount)
        {
            stats.Heal(amount);
            UpdateHealthUI();
        }
        
        private void Die()
        {
            AudioManager.Instance?.PlayPlayerDeath();
            
            enabled = false;
            rb.linearVelocity = Vector2.zero;
            
            OnPlayerDeath?.Invoke();
            GameManager.Instance?.PlayerDied();
        }
        
        private void UpdateMoveSpeed()
        {
            float agilityBonus = stats.agility * 0.05f;
            currentMoveSpeed = stats.baseMovementSpeed + agilityBonus;
        }
        
        private void UpdateWeaponPosition()
        {
            if (currentWeaponInstance == null) return;
            
            float distance = 0.1f;
            Vector3 weaponPosition = lastMoveDirection * distance;
            currentWeaponInstance.transform.localPosition = weaponPosition;
            
            float angle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
            currentWeaponInstance.transform.localRotation = Quaternion.Euler(0, 0, angle);
        }
        
        private float CalculateDamage()
        {
            float baseDamage = currentWeapon != null ? currentWeapon.baseDamage : 5f;
            
            float strengthMultiplier = 1f + (stats.strength * 0.01f);
            
            return baseDamage * strengthMultiplier;
        }
        
        private float GetCurrentAttackCooldown()
        {
            if (currentWeapon != null)
            {
                return attackCooldown / currentWeapon.attackSpeed;
            }
            return attackCooldown;
        }
        
        private void UpdateStatsUI()
        {
            OnStatsChanged?.Invoke(stats);
            UIManager.Instance?.UpdateStatsPanel(stats, currentWeapon);
        }
        
        private void UpdateHealthUI()
        {
            UIManager.Instance?.UpdateHealthBar(stats.currentHealth, stats.maxHealth);
        }
        
        public PlayerStats GetStats() => stats;
        
        public WeaponData GetCurrentWeapon() => currentWeapon;
        
        public float GetCurrentHealth() => stats.currentHealth;
        
        public float GetMaxHealth() => stats.maxHealth;
        
        public float GetCurrentMana() => stats.currentMana;
        
        public float GetMaxMana() => stats.maxMana;
        
        private void RegenerateMana()
        {
            if (stats.currentMana < stats.maxMana)
            {
                stats.currentMana = Mathf.Min(stats.currentMana + stats.manaRegenRate * Time.deltaTime, stats.maxMana);
            }
        }
        
        public bool UseMana(float amount)
        {
            if (stats.currentMana >= amount)
            {
                stats.currentMana -= amount;
                return true;
            }
            return false;
        }
        
        public void RestoreMana(float amount)
        {
            stats.currentMana = Mathf.Min(stats.currentMana + amount, stats.maxMana);
        }
        

        



        public void AddBossKey()
        {
            hasBossKey = true;

        }
        



        public void RemoveBossKey()
        {
            hasBossKey = false;

        }
        



        public bool HasBossKey()
        {
            return hasBossKey;
        }
        
        private void OnDrawGizmosSelected()
        {
            if (weaponCollider == null) return;
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}
