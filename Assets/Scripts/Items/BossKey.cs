using UnityEngine;
using SoraTheProtector.UI;

namespace SoraTheProtector.Items
{




    public class BossKey : MonoBehaviour
    {
        [Header("Visual Components")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private ParticleSystem pickupParticles;
        
        [Header("Interaction")]
        [SerializeField] private float pickupRange = 1.5f;
        [SerializeField] private InteractionPrompt interactionPrompt;
        
        [Header("Animation")]
        [SerializeField] private bool floatAnimation = true;
        [SerializeField] private float floatSpeed = 2f;
        [SerializeField] private float floatAmplitude = 0.3f;
        
        [Header("Spawn Animation")]
        [SerializeField] private float spawnJumpHeight = 1.5f;
        [SerializeField] private float spawnJumpDuration = 0.6f;
        
        [Header("Glow Effect")]
        [SerializeField] private bool enableGlow = true;
        [SerializeField] private float glowPulseSpeed = 1f;
        [SerializeField] private Color keyGlowColor = new Color(1f, 0.84f, 0f); // Dourado
        
        private Vector3 startPosition;
        private Vector3 targetPosition;
        private float timeOffset;
        private bool playerNearby = false;
        private bool isSpawning = false;
        
        private void Start()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            
            timeOffset = Random.Range(0f, 100f);
            

            if (spriteRenderer != null)
            {
                spriteRenderer.color = keyGlowColor;
            }
        }
        



        public void PlaySpawnAnimation(Vector3 targetPos)
        {
            startPosition = transform.position;
            targetPosition = targetPos;
            isSpawning = true;
            
            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = CalculateSortingOrder(targetPos);
            }
            
            StartCoroutine(SpawnJumpAnimation());
        }
        
        private int CalculateSortingOrder(Vector3 finalPosition)
        {
            var crate = FindFirstObjectByType<Crate>();
            if (crate != null)
            {
                var crateSpriteRenderer = crate.GetComponent<SpriteRenderer>();
                if (crateSpriteRenderer != null)
                {
                    if (finalPosition.y < crate.transform.position.y)
                    {
                        return crateSpriteRenderer.sortingOrder + 1;
                    }
                    else
                    {
                        return crateSpriteRenderer.sortingOrder;
                    }
                }
            }
            return 10; // Sorting order padrão para items
        }
        
        private System.Collections.IEnumerator SpawnJumpAnimation()
        {
            float elapsed = 0f;
            
            while (elapsed < spawnJumpDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / spawnJumpDuration;
                
                float x = Mathf.Lerp(startPosition.x, targetPosition.x, t);
                float baseY = Mathf.Lerp(startPosition.y, targetPosition.y, t);
                float arc = Mathf.Sin(t * Mathf.PI) * spawnJumpHeight;
                
                transform.position = new Vector3(x, baseY + arc, startPosition.z);
                
                yield return null;
            }
            
            transform.position = targetPosition;
            startPosition = targetPosition;
            isSpawning = false;
        }
        
        private void Update()
        {

            if (floatAnimation && !isSpawning)
            {
                float newY = startPosition.y + Mathf.Sin((Time.time + timeOffset) * floatSpeed) * floatAmplitude;
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
            

            if (enableGlow && spriteRenderer != null)
            {
                float glow = 0.7f + Mathf.Sin(Time.time * glowPulseSpeed) * 0.3f;
                Color glowColor = keyGlowColor * glow;
                glowColor.a = 1f;
                spriteRenderer.color = glowColor;
            }
            

            CheckPlayerProximity();
            

            if (playerNearby && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)))
            {

                if (Input.GetMouseButtonDown(0))
                {
                    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Collider2D hit = Physics2D.OverlapPoint(mousePos);
                    
                    if (hit != null && hit.gameObject == gameObject)
                    {
                        var player = FindFirstObjectByType<Controllers.PlayerController>();
                        if (player != null)
                        {
                            PickupKey(player);
                        }
                    }
                }
                else // Tecla E - não precisa verificar clique
                {
                    var player = FindFirstObjectByType<Controllers.PlayerController>();
                    if (player != null)
                    {
                        PickupKey(player);
                    }
                }
            }
        }
        



        private void CheckPlayerProximity()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pickupRange);
            
            bool playerFound = false;
            
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    playerFound = true;
                    break;
                }
            }
            
            if (playerFound && !playerNearby)
            {
                playerNearby = true;
                if (interactionPrompt != null)
                {
                    interactionPrompt.Show(transform, "Clique");
                }
            }
            else if (!playerFound && playerNearby)
            {
                playerNearby = false;
                if (interactionPrompt != null)
                {
                    interactionPrompt.Hide();
                }
            }
        }
        



        private void PickupKey(Controllers.PlayerController player)
        {

            player.AddBossKey();
            

            

            if (pickupParticles != null)
            {
                ParticleSystem particles = Instantiate(pickupParticles, transform.position, Quaternion.identity);
                Destroy(particles.gameObject, 2f);
            }
            

            Managers.AudioManager.Instance?.PlayCrateOpen(); // Pode criar um som específico depois
            

            Destroy(gameObject);
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
        }
    }
}
