using UnityEngine;
using System.Collections;

namespace SoraTheProtector.Dungeon
{





    public class PortalHandler : MonoBehaviour
    {
        [Header("Visual Settings")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private float floatAmplitude = 0.3f;
        [SerializeField] private float floatSpeed = 2f;
        [SerializeField] private float rotationSpeed = 30f;
        
        [Header("Glow Effect")]
        [SerializeField] private float glowPulseSpeed = 1f;
        [SerializeField] private Color portalGlowColor = new Color(0.5f, 0f, 1f, 1f); // Roxo
        
        [Header("Spawn Animation")]
        [SerializeField] private float spawnJumpHeight = 2f;
        [SerializeField] private float spawnJumpDuration = 0.8f;
        
        [Header("Particles")]
        [SerializeField] private ParticleSystem spawnParticles;
        [SerializeField] private ParticleSystem idleParticles;
        [SerializeField] private ParticleSystem enterParticles;
        
        [Header("Interaction")]
        [SerializeField] private float interactionRange = 2f;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private UI.InteractionPrompt interactionPrompt;
        
        private Vector3 startPosition;
        private Vector3 targetPosition;
        private float timeOffset;
        private bool playerNearby = false;
        private bool isSpawning = false;
        private bool hasBeenUsed = false;
        
        private void Start()
        {
            startPosition = transform.position;
            targetPosition = startPosition;
            timeOffset = Random.Range(0f, 100f);
            
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            

            if (spriteRenderer != null)
            {
                spriteRenderer.sortingLayerName = "Items";
                spriteRenderer.sortingOrder = CalculateSortingOrder(transform.position);
            }
        }
        



        public void PlaySpawnAnimation(Vector3 targetPos)
        {
            startPosition = transform.position;
            targetPosition = targetPos;
            isSpawning = true;
            
            if (spawnParticles != null)
                spawnParticles.Play();
            
            StartCoroutine(SpawnJumpAnimation());
        }
        
        private IEnumerator SpawnJumpAnimation()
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
            

            if (idleParticles != null)
                idleParticles.Play();
        }
        
        private void Update()
        {
            if (isSpawning || hasBeenUsed) return;
            

            float newY = startPosition.y + Mathf.Sin((Time.time + timeOffset) * floatSpeed) * floatAmplitude;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
            

            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
            

            if (spriteRenderer != null)
            {
                float glowIntensity = (Mathf.Sin(Time.time * glowPulseSpeed) + 1f) / 2f;
                Color glowColor = Color.Lerp(Color.white, portalGlowColor, glowIntensity);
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
                        UsePortal();
                    }
                }
                else // Tecla E - usa direto
                {
                    UsePortal();
                }
            }
        }
        



        private void CheckPlayerProximity()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange);
            
            bool playerFound = false;
            
            foreach (var hit in hits)
            {
                int hitLayerBit = 1 << hit.gameObject.layer;
                bool isPlayerLayer = (playerLayer.value & hitLayerBit) != 0;
                
                if (isPlayerLayer)
                {
                    playerFound = true;
                    break;
                }
            }
            

            if (playerFound && !playerNearby)
            {
                playerNearby = true;
                ShowInteractionPrompt();
            }
            else if (!playerFound && playerNearby)
            {
                playerNearby = false;
                HideInteractionPrompt();
            }
        }
        



        private void UsePortal()
        {
            if (hasBeenUsed) return;
            
            hasBeenUsed = true;
            HideInteractionPrompt();
            

            if (enterParticles != null)
                enterParticles.Play();
            

            var dungeonManager = FindFirstObjectByType<Managers.DungeonManager>();
            if (dungeonManager != null)
            {
                dungeonManager.LoadNextLevel();
            }
            else
            {

            }
        }
        



        private void ShowInteractionPrompt()
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.Show(transform, "Clique para entrar no próximo nível");
            }
        }
        



        private void HideInteractionPrompt()
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.Hide();
            }
        }
        



        private int CalculateSortingOrder(Vector3 finalPosition)
        {
            return Mathf.RoundToInt(-finalPosition.y * 100);
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}
