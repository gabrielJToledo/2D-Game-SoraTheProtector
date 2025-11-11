using UnityEngine;
using UnityEngine.Tilemaps;

namespace SoraTheProtector.Data
{





    [CreateAssetMenu(fileName = "Level_1", menuName = "Dungeon/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Header("Level Info")]
        [Tooltip("Número do nível (1, 2, 3...)")]
        public int levelNumber = 1;
        
        [Tooltip("Nome do nível (ex: 'Calabouço Sombrio', 'Catacumbas Profundas')")]
        public string levelName = "Nível 1";
        



        
        [Header("Floor Tiles")]
        [Tooltip("Tiles de chão - escolhidos aleatoriamente para variedade")]
        public TileBase[] floorTiles;
        
        [Header("Room Wall Tiles")]
        [Tooltip("Tiles de parede das salas")]
        public TileBase wallTopTile;
        public TileBase wallBottomTile;
        public TileBase wallLeftTile;
        public TileBase wallRightTile;
        public TileBase wallTopLeftTile;
        public TileBase wallTopRightTile;
        public TileBase wallBottomLeftTile;
        public TileBase wallBottomRightTile;
        
        [Header("Corridor Wall Tiles")]
        [Tooltip("Tiles de parede dos corredores - mapeamento completo de todas possibilidades")]
        public TileBase corridorWallLeftTile;           // Parede esquerda simples (floor apenas à direita)
        public TileBase corridorWallRightTile;          // Parede direita simples (floor apenas à esquerda)
        public TileBase corridorWallTopTile;            // Parede superior simples (floor apenas embaixo)
        public TileBase corridorWallBottomTile;         // Parede inferior simples (floor apenas em cima)
        
        [Header("Corridor Corner Tiles - Inner Corners")]
        [Tooltip("Cantos internos onde o corredor faz curva em L")]
        public TileBase corridorInnerCornerTopLeftTile;     // ┐ Canto interno superior esquerdo
        public TileBase corridorInnerCornerTopRightTile;    // ┌ Canto interno superior direito
        public TileBase corridorInnerCornerBottomLeftTile;  // ┘ Canto interno inferior esquerdo
        public TileBase corridorInnerCornerBottomRightTile; // └ Canto interno inferior direito
        
        [Header("Corridor Corner Tiles - Outer Corners")]
        [Tooltip("Cantos externos do corredor")]
        public TileBase corridorOuterCornerTopLeftTile;     // └ Canto externo superior esquerdo
        public TileBase corridorOuterCornerTopRightTile;    // ┘ Canto externo superior direito
        public TileBase corridorOuterCornerBottomLeftTile;  // ┌ Canto externo inferior esquerdo
        public TileBase corridorOuterCornerBottomRightTile; // ┐ Canto externo inferior direito
        
        [Header("Corridor End Caps")]
        [Tooltip("Pontas/finais dos corredores")]
        public TileBase corridorCapTopTile;    // Ponta superior
        public TileBase corridorCapBottomTile; // Ponta inferior
        public TileBase corridorCapLeftTile;   // Ponta esquerda
        public TileBase corridorCapRightTile;  // Ponta direita
        
        [Header("Door Wall Tiles")]
        [Tooltip("Tiles especiais de parede ao lado de portas - 16 tipos (4 lados × 4 direções)")]
        public TileBase doorWallTopLeftTile;
        public TileBase doorWallTopRightTile;
        public TileBase doorWallTopTopTile;
        public TileBase doorWallTopBottomTile;
        
        public TileBase doorWallBottomLeftTile;
        public TileBase doorWallBottomRightTile;
        public TileBase doorWallBottomTopTile;
        public TileBase doorWallBottomBottomTile;
        
        public TileBase doorWallLeftLeftTile;
        public TileBase doorWallLeftRightTile;
        public TileBase doorWallLeftTopTile;
        public TileBase doorWallLeftBottomTile;
        
        public TileBase doorWallRightLeftTile;
        public TileBase doorWallRightRightTile;
        public TileBase doorWallRightTopTile;
        public TileBase doorWallRightBottomTile;
        



        
        [Header("Enemies")]
        [Tooltip("Prefabs de inimigos que podem aparecer neste nível")]
        public GameObject[] enemyPrefabs;
        
        [Tooltip("Prefab do boss deste nível (deve ter BossEnemy component)")]
        public GameObject bossPrefab;
        
        [Tooltip("Multiplicador de dificuldade (HP e dano dos inimigos) - recomendado: 1.0, 1.5, 2.0...")]
        [Range(1f, 5f)]
        public float difficultyMultiplier = 1f;
        
        [Tooltip("Quantidade de inimigos por sala normal")]
        [Range(0, 10)]
        public int enemiesPerRoom = 3;
        
        [Tooltip("Quantidade de inimigos na sala do boss (além do boss)")]
        [Range(0, 20)]
        public int enemiesPerBossRoom = 12;
        



        
        [Header("Loot")]
        [Tooltip("Armas que podem aparecer em baús/inimigos neste nível")]
        public WeaponData[] weaponPool;
        
        [Tooltip("Chance de spawnar baú em cada sala (0 = 0%, 1 = 100%)")]
        [Range(0f, 1f)]
        public float chestSpawnChance = 0.5f;
        
        [Tooltip("Quantidade máxima de baús por sala")]
        [Range(0, 5)]
        public int maxChestsPerRoom = 2;
        



        
        [Header("Decorations")]
        [Tooltip("Decorações que podem aparecer neste nível (quadros, móveis, tapetes, etc)")]
        public GameObject[] decorationPrefabs;
        
        [Tooltip("Quantidade de decorações por sala")]
        [Range(0, 10)]
        public int decorationsPerRoom = 3;
        
        [Tooltip("Tipos de decoração: Wall = quadro/tocha na parede, Floor = tapete/móvel no chão")]
        public DecorationType[] decorationTypes;
        



        
        [Header("Dungeon Generation Settings")]
        [Tooltip("Quantidade de salas neste nível")]
        [Range(5, 20)]
        public int numberOfRooms = 8;
        
        [Tooltip("Tamanho mínimo de salas normais")]
        [Range(4, 10)]
        public int minRoomSize = 6;
        
        [Tooltip("Tamanho máximo de salas normais")]
        [Range(8, 20)]
        public int maxRoomSize = 12;
        
        [Tooltip("Tamanho mínimo da sala do boss")]
        [Range(12, 25)]
        public int bossRoomMinSize = 18;
        
        [Tooltip("Tamanho máximo da sala do boss")]
        [Range(15, 30)]
        public int bossRoomMaxSize = 24;
    }
    



    [System.Serializable]
    public class DecorationType
    {
        [Header("Prefab")]
        public GameObject prefab;
        
        [Header("Placement")]
        [Tooltip("Wall = fixa na parede (quadros, tochas), Floor = no chão (tapetes, móveis)")]
        public DecorationPlacement placement;
        
        [Tooltip("Quais paredes podem ter esta decoração (só para Wall placement)")]
        public WallSide allowedWalls = WallSide.All;
        
        [Header("Spawn Settings")]
        [Tooltip("Chance desta decoração aparecer (0-1)")]
        [Range(0f, 1f)]
        public float spawnChance = 1f;
        
        [Header("Rendering")]
        [Tooltip("Sorting Layer (deixe vazio para usar 'Items')")]
        public string sortingLayerName = "Items";
        
        [Tooltip("Order in Layer (offset relativo à posição Y)")]
        public int sortingOrderOffset = 0;
    }
    
    public enum DecorationPlacement
    {
        Wall,   // Quadros, tochas - ficam grudados na parede
        Floor   // Tapetes, móveis, vasos - ficam no chão da sala
    }
    
    [System.Flags]
    public enum WallSide
    {
        None = 0,
        Top = 1,
        Bottom = 2,
        Left = 4,
        Right = 8,
        All = Top | Bottom | Left | Right
    }
}
