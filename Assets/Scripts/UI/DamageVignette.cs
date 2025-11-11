using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace SoraTheProtector.UI
{





    public class DamageVignette : MonoBehaviour
    {
        [Header("Vignette Settings")]
        [SerializeField] private Image vignetteImage;
        [SerializeField] private Color damageColor = new Color(1f, 0f, 0f, 0.5f); // Vermelho semi-transparente
        
        [Header("Flash Settings")]
        [SerializeField] private float flashIntensity = 0.4f;
        [SerializeField] private float flashDuration = 0.3f;
        
        [Header("Low Health Settings")]
        [SerializeField] private float lowHealthThreshold = 0.3f; // 30% de vida
        [SerializeField] private float lowHealthIntensity = 0.2f;
        [SerializeField] private float pulseDuration = 1.5f;
        
        private float currentBaseAlpha = 0f;
        private bool isPulsing = false;
        private Controllers.PlayerController playerController;
        
        private void Start()
        {
            if (vignetteImage == null)
            {
                vignetteImage = GetComponent<Image>();
            }
            
            if (vignetteImage != null)
            {

                SetAlpha(0f);
            }
            

            playerController = FindFirstObjectByType<Controllers.PlayerController>();
        }
        
        private void Update()
        {
            if (playerController == null || vignetteImage == null) return;
            

            float healthPercentage = playerController.GetCurrentHealth() / playerController.GetMaxHealth();
            
            if (healthPercentage <= lowHealthThreshold && !isPulsing)
            {
                StartCoroutine(PulseLowHealth());
            }
            else if (healthPercentage > lowHealthThreshold && isPulsing)
            {
                isPulsing = false;
                StopAllCoroutines();
                FadeOut(0.5f);
            }
        }
        



        public void ShowDamageFlash()
        {
            StopAllCoroutines();
            StartCoroutine(DamageFlashCoroutine());
        }
        
        private IEnumerator DamageFlashCoroutine()
        {

            SetAlpha(flashIntensity);
            
            float elapsed = 0f;
            while (elapsed < flashDuration)
            {
                float alpha = Mathf.Lerp(flashIntensity, currentBaseAlpha, elapsed / flashDuration);
                SetAlpha(alpha);
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            SetAlpha(currentBaseAlpha);
        }
        
        private IEnumerator PulseLowHealth()
        {
            isPulsing = true;
            
            while (isPulsing)
            {

                float elapsed = 0f;
                

                while (elapsed < pulseDuration / 2f && isPulsing)
                {
                    float alpha = Mathf.Lerp(0f, lowHealthIntensity, elapsed / (pulseDuration / 2f));
                    currentBaseAlpha = alpha;
                    SetAlpha(alpha);
                    elapsed += Time.deltaTime;
                    yield return null;
                }
                

                elapsed = 0f;
                while (elapsed < pulseDuration / 2f && isPulsing)
                {
                    float alpha = Mathf.Lerp(lowHealthIntensity, 0f, elapsed / (pulseDuration / 2f));
                    currentBaseAlpha = alpha;
                    SetAlpha(alpha);
                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }
        }
        
        private void FadeOut(float duration)
        {
            StartCoroutine(FadeOutCoroutine(duration));
        }
        
        private IEnumerator FadeOutCoroutine(float duration)
        {
            float startAlpha = vignetteImage.color.a;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                float alpha = Mathf.Lerp(startAlpha, 0f, elapsed / duration);
                SetAlpha(alpha);
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            SetAlpha(0f);
            currentBaseAlpha = 0f;
        }
        
        private void SetAlpha(float alpha)
        {
            if (vignetteImage != null)
            {
                Color color = damageColor;
                color.a = alpha;
                vignetteImage.color = color;
            }
        }
    }
}
