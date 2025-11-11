using UnityEngine;
using UnityEngine.Tilemaps;

namespace SoraTheProtector.Dungeon
{




    [RequireComponent(typeof(TilemapRenderer))]
    public class TilemapSortingOrder : MonoBehaviour
    {
        private void Awake()
        {
            TilemapRenderer tilemapRenderer = GetComponent<TilemapRenderer>();
            
            if (tilemapRenderer != null)
            {

                tilemapRenderer.mode = TilemapRenderer.Mode.Individual;
                

                tilemapRenderer.sortOrder = TilemapRenderer.SortOrder.BottomLeft;
            }
        }
    }
}
