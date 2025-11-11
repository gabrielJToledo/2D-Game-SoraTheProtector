using UnityEngine;
using SoraTheProtector.Data;
using SoraTheProtector.UI;

namespace SoraTheProtector.Items
{
    public class Crate : MonoBehaviour
    {
        [Header("State")]
        [SerializeField] private bool isOpened = false;
        
        [Header("Visual Components")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private Sprite openedSprite;
        [SerializeField] private ParticleSystem openParticles;
        
        [Header("Loot Settings")]
        [SerializeField] private WeaponData[] possibleWeapons;
        [SerializeField] private GameObject weaponPickupPrefab;
        
        [Header("Boss Key Settings")]
        [SerializeField] private bool containsBossKey = false;
        [SerializeField] private GameObject bossKeyPrefab;
        
        [Header("Rarity Weights (0-100)")]
        [SerializeField] [Range(0, 100)] private float commonChance = 50f;
        [SerializeField] [Range(0, 100)] private float rareChance = 30f;
        [SerializeField] [Range(0, 100)] private float epicChance = 15f;
        [SerializeField] [Range(0, 100)] private float legendaryChance = 5f;
        
        [Header("Interaction")]
        [SerializeField] private float interactionRange = 2f;
        [SerializeField] private InteractionPrompt interactionPrompt;
        
        [Header("Animation")]
        [SerializeField] private bool animateOpening = true;
        [SerializeField] private float shakeDuration = 0.3f;
        [SerializeField] private float shakeIntensity = 0.1f;
        
        private Vector3 originalPosition;
        private bool playerNearby = false;
        
        private void Start()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            
            originalPosition = transform.position;
            UpdateVisual();
        }
        
        private void Update()
        {
            if (!isOpened)
            {
                CheckPlayerProximity();
                

                if (playerNearby && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)))
                {

                    if (Input.GetMouseButtonDown(0))
                    {
                        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                        Collider2D hit = Physics2D.OverlapPoint(mousePos);
                        
                        if (hit != null && hit.gameObject == gameObject)
                        {
                            OpenCrate();
                        }
                    }
                    else // Tecla E - abre direto
                    {
                        OpenCrate();
                    }
                }
            }
        }
        
        private void CheckPlayerProximity()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange);
            
            bool playerFound = false;
            
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    playerFound = true;
                    break;
                }
            }
            
            bool shouldShowPrompt = playerFound && !isOpened && HasLoot();
            
            if (shouldShowPrompt && !playerNearby)
            {
                playerNearby = true;
                if (interactionPrompt != null)
                {
                    interactionPrompt.Show(transform, "Clique");
                }
            }
            else if ((!shouldShowPrompt || isOpened) && playerNearby)
            {
                playerNearby = false;
                if (interactionPrompt != null)
                {
                    interactionPrompt.Hide();
                }
            }
        }
        



        private bool HasLoot()
        {
            return containsBossKey || (possibleWeapons != null && possibleWeapons.Length > 0);
        }
        



        public void OpenCrate()
        {
            if (isOpened) return;
            
            isOpened = true;
            

            if (interactionPrompt != null)
            {
                interactionPrompt.Hide();
            }
            playerNearby = false;
            

            if (animateOpening)
            {
                StartCoroutine(AnimateOpen());
            }
            else
            {
                SpawnLoot();
            }
            

            Managers.AudioManager.Instance?.PlayCrateOpen();
            

            if (openParticles != null)
            {
                openParticles.Play();
            }
            
            UpdateVisual();
        }
        



        private void SpawnLoot()
        {

            if (containsBossKey && bossKeyPrefab != null)
            {
                Vector3 spawnPos = FindValidSpawnPosition();
                GameObject keyObject = Instantiate(bossKeyPrefab, transform.position, Quaternion.identity);
                

                var bossKey = keyObject.GetComponent<BossKey>();
                if (bossKey != null)
                {
                    bossKey.PlaySpawnAnimation(spawnPos);
                }
                
                return;
            }
            
            if (weaponPickupPrefab == null)
            {
                return;
            }
            
            WeaponRarity rarity = RollWeaponRarity();
            
            WeaponData weaponToSpawn = GetRandomWeaponOfRarity(rarity);
            
            if (weaponToSpawn != null)
            {
                Vector3 spawnPos = FindValidSpawnPosition();
                
                GameObject pickup = Instantiate(weaponPickupPrefab, transform.position, Quaternion.identity);
                
                var weaponPickup = pickup.GetComponent<WeaponPickup>();
                if (weaponPickup != null)
                {
                    weaponPickup.SetWeaponData(weaponToSpawn);
                    weaponPickup.PlaySpawnAnimation(spawnPos);
                }
            }
        }
        



        private Vector3 FindValidSpawnPosition()
        {
            int maxAttempts = 20;
            float maxDistance = 2.0f;
            
            for (int i = 0; i < maxAttempts; i++)
            {
                Vector2 randomOffset = Random.insideUnitCircle * maxDistance;
                Vector3 testPos = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0);
                
                Collider2D hit = Physics2D.OverlapCircle(testPos, 0.2f);
                
                if (hit == null || hit.gameObject == gameObject || hit.CompareTag("Player"))
                {
                    return testPos;
                }
            }
            
            return transform.position + Vector3.right * 0.5f;
        }
        



        private WeaponRarity RollWeaponRarity()
        {
            float total = commonChance + rareChance + epicChance + legendaryChance;
            float roll = Random.Range(0f, total);
            
            if (roll < legendaryChance)
                return WeaponRarity.Legendary;
            else if (roll < legendaryChance + epicChance)
                return WeaponRarity.Epic;
            else if (roll < legendaryChance + epicChance + rareChance)
                return WeaponRarity.Rare;
            else
                return WeaponRarity.Common;
        }
        



        private WeaponData GetRandomWeaponOfRarity(WeaponRarity rarity)
        {
            if (possibleWeapons == null || possibleWeapons.Length == 0)
                return null;
            

            var matchingWeapons = System.Array.FindAll(possibleWeapons, w => w != null && w.rarity == rarity);
            

            if (matchingWeapons.Length == 0)
            {
                matchingWeapons = possibleWeapons;
            }
            
            if (matchingWeapons.Length > 0)
            {
                return matchingWeapons[Random.Range(0, matchingWeapons.Length)];
            }
            
            return null;
        }
        



        private void UpdateVisual()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = isOpened ? openedSprite : closedSprite;
            }
        }
        



        private System.Collections.IEnumerator AnimateOpen()
        {
            float elapsed = 0f;
            
            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                

                Vector3 randomOffset = Random.insideUnitCircle * shakeIntensity;
                transform.position = originalPosition + randomOffset;
                
                yield return null;
            }
            
            transform.position = originalPosition;
            SpawnLoot();
        }
        
        public void SetPossibleWeapons(WeaponData[] weapons)
        {
            possibleWeapons = weapons;
        }
        



        public void SetContainsBossKey(bool contains)
        {
            containsBossKey = contains;
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}
