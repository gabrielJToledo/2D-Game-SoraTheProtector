using UnityEngine;

namespace SoraTheProtector.Dungeon
{







    [RequireComponent(typeof(SpriteRenderer))]
    public class WallSortingOrder : MonoBehaviour
    {

        private SpriteRenderer spriteRenderer;
        

        private Transform cachedTransform;
        

        private Transform playerTransform;
        
        private void Awake()
        {

            spriteRenderer = GetComponent<SpriteRenderer>();
            

            cachedTransform = transform;
        }
        
        private void Start()
        {

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            else
            {
            }
        }
        
        private void LateUpdate()
        {

            if (playerTransform == null) return;
            
            UpdateSortingOrder();
        }
        
        private void UpdateSortingOrder()
        {

            float playerY = playerTransform.position.y;
            

            float wallY = cachedTransform.position.y;
            



            if (playerY < wallY)
            {

                spriteRenderer.sortingOrder = 1;
            }
            else // playerY >= wallY
            {

                spriteRenderer.sortingOrder = 0;
            }
            





        }
    }
}
