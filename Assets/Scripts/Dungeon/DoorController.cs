using UnityEngine;

namespace SoraTheProtector.Dungeon
{




    public class DoorController : MonoBehaviour
    {
        [Header("Door State")]
        [SerializeField] private bool isOpen = false;
        [SerializeField] private bool isLocked = false; // Changed: doors start unlocked by default
        [SerializeField] private bool requiresBossKey = false; // Nova funcionalidade: porta do boss
        
        [Header("Visual Components")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Sprite lockedSprite; // Sprite quando está trancada
        [SerializeField] private BoxCollider2D doorCollider;
        [SerializeField] private ParticleSystem unlockParticles; // Efeito ao destrancar
        
        [Header("Animation")]
        [SerializeField] private bool animateOpening = true;
        [SerializeField] private float openAnimationDuration = 0.3f;
        
        [Header("Interaction")]
        [SerializeField] private float interactionRange = 1.5f;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private UI.InteractionPrompt interactionPrompt; // Prompt de interação
        
        private bool isAnimating = false;
        private bool playerNearby = false;
        
        private void Start()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (doorCollider == null)
                doorCollider = GetComponent<BoxCollider2D>();
            
            UpdateVisual();
        }
        
        private void Update()
        {

            if (requiresBossKey && isLocked)
            {
                CheckBossKeyInteraction();
            }
            else
            {

                CheckPlayerProximity();
            }
        }
        



        private void CheckPlayerProximity()
        {
            if (isLocked || isOpen) return;
            

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange);
            
            if (hits.Length > 0)
            {
                foreach (var hit in hits)
                {
                    int hitLayerBit = 1 << hit.gameObject.layer;
                    bool isPlayerLayer = (playerLayer.value & hitLayerBit) != 0;
                    
                    if (isPlayerLayer)
                    {
                        OpenDoor();
                        return;
                    }
                }
            }
        }
        



        private void CheckBossKeyInteraction()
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
            

            if (playerNearby && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)))
            {

                if (Input.GetMouseButtonDown(0))
                {
                    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Collider2D hit = Physics2D.OverlapPoint(mousePos);
                    
                    if (hit != null && hit.gameObject == gameObject)
                    {
                        TryUnlockWithKey();
                    }
                }
                else // Tecla E - tenta destrancar direto
                {
                    TryUnlockWithKey();
                }
            }
        }
        



        private void TryUnlockWithKey()
        {
            if (!requiresBossKey || !isLocked) return;
            

            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var playerController = player.GetComponent<Controllers.PlayerController>();
                if (playerController != null && playerController.HasBossKey())
                {

                    UnlockDoorWithKey(playerController);
                }
                else
                {



                }
            }
        }
        



        private void UnlockDoorWithKey(Controllers.PlayerController playerController)
        {

            playerController.RemoveBossKey();
            

            isLocked = false;
            

            HideInteractionPrompt();
            playerNearby = false;
            

            if (unlockParticles != null)
            {
                unlockParticles.Play();
            }
            

            Managers.AudioManager.Instance?.PlayCrateOpen(); // Temporário
            

            UpdateVisual();
            

        }
        



        private void ShowInteractionPrompt()
        {
            if (interactionPrompt == null) return;
            

            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var playerController = player.GetComponent<Controllers.PlayerController>();
                if (playerController != null)
                {
                    string message = playerController.HasBossKey() 
                        ? "Clique para usar a chave" 
                        : "Precisa de uma chave";
                    interactionPrompt.Show(transform, message);
                }
            }
        }
        



        private void HideInteractionPrompt()
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.Hide();
            }
        }
        



        public void OpenDoor()
        {
            if (isOpen || isLocked || isAnimating) return;
            
            isOpen = true;
            

            if (doorCollider != null)
            {
                doorCollider.enabled = false;
            }
            
            if (animateOpening)
            {
                StartCoroutine(AnimateOpen());
            }
            else
            {
                UpdateVisual();
            }
            

            Managers.AudioManager.Instance?.PlaySFX(null); // Add door open sound
        }
        



        public void CloseDoor()
        {
            if (!isOpen || isAnimating) return;
            
            isOpen = false;
            

            if (doorCollider != null)
            {
                doorCollider.enabled = true;
            }
            
            UpdateVisual();
            

            Managers.AudioManager.Instance?.PlaySFX(null); // Add door close sound
        }
        



        public void ToggleDoor()
        {
            if (isOpen)
                CloseDoor();
            else
                OpenDoor();
        }
        



        public void LockDoor()
        {
            isLocked = true;
            UpdateVisual();
        }
        



        public void UnlockDoor()
        {
            isLocked = false;
            UpdateVisual();
        }
        



        public void SetRequiresBossKey(bool requires)
        {
            requiresBossKey = requires;
            if (requires)
            {
                isLocked = true;
            }
            UpdateVisual();
        }
        



        private void UpdateVisual()
        {
            if (spriteRenderer != null)
            {

                if (isLocked && requiresBossKey && lockedSprite != null)
                {
                    spriteRenderer.sprite = lockedSprite;
                }
                else
                {
                    spriteRenderer.sprite = isOpen ? openSprite : closedSprite;
                }
            }
            
            if (doorCollider != null)
            {
                doorCollider.enabled = !isOpen;
            }
        }
        



        private System.Collections.IEnumerator AnimateOpen()
        {
            isAnimating = true;
            
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;
            Vector3 targetScale = new Vector3(startScale.x, 0.1f, startScale.z);
            
            while (elapsed < openAnimationDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / openAnimationDuration;
                transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                yield return null;
            }
            
            UpdateVisual();
            transform.localScale = startScale;
            isAnimating = false;
        }
        



        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                OpenDoor();
            }
        }
        

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}
