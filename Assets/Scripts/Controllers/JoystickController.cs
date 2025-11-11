using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SoraTheProtector.Controllers
{




    public class JoystickController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Joystick Components")]
        [SerializeField] private RectTransform joystickBackground;
        [SerializeField] private RectTransform joystickHandle;
        
        [Header("Settings")]
        [Tooltip("Maximum distance the handle can move from center")]
        [SerializeField] private float handleRange = 50f;
        
        [Tooltip("Distance threshold to register movement (prevents drift)")]
        [SerializeField] private float deadZone = 0.1f;
        
        [Tooltip("Sensitivity multiplier for joystick input")]
        [SerializeField] private float sensitivity = 1f;
        
        [Header("Visual Feedback")]
        [SerializeField] private bool showDebugInfo = false;
        [SerializeField] private CanvasGroup joystickCanvasGroup;
        [SerializeField] private float inactiveAlpha = 0.5f;
        [SerializeField] private float activeAlpha = 1f;
        
        private Vector2 inputVector;
        private PlayerController playerController;
        private Canvas canvas;
        private Camera mainCamera;
        
        private void Start()
        {

            playerController = FindObjectOfType<PlayerController>();
            if (playerController == null)
            {
            }
            

            canvas = GetComponentInParent<Canvas>();
            mainCamera = canvas?.worldCamera ?? Camera.main;
            

            if (joystickCanvasGroup != null)
            {
                joystickCanvasGroup.alpha = inactiveAlpha;
            }
            

            ResetJoystick();
        }
        
        private void Update()
        {

            var settings = Managers.SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                sensitivity = settings.joystickSensitivity;
            }
        }
        



        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
            
            if (joystickCanvasGroup != null)
            {
                joystickCanvasGroup.alpha = activeAlpha;
            }
        }
        



        public void OnDrag(PointerEventData eventData)
        {
            Vector2 position;
            

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickBackground,
                eventData.position,
                eventData.pressEventCamera,
                out position))
            {

                Vector2 radius = joystickBackground.sizeDelta / 2;
                inputVector = new Vector2(
                    position.x / radius.x,
                    position.y / radius.y
                );
                

                inputVector = Vector2.ClampMagnitude(inputVector, 1f);
                

                if (inputVector.magnitude < deadZone)
                {
                    inputVector = Vector2.zero;
                }
                

                joystickHandle.anchoredPosition = inputVector * handleRange;
                

                if (playerController != null)
                {
                    playerController.SetMoveInput(inputVector * sensitivity);
                }
                

                if (showDebugInfo)
                {
                }
            }
        }
        



        public void OnPointerUp(PointerEventData eventData)
        {
            ResetJoystick();
            
            if (joystickCanvasGroup != null)
            {
                joystickCanvasGroup.alpha = inactiveAlpha;
            }
        }
        



        private void ResetJoystick()
        {
            inputVector = Vector2.zero;
            joystickHandle.anchoredPosition = Vector2.zero;
            
            if (playerController != null)
            {
                playerController.SetMoveInput(Vector2.zero);
            }
        }
        



        public Vector2 GetInputVector()
        {
            return inputVector;
        }
        



        public void SetSensitivity(float newSensitivity)
        {
            sensitivity = Mathf.Clamp(newSensitivity, 0.1f, 3f);
        }
    }
}
