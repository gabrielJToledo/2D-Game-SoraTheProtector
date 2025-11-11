using UnityEngine;
using UnityEngine.Tilemaps;

namespace SoraTheProtector.Controllers
{




    [RequireComponent(typeof(SpriteRenderer))]
    public class DynamicSortingOrder : MonoBehaviour
    {
        [Header("Wall Detection")]
        [SerializeField] private Tilemap wallTilemap; 
        
        
        private SpriteRenderer spriteRenderer;
        
        
        private Transform cachedTransform;
        
        
        private Vector3 playerPosition;
        
        
        private Vector3 nearestWallPosition;
        
        
        private void Awake()
        {
            
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            
            cachedTransform = transform;
        }
        
        
        private void LateUpdate()
        {
            
            playerPosition = cachedTransform.position;
            
            
            FindNearestWall();
            
            
            UpdateSortingOrder();
        }
        
        private void UpdateSortingOrder()
        {
            
            
            
            if (playerPosition.y > nearestWallPosition.y)
            {
                spriteRenderer.sortingOrder = 1;
            }
            else
            {
                spriteRenderer.sortingOrder = 3;
            }
        }
        
        private void FindNearestWall()
        {
            if (wallTilemap == null) return;
            
            
            Vector3Int playerGridPos = wallTilemap.WorldToCell(playerPosition);
            
            
            Vector3Int[] directions = {
                new Vector3Int(-1, 0, 0), 
                new Vector3Int(1, 0, 0),  
                new Vector3Int(0, 1, 0),  
                new Vector3Int(0, -1, 0)  
            };
            
            float nearestDistance = float.MaxValue;
            
            foreach (var dir in directions)
            {
                Vector3Int checkPos = playerGridPos + dir;
                TileBase tile = wallTilemap.GetTile(checkPos);
                
                if (tile != null)
                {
                    
                    Vector3 wallWorldPos = wallTilemap.CellToWorld(checkPos);
                    
                    
                    float distance = Vector3.Distance(playerPosition, wallWorldPos);
                    
                    
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestWallPosition = wallWorldPos;
                    }
                }
            }
        }
        
    }
}
