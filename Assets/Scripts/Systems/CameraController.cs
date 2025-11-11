using UnityEngine;

namespace SoraTheProtector.Systems
{




    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private bool findPlayerAutomatically = true;
        
        [Header("Follow Settings")]
        [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
        [SerializeField] private float smoothSpeed = 0.125f;
        [SerializeField] private bool smoothFollow = true;
        
        [Header("Bounds (Optional)")]
        [SerializeField] private bool useBounds = false;
        [SerializeField] private Vector2 minBounds = new Vector2(-50, -50);
        [SerializeField] private Vector2 maxBounds = new Vector2(50, 50);
        
        private void Start()
        {
            if (findPlayerAutomatically && target == null)
            {
                FindPlayer();
            }
        }
        
        private void LateUpdate()
        {
            if (target == null)
            {
                if (findPlayerAutomatically)
                {
                    FindPlayer();
                }
                return;
            }
            
            FollowTarget();
        }
        



        private void FindPlayer()
        {
            var player = FindObjectOfType<Controllers.PlayerController>();
            if (player != null)
            {
                target = player.transform;

            }
        }
        



        private void FollowTarget()
        {
            Vector3 desiredPosition = target.position + offset;
            

            if (useBounds)
            {
                desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
                desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
            }
            

            if (smoothFollow)
            {
                Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
                transform.position = smoothedPosition;
            }
            else
            {
                transform.position = desiredPosition;
            }
        }
        



        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
        



        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
            useBounds = true;
        }
        



        public void DisableBounds()
        {
            useBounds = false;
        }
    }
}
