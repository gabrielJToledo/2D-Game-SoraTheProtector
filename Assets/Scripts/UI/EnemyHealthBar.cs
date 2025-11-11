using UnityEngine;
using UnityEngine.UI;

namespace SoraTheProtector.UI
{



    public class EnemyHealthBar : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Image fillImage;
        [SerializeField] private Image backgroundImage;
        
        [Header("Settings")]
        [SerializeField] private Vector3 offset = new Vector3(0, 1.2f, 0);
        [SerializeField] private bool hideWhenFull = true;
        [SerializeField] private bool hideWhenDead = true;
        
        [Header("Colors")]
        [SerializeField] private Color highHealthColor = Color.green;
        [SerializeField] private Color mediumHealthColor = Color.yellow;
        [SerializeField] private Color lowHealthColor = Color.red;
        [SerializeField] private float mediumHealthThreshold = 0.5f;
        [SerializeField] private float lowHealthThreshold = 0.25f;
        
        private Transform targetTransform;
        private Canvas canvas;
        private CanvasGroup canvasGroup;
        private float maxHealth;
        private float currentHealth;
        private bool isSetup = false;
        
        private void Awake()
        {
            canvas = GetComponent<Canvas>();
            canvasGroup = GetComponent<CanvasGroup>();
            
            if (canvas != null)
            {
                canvas.worldCamera = Camera.main;
            }
            
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
        



        public void Setup(Transform target, float maxHP)
        {
            if (isSetup) return;
            isSetup = true;
            
            targetTransform = target;
            maxHealth = maxHP;
            currentHealth = maxHP;
            
            UpdateHealthBar();
            
            if (hideWhenFull)
            {
                canvasGroup.alpha = 0f;
            }
        }
        



        public void UpdateHealth(float newHealth)
        {
            currentHealth = Mathf.Clamp(newHealth, 0f, maxHealth);
            UpdateHealthBar();
        }
        
        private void UpdateHealthBar()
        {
            if (fillImage == null) return;
            
            float healthPercent = maxHealth > 0 ? currentHealth / maxHealth : 0f;
            

            RectTransform fillRect = fillImage.GetComponent<RectTransform>();
            if (fillRect != null)
            {
                fillRect.localScale = new Vector3(healthPercent, 1f, 1f);
            }
            
            if (healthPercent > mediumHealthThreshold)
            {
                fillImage.color = highHealthColor;
            }
            else if (healthPercent > lowHealthThreshold)
            {
                fillImage.color = mediumHealthColor;
            }
            else
            {
                fillImage.color = lowHealthColor;
            }
            
            if (hideWhenFull && healthPercent >= 1f)
            {
                canvasGroup.alpha = 0f;
            }
            else if (hideWhenDead && healthPercent <= 0f)
            {
                canvasGroup.alpha = 0f;
            }
            else
            {
                canvasGroup.alpha = 1f;
            }
        }
        
        private void LateUpdate()
        {
            if (targetTransform != null)
            {
                transform.position = targetTransform.position + offset;
                
                if (canvas != null && canvas.worldCamera != null)
                {
                    transform.rotation = canvas.worldCamera.transform.rotation;
                }
            }
        }
        



        public void DestroyBar()
        {
            Destroy(gameObject);
        }
    }
}
