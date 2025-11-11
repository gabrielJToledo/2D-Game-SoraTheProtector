using UnityEngine;
using TMPro;

namespace SoraTheProtector.UI
{
    public class InteractionPrompt : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject promptCanvas;
        [SerializeField] private TextMeshProUGUI promptText;
        
        [Header("Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] private bool useAnimation = false;
        
        [Header("Settings")]
        [SerializeField] private string defaultText = "Clique";
        [SerializeField] private float yOffset = 1f;
        
        private Transform targetObject;
        private Camera mainCamera;
        
        private void Awake()
        {
            mainCamera = Camera.main;
            
            if (promptCanvas != null)
            {
                promptCanvas.SetActive(false);
            }
        }
        
        private void LateUpdate()
        {
            if (promptCanvas != null && promptCanvas.activeSelf && targetObject != null)
            {
                Vector3 worldPosition = targetObject.position + Vector3.up * yOffset;
                transform.position = worldPosition;
            }
        }
        
        public void Show(Transform target, string text = null)
        {
            targetObject = target;
            
            if (promptText != null)
            {
                promptText.text = text ?? defaultText;
            }
            
            if (promptCanvas != null)
            {
                promptCanvas.SetActive(true);
            }
            
            if (useAnimation && animator != null)
            {
                animator.SetTrigger("Show");
            }
        }
        
        public void Hide()
        {
            if (useAnimation && animator != null)
            {
                animator.SetTrigger("Hide");
            }
            else
            {
                if (promptCanvas != null)
                {
                    promptCanvas.SetActive(false);
                }
            }
            
            targetObject = null;
        }
        
        public bool IsShowing()
        {
            return promptCanvas != null && promptCanvas.activeSelf;
        }
    }
}
