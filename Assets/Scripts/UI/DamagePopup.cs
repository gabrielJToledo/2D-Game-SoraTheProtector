using UnityEngine;
using TMPro;

namespace SoraTheProtector.UI
{



    public class DamagePopup : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private TextMeshProUGUI damageText;
        [SerializeField] private CanvasGroup canvasGroup;
        
        [Header("Animation Settings")]
        [SerializeField] private float floatSpeed = 2f;
        [SerializeField] private float floatDistance = 1.5f;
        [SerializeField] private float fadeDuration = 1f;
        [SerializeField] private AnimationCurve fadeAlphaCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
        [SerializeField] private AnimationCurve moveYCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Header("Random Spread")]
        [SerializeField] private float horizontalSpread = 0.3f;
        
        private Vector3 startPosition;
        private Vector3 targetPosition;
        private float elapsedTime;
        private bool isSetup = false;
        
        private void Awake()
        {
            if (damageText == null)
                damageText = GetComponentInChildren<TextMeshProUGUI>();
            
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
        }
        



        public void Setup(float damageAmount, Vector3 worldPosition)
        {
            if (isSetup) return;
            isSetup = true;
            
            if (damageText != null)
            {
                damageText.text = $"-{damageAmount:F0}";
            }
            
            startPosition = worldPosition;
            
            float randomX = Random.Range(-horizontalSpread, horizontalSpread);
            targetPosition = startPosition + new Vector3(randomX, floatDistance, 0);
            
            transform.position = startPosition;
            elapsedTime = 0f;
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
        }
        
        private void Update()
        {
            if (!isSetup) return;
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / fadeDuration);
            
            float yOffset = moveYCurve.Evaluate(progress) * floatDistance;
            float randomX = targetPosition.x - startPosition.x;
            transform.position = startPosition + new Vector3(randomX * progress, yOffset, 0);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = fadeAlphaCurve.Evaluate(progress);
            }
            
            if (progress >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
