using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SoraTheProtector.Controllers
{




    public class AttackButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Visual Feedback")]
        [SerializeField] private Image buttonImage;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color pressedColor = Color.gray;
        [SerializeField] private CanvasGroup buttonCanvasGroup;
        
        [Header("Settings")]
        [SerializeField] private bool allowContinuousAttack = true;
        [SerializeField] private float continuousAttackDelay = 0.1f;
        
        [Header("Animation")]
        [SerializeField] private bool enablePressAnimation = true;
        [SerializeField] private float pressScale = 0.9f;
        [SerializeField] private float animationSpeed = 10f;
        
        private PlayerController playerController;
        private bool isPressed = false;
        private float lastAttackTime;
        private Vector3 originalScale;
        private RectTransform rectTransform;
        
        private void Start()
        {

            playerController = FindObjectOfType<PlayerController>();
            if (playerController == null)
            {
            }
            

            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                originalScale = rectTransform.localScale;
            }
            

            if (buttonImage != null)
            {
                buttonImage.color = normalColor;
            }
        }
        
        private void Update()
        {

            if (isPressed && allowContinuousAttack)
            {
                if (Time.time >= lastAttackTime + continuousAttackDelay)
                {
                    TriggerAttack();
                }
            }
            

            if (enablePressAnimation && rectTransform != null)
            {
                Vector3 targetScale = isPressed ? originalScale * pressScale : originalScale;
                rectTransform.localScale = Vector3.Lerp(
                    rectTransform.localScale,
                    targetScale,
                    Time.deltaTime * animationSpeed
                );
            }
        }
        



        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            

            if (buttonImage != null)
            {
                buttonImage.color = pressedColor;
            }
            

            TriggerAttack();
        }
        



        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            

            if (buttonImage != null)
            {
                buttonImage.color = normalColor;
            }
        }
        



        private void TriggerAttack()
        {
            if (playerController != null)
            {
                playerController.PerformAttack();
                lastAttackTime = Time.time;
            }
        }
        



        public void SetContinuousAttack(bool enabled)
        {
            allowContinuousAttack = enabled;
        }
        



        public void SetContinuousAttackDelay(float delay)
        {
            continuousAttackDelay = Mathf.Max(0.05f, delay);
        }
    }
}
