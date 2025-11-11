using UnityEngine;
using System.Collections.Generic;

namespace SoraTheProtector.Dungeon
{




    [System.Serializable]
    public class Room
    {
        public int x;           // Bottom-left x position
        public int y;           // Bottom-left y position
        public int width;       // Width in tiles
        public int height;      // Height in tiles
        
        public bool isBossRoom = false;  // Indica se é a sala do boss
        

        public bool hasTopConnection = false;
        public bool hasBottomConnection = false;
        public bool hasLeftConnection = false;
        public bool hasRightConnection = false;
        
        public List<GameObject> crates = new List<GameObject>();
        public List<GameObject> doors = new List<GameObject>();
        public List<GameObject> enemySpawnPoints = new List<GameObject>();
        



        public Room(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }
        



        public Vector2Int GetCenter()
        {
            return new Vector2Int(x + width / 2, y + height / 2);
        }
        



        public Vector2Int GetRandomPosition()
        {
            int randomX = Random.Range(x + 1, x + width - 1);
            int randomY = Random.Range(y + 1, y + height - 1);
            return new Vector2Int(randomX, randomY);
        }
        




        public bool Intersects(Room other, int buffer = 0)
        {


            int thisLeft = x - buffer;
            int thisRight = x + width + buffer;
            int thisBottom = y - buffer;
            int thisTop = y + height + buffer;
            

            int otherLeft = other.x - buffer;
            int otherRight = other.x + other.width + buffer;
            int otherBottom = other.y - buffer;
            int otherTop = other.y + other.height + buffer;
            


            return !(thisRight < otherLeft ||   // Esta sala está completamente à esquerda
                     thisLeft > otherRight ||   // Esta sala está completamente à direita
                     thisTop < otherBottom ||   // Esta sala está completamente abaixo
                     thisBottom > otherTop);    // Esta sala está completamente acima
        }
        



        public bool Contains(Vector2Int point)
        {
            return point.x >= x && point.x < x + width &&
                   point.y >= y && point.y < y + height;
        }
        



        public Bounds GetBounds()
        {
            Vector3 center = new Vector3(x + width / 2f, y + height / 2f, 0);
            Vector3 size = new Vector3(width, height, 1);
            return new Bounds(center, size);
        }
    }
}
