using UnityEngine;
using System.Collections;

namespace SoraTheProtector.CameraEffects
{
    
    
    
    
    public class CameraShake : MonoBehaviour
    {
        private bool isShaking = false;
        
        
        
        
        
        
        public void Shake(float intensity = 0.1f, float duration = 0.15f)
        {
            if (!isShaking)
            {
                StartCoroutine(ShakeCoroutine(intensity, duration));
            }
        }
        
        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            isShaking = true;
            
            
            Vector3 originalPosition = transform.localPosition;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                
                float currentIntensity = intensity * (1f - (elapsed / duration));
                
                
                float x = Random.Range(-1f, 1f) * currentIntensity;
                float y = Random.Range(-1f, 1f) * currentIntensity;
                
                transform.localPosition = originalPosition + new Vector3(x, y, 0);
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            
            transform.localPosition = originalPosition;
            isShaking = false;
        }
    }
}
