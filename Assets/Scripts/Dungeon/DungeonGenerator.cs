using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace SoraTheProtector.Dungeon
{





    public class DungeonGenerator : MonoBehaviour
    {
        [Header("Dungeon Settings")]
        [SerializeField] private int numberOfRooms = 8;
        [SerializeField] private int minRoomSize = 6;
        [SerializeField] private int maxRoomSize = 12;
        [SerializeField] private int bossRoomMinSize = 18; // Sala do boss é maior
        [SerializeField] private int bossRoomMaxSize = 24;
        [SerializeField] private int dungeonWidth = 100;
        [SerializeField] private int dungeonHeight = 100;
        [SerializeField] private int corridorWidth = 1; // Width of corridors (1 = single tile with walls on sides)
        
        [Header("Tilemaps")]
        [SerializeField] private Tilemap floorTilemap;
        [SerializeField] private Tilemap wallTilemap;
        [SerializeField] private Tilemap decorationTilemap;
        
        [Header("Optional: Manual Wall Decorations")]
        [Tooltip("Tilemap separado para decorações de parede manuais que NÃO serão apagadas ao regenerar. Use este layer para colocar tiles de corredor manualmente no Editor.")]
        [SerializeField] private Tilemap manualWallDecorationTilemap;
        
        [Header("Tiles")]
        [Tooltip("Multiple floor tiles for variety. Will be chosen randomly.")]
        [SerializeField] private TileBase[] floorTiles; // Changed to array for multiple tiles
        
        [Header("Wall Tiles")]
        [Tooltip("Wall tiles for different positions")]
        [SerializeField] private TileBase wallTopTile;        // Top wall
        [SerializeField] private TileBase wallBottomTile;     // Bottom wall
        [SerializeField] private TileBase wallLeftTile;       // Left wall
        [SerializeField] private TileBase wallRightTile;      // Right wall
        [SerializeField] private TileBase wallTopLeftTile;    // Top-left corner
        [SerializeField] private TileBase wallTopRightTile;   // Top-right corner
        [SerializeField] private TileBase wallBottomLeftTile; // Bottom-left corner
        [SerializeField] private TileBase wallBottomRightTile;// Bottom-right corner
        
        [Header("Corridor Wall Tiles")]
        [Tooltip("Wall tiles for corridors")]
        [SerializeField] private TileBase corridorWallLeftTile;  // Left corridor wall
        [SerializeField] private TileBase corridorWallRightTile; // Right corridor wall
        [SerializeField] private TileBase corridorWallTopTile;   // Top corridor wall (horizontal corridors)
        [SerializeField] private TileBase corridorWallBottomTile;// Bottom corridor wall (horizontal corridors)
        
        [Header("Corridor Corner Tiles - Inner Corners (Cantos Internos)")]
        [Tooltip("Tiles para cantos internos onde o corredor faz curva em L")]
        [SerializeField] private TileBase corridorInnerCornerTopLeftTile;     // ┐ Canto interno superior esquerdo
        [SerializeField] private TileBase corridorInnerCornerTopRightTile;    // ┌ Canto interno superior direito
        [SerializeField] private TileBase corridorInnerCornerBottomLeftTile;  // ┘ Canto interno inferior esquerdo
        [SerializeField] private TileBase corridorInnerCornerBottomRightTile; // └ Canto interno inferior direito
        
        [Header("Corridor Corner Tiles - Outer Corners (Cantos Externos)")]
        [Tooltip("Tiles para cantos externos do corredor")]
        [SerializeField] private TileBase corridorOuterCornerTopLeftTile;     // └ Canto externo superior esquerdo
        [SerializeField] private TileBase corridorOuterCornerTopRightTile;    // ┘ Canto externo superior direito
        [SerializeField] private TileBase corridorOuterCornerBottomLeftTile;  // ┌ Canto externo inferior esquerdo
        [SerializeField] private TileBase corridorOuterCornerBottomRightTile; // ┐ Canto externo inferior direito
        
        [Header("Corridor End Caps (Pontas de Corredor)")]
        [Tooltip("Tiles para as pontas/finais dos corredores")]
        [SerializeField] private TileBase corridorCapTopTile;    // Ponta superior (corredor termina para cima)
        [SerializeField] private TileBase corridorCapBottomTile; // Ponta inferior (corredor termina para baixo)
        [SerializeField] private TileBase corridorCapLeftTile;   // Ponta esquerda (corredor termina para esquerda)
        [SerializeField] private TileBase corridorCapRightTile;  // Ponta direita (corredor termina para direita)
        
        [Header("Door Connection Wall Tiles")]
        [Tooltip("Wall tiles next to doors - organized by door position on room")]
        
        [Header("Door on TOP of Room")]
        [SerializeField] private TileBase doorTopWallLeftTile;   // Left wall when door is on top
        [SerializeField] private TileBase doorTopWallRightTile;  // Right wall when door is on top
        
        [Header("Door on BOTTOM of Room")]
        [SerializeField] private TileBase doorBottomWallLeftTile;   // Left wall when door is on bottom
        [SerializeField] private TileBase doorBottomWallRightTile;  // Right wall when door is on bottom
        
        [Header("Door on LEFT of Room")]
        [SerializeField] private TileBase doorLeftWallTopTile;    // Top wall when door is on left
        [SerializeField] private TileBase doorLeftWallBottomTile; // Bottom wall when door is on left
        
        [Header("Door on RIGHT of Room")]
        [SerializeField] private TileBase doorRightWallTopTile;    // Top wall when door is on right
        [SerializeField] private TileBase doorRightWallBottomTile; // Bottom wall when door is on right
        
        [Header("Other Tiles")]
        [SerializeField] private TileBase doorTile;
        
        [Header("Room Prefabs")]
        [SerializeField] private GameObject doorPrefab;
        [SerializeField] private GameObject cratePrefab;
        [SerializeField] private GameObject enemySpawnPointPrefab;
        
        [Header("Boss Key")]
        [SerializeField] private GameObject bossKeyPrefab;
        
        [Header("Generation Settings")]
        [SerializeField] private int maxGenerationAttempts = 50;
        [SerializeField] private int minRoomDistance = 10; // Mínimo 10 tiles de buffer para evitar corredores colados
        [SerializeField] private int cratesPerRoom = 1;
        [SerializeField] private int enemySpawnPointsPerRoom = 2;
        
        [Header("Grid 3x3 Settings")]
        [Tooltip("Espaçamento entre rooms no grid (em tiles)")]
        [SerializeField] private int gridSpacing = 25;
        [Tooltip("Tamanho fixo dos rooms no grid")]
        [SerializeField] private int gridRoomSize = 10;
        
        [Header("Level Configuration")]
        [Tooltip("Arraste o LevelConfig ScriptableObject aqui para carregar configurações automaticamente")]
        [SerializeField] private Data.LevelConfig autoLoadConfig;
        
        [Header("Debug Options")]
        [Tooltip("Se marcado, a porta do boss fica SEMPRE aberta (para testes)")]
        [SerializeField] private bool debugBossDoorAlwaysOpen = false;
        
        [Header("Player Spawn")]
        [SerializeField] private Transform playerSpawnPoint;
        
        private List<Room> rooms = new List<Room>();
        private List<Vector2Int> corridorPositions = new List<Vector2Int>();
        private Dictionary<Vector3Int, DoorWallInfo> doorWallInfoMap = new Dictionary<Vector3Int, DoorWallInfo>(); // Wall position -> door info
        private HashSet<Vector3Int> doorWallPositions = new HashSet<Vector3Int>(); // Track walls next to doors
        private HashSet<Vector2Int> corridorEntrancePositions = new HashSet<Vector2Int>(); // First and last corridor tiles
        private HashSet<Vector2Int> corridorCornerPositions = new HashSet<Vector2Int>(); // L-corner tiles
        

        private bool[,] occupiedGrid;
        

        private Room[,] roomGrid = new Room[3, 3]; // [linha, coluna]
        private Vector2Int centerGridPosition = new Vector2Int(1, 1); // Centro do grid (room 1)
        

        private Data.LevelConfig currentLevelConfig;
        



        private struct DoorWallInfo
        {
            public RoomSide doorSide;      // Which side of room the door is on (TOP, BOTTOM, LEFT, RIGHT)
            public WallDirection wallDir;   // Which direction the wall is (LEFT, RIGHT, TOP, BOTTOM of door)
            
            public DoorWallInfo(RoomSide side, WallDirection dir)
            {
                doorSide = side;
                wallDir = dir;
            }
        }
        
        private enum RoomSide { Top, Bottom, Left, Right }
        private enum WallDirection { Left, Right, Top, Bottom }
        
        private void Start()
        {

            if (autoLoadConfig != null)
            {
                GenerateWithConfig(autoLoadConfig);
            }
            else
            {

                GenerateDungeon();
            }
        }
        




        public void GenerateWithConfig(Data.LevelConfig config)
        {
            if (config == null)
            {

                return;
            }
            
            currentLevelConfig = config;
            

            numberOfRooms = config.numberOfRooms;
            minRoomSize = config.minRoomSize;
            maxRoomSize = config.maxRoomSize;
            bossRoomMinSize = config.bossRoomMinSize;
            bossRoomMaxSize = config.bossRoomMaxSize;
            

            ApplyTilesFromConfig(config);
            

            GenerateDungeon();
            

            SpawnDecorations(config);
        }
        



        private void ApplyTilesFromConfig(Data.LevelConfig config)
        {

            if (config.floorTiles != null && config.floorTiles.Length > 0)
                floorTiles = config.floorTiles;
            

            wallTopTile = config.wallTopTile;
            wallBottomTile = config.wallBottomTile;
            wallLeftTile = config.wallLeftTile;
            wallRightTile = config.wallRightTile;
            wallTopLeftTile = config.wallTopLeftTile;
            wallTopRightTile = config.wallTopRightTile;
            wallBottomLeftTile = config.wallBottomLeftTile;
            wallBottomRightTile = config.wallBottomRightTile;
            

            corridorWallLeftTile = config.corridorWallLeftTile;
            corridorWallRightTile = config.corridorWallRightTile;
            corridorWallTopTile = config.corridorWallTopTile;
            corridorWallBottomTile = config.corridorWallBottomTile;
            

            corridorInnerCornerTopLeftTile = config.corridorInnerCornerTopLeftTile;
            corridorInnerCornerTopRightTile = config.corridorInnerCornerTopRightTile;
            corridorInnerCornerBottomLeftTile = config.corridorInnerCornerBottomLeftTile;
            corridorInnerCornerBottomRightTile = config.corridorInnerCornerBottomRightTile;
            

            corridorOuterCornerTopLeftTile = config.corridorOuterCornerTopLeftTile;
            corridorOuterCornerTopRightTile = config.corridorOuterCornerTopRightTile;
            corridorOuterCornerBottomLeftTile = config.corridorOuterCornerBottomLeftTile;
            corridorOuterCornerBottomRightTile = config.corridorOuterCornerBottomRightTile;
            

            corridorCapTopTile = config.corridorCapTopTile;
            corridorCapBottomTile = config.corridorCapBottomTile;
            corridorCapLeftTile = config.corridorCapLeftTile;
            corridorCapRightTile = config.corridorCapRightTile;
            

            doorTopWallLeftTile = config.doorWallTopLeftTile;
            doorTopWallRightTile = config.doorWallTopRightTile;
            doorBottomWallLeftTile = config.doorWallBottomLeftTile;
            doorBottomWallRightTile = config.doorWallBottomRightTile;
            doorLeftWallTopTile = config.doorWallLeftTopTile;
            doorLeftWallBottomTile = config.doorWallLeftBottomTile;
            doorRightWallTopTile = config.doorWallRightTopTile;
            doorRightWallBottomTile = config.doorWallRightBottomTile;
        }
        



        private void SpawnDecorations(Data.LevelConfig config)
        {
            if (config.decorationTypes == null || config.decorationTypes.Length == 0)
            {

                return;
            }
            

            
            var decorationSpawner = FindFirstObjectByType<DecorationSpawner>();
            if (decorationSpawner == null)
            {

                return;
            }
            
            foreach (var room in rooms)
            {
                if (room.isBossRoom)
                {

                    continue; // Não decorar sala do boss
                }

                List<GameObject> occupiedObjects = new List<GameObject>();
                occupiedObjects.AddRange(room.doors);
                occupiedObjects.AddRange(room.crates);
                

                
                decorationSpawner.SpawnDecorationsInRoom(
                    room,
                    config.decorationTypes,
                    config.decorationsPerRoom,
                    occupiedObjects
                );
            }
            

        }
        



        public void GenerateDungeon()
        {

            ClearDungeon();
            

            occupiedGrid = new bool[dungeonWidth, dungeonHeight];
            rooms.Clear();
            corridorPositions.Clear();
            corridorEntrancePositions.Clear();
            corridorCornerPositions.Clear();
            doorWallInfoMap.Clear();
            doorWallPositions.Clear();
            


            GenerateRooms();
            

            ConnectRooms();
            

            ConnectIsolatedRooms();
            

            CreateBossRoom();
            

            ConnectBossRoom();
            

    
            ConnectIsolatedRooms();
            

            PlaceDoors();
            

            PlaceCorridorEntranceWalls();
            

            GenerateWalls();
            



            
            PopulateRooms();
            

            PlacePlayer();
        }
        



        private void ClearDungeon()
        {
            if (floorTilemap != null) floorTilemap.ClearAllTiles();
            if (wallTilemap != null) wallTilemap.ClearAllTiles();
            if (decorationTilemap != null) decorationTilemap.ClearAllTiles();
            

            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }
        



        private void GenerateRooms()
        {

            roomGrid = new Room[3, 3];
            

            int dungeonCenterX = dungeonWidth / 2;
            int dungeonCenterY = dungeonHeight / 2;
            

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {


                    int offsetX = (col - 1) * gridSpacing; // -1, 0, +1
                    int offsetY = (row - 1) * gridSpacing; // -1, 0, +1
                    
                    int x = dungeonCenterX + offsetX - gridRoomSize / 2;
                    int y = dungeonCenterY + offsetY - gridRoomSize / 2;
                    

                    int width = gridRoomSize;
                    int height = gridRoomSize;
                    

                    Room newRoom = new Room(x, y, width, height);
                    roomGrid[row, col] = newRoom;
                    rooms.Add(newRoom);
                    CreateRoom(newRoom);
                }
            }
            

            if (numberOfRooms < 9)
            {
                int roomsToRemove = 9 - numberOfRooms;



                
                List<Vector2Int> removablePositions = new List<Vector2Int>();
                

                for (int row = 0; row < 3; row++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        if (row != 1 || col != 1) // Não é o centro
                        {
                            removablePositions.Add(new Vector2Int(row, col));
                        }
                    }
                }
                

                

                for (int i = 0; i < roomsToRemove && removablePositions.Count > 0; i++)
                {
                    int randomIndex = Random.Range(0, removablePositions.Count);
                    Vector2Int posToRemove = removablePositions[randomIndex];
                    
                    Room roomToRemove = roomGrid[posToRemove.x, posToRemove.y];
                    

                    

                    RemoveRoomTiles(roomToRemove);
                    

                    roomGrid[posToRemove.x, posToRemove.y] = null;
                    rooms.Remove(roomToRemove);
                    
                    removablePositions.RemoveAt(randomIndex);
                }
                

            }
        }
        




        private void CreateBossRoom()
        {

            List<Vector2Int> borderPositions = new List<Vector2Int>
            {
                new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2),
                new Vector2Int(1, 0),                       new Vector2Int(1, 2),
                new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2)
            };
            

            int dungeonCenterX = dungeonWidth / 2;
            int dungeonCenterY = dungeonHeight / 2;
            

            List<Vector2Int> availablePositions = new List<Vector2Int>(borderPositions);
            bool bossRoomCreated = false;
            
            while (availablePositions.Count > 0 && !bossRoomCreated)
            {

                int randomIndex = Random.Range(0, availablePositions.Count);
                Vector2Int bossGridPos = availablePositions[randomIndex];
                

                int offsetX = (bossGridPos.y - 1) * gridSpacing;
                int offsetY = (bossGridPos.x - 1) * gridSpacing;
                
                int baseX = dungeonCenterX + offsetX;
                int baseY = dungeonCenterY + offsetY;
                

                int bossWidth = Random.Range(bossRoomMinSize, bossRoomMaxSize + 1);
                int bossHeight = Random.Range(bossRoomMinSize, bossRoomMaxSize + 1);
                

                int bossX = baseX - bossWidth / 2;
                int bossY = baseY - bossHeight / 2;
                

                Room tempBossRoom = new Room(bossX, bossY, bossWidth, bossHeight);
                tempBossRoom.isBossRoom = true;
                

                bool overlaps = false;
                foreach (Room existingRoom in rooms)
                {
                    if (tempBossRoom.Intersects(existingRoom, 0))
                    {
                        overlaps = true;
                        break;
                    }
                }
                

                if (!overlaps)
                {
                    foreach (Vector2Int corridorPos in corridorPositions)
                    {
                        if (corridorPos.x >= tempBossRoom.x && corridorPos.x < tempBossRoom.x + tempBossRoom.width &&
                            corridorPos.y >= tempBossRoom.y && corridorPos.y < tempBossRoom.y + tempBossRoom.height)
                        {
                            overlaps = true;

                            break;
                        }
                    }
                }
                
                if (!overlaps)
                {

                    Room bossRoom = new Room(bossX, bossY, bossWidth, bossHeight);
                    bossRoom.isBossRoom = true;
                    

                    rooms.Add(bossRoom);
                    roomGrid[bossGridPos.x, bossGridPos.y] = bossRoom;
                    

                    CreateRoom(bossRoom);
                    
                    bossRoomCreated = true;

                }
                else
                {


                    availablePositions.RemoveAt(randomIndex);
                }
            }
            
            if (!bossRoomCreated)
            {

            }
        }
        




        private void ConnectBossRoom()
        {

            Room bossRoom = null;
            foreach (Room room in rooms)
            {
                if (room != null && room.isBossRoom)
                {
                    bossRoom = room;
                    break;
                }
            }
            
            if (bossRoom == null)
            {

                return;
            }
            

            bool isIsolated = !bossRoom.hasTopConnection && !bossRoom.hasBottomConnection && 
                              !bossRoom.hasLeftConnection && !bossRoom.hasRightConnection;
            
            if (!isIsolated)
            {

                return;
            }
            


            
            Room closestRoom = null;
            float closestDistance = float.MaxValue;
            
            foreach (Room candidateRoom in rooms)
            {
                if (candidateRoom == null || candidateRoom.isBossRoom) continue;
                
                Vector2Int bossCenter = bossRoom.GetCenter();
                Vector2Int candidateCenter = candidateRoom.GetCenter();
                float distance = Vector2.Distance(bossCenter, candidateCenter);
                
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestRoom = candidateRoom;
                }
            }
            
            if (closestRoom != null)
            {




                ConnectBossRoomToRoom(closestRoom, bossRoom);
            }
            else
            {

            }
        }
        



        private void ConnectBossRoomToRoom(Room commonRoom, Room bossRoom)
        {
            Vector2Int commonCenter = commonRoom.GetCenter();
            Vector2Int bossCenter = bossRoom.GetCenter();
            

            int deltaX = bossCenter.x - commonCenter.x;
            int deltaY = bossCenter.y - commonCenter.y;
            

            Vector2Int commonExit = GetRoomEdgePoint(commonRoom, bossRoom);
            

            Vector2Int bossEntry;
            
            if (Mathf.Abs(deltaX) > Mathf.Abs(deltaY))
            {

                if (deltaX > 0)
                {

                    bossEntry = new Vector2Int(bossRoom.x - 1, bossCenter.y);
                    bossRoom.hasLeftConnection = true;
                }
                else
                {

                    bossEntry = new Vector2Int(bossRoom.x + bossRoom.width, bossCenter.y);
                    bossRoom.hasRightConnection = true;
                }
            }
            else
            {

                if (deltaY > 0)
                {

                    bossEntry = new Vector2Int(bossCenter.x, bossRoom.y - 1);
                    bossRoom.hasBottomConnection = true;
                }
                else
                {

                    bossEntry = new Vector2Int(bossCenter.x, bossRoom.y + bossRoom.height);
                    bossRoom.hasTopConnection = true;
                }
            }
            

            

            Vector2Int corner = new Vector2Int(bossEntry.x, commonExit.y);
            CreateCorridor(commonExit, corner);
            CreateCorridor(corner, bossEntry);
        }
        



        private void RemoveRoomTiles(Room room)
        {

            for (int x = room.x; x < room.x + room.width; x++)
            {
                for (int y = room.y; y < room.y + room.height; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    if (floorTilemap != null)
                        floorTilemap.SetTile(pos, null);
                    
                    if (x < dungeonWidth && y < dungeonHeight)
                    {
                        occupiedGrid[x, y] = false;
                    }
                }
            }
            


            for (int x = room.x; x < room.x + room.width; x++)
            {
                if (wallTilemap != null)
                    wallTilemap.SetTile(new Vector3Int(x, room.y + room.height, 0), null);
            }
            

            for (int x = room.x; x < room.x + room.width; x++)
            {
                if (wallTilemap != null)
                    wallTilemap.SetTile(new Vector3Int(x, room.y - 1, 0), null);
            }
            

            for (int y = room.y; y < room.y + room.height; y++)
            {
                if (wallTilemap != null)
                    wallTilemap.SetTile(new Vector3Int(room.x - 1, y, 0), null);
            }
            

            for (int y = room.y; y < room.y + room.height; y++)
            {
                if (wallTilemap != null)
                    wallTilemap.SetTile(new Vector3Int(room.x + room.width, y, 0), null);
            }
            

            if (wallTilemap != null)
            {
                wallTilemap.SetTile(new Vector3Int(room.x - 1, room.y + room.height, 0), null); // Top-left
                wallTilemap.SetTile(new Vector3Int(room.x + room.width, room.y + room.height, 0), null); // Top-right
                wallTilemap.SetTile(new Vector3Int(room.x - 1, room.y - 1, 0), null); // Bottom-left
                wallTilemap.SetTile(new Vector3Int(room.x + room.width, room.y - 1, 0), null); // Bottom-right
            }
        }
        



        private bool IsRoomValid(Room room)
        {
            foreach (var existingRoom in rooms)
            {
                if (room.Intersects(existingRoom, minRoomDistance))
                {
                    return false;
                }
            }
            return true;
        }
        



        private void CreateRoom(Room room)
        {

            for (int x = room.x; x < room.x + room.width; x++)
            {
                for (int y = room.y; y < room.y + room.height; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    if (floorTilemap != null && floorTiles != null && floorTiles.Length > 0)
                    {

                        TileBase randomFloorTile = GetRandomFloorTile();
                        floorTilemap.SetTile(pos, randomFloorTile);
                    }
                    

                    if (x < dungeonWidth && y < dungeonHeight)
                    {
                        occupiedGrid[x, y] = true;
                    }
                }
            }
            

            CreateWalls(room);
        }
        



        private void CreateWalls(Room room)
        {
            if (wallTilemap == null) return;
            

            for (int x = room.x; x < room.x + room.width; x++)
            {
                if (wallTopTile != null)
                    wallTilemap.SetTile(new Vector3Int(x, room.y + room.height, 0), wallTopTile);
            }
            

            for (int x = room.x; x < room.x + room.width; x++)
            {
                if (wallBottomTile != null)
                    wallTilemap.SetTile(new Vector3Int(x, room.y - 1, 0), wallBottomTile);
            }
            

            for (int y = room.y; y < room.y + room.height; y++)
            {
                if (wallLeftTile != null)
                    wallTilemap.SetTile(new Vector3Int(room.x - 1, y, 0), wallLeftTile);
            }
            

            for (int y = room.y; y < room.y + room.height; y++)
            {
                if (wallRightTile != null)
                    wallTilemap.SetTile(new Vector3Int(room.x + room.width, y, 0), wallRightTile);
            }
            

            if (wallTopLeftTile != null)
                wallTilemap.SetTile(new Vector3Int(room.x - 1, room.y + room.height, 0), wallTopLeftTile);
            
            if (wallTopRightTile != null)
                wallTilemap.SetTile(new Vector3Int(room.x + room.width, room.y + room.height, 0), wallTopRightTile);
            
            if (wallBottomLeftTile != null)
                wallTilemap.SetTile(new Vector3Int(room.x - 1, room.y - 1, 0), wallBottomLeftTile);
            
            if (wallBottomRightTile != null)
                wallTilemap.SetTile(new Vector3Int(room.x + room.width, room.y - 1, 0), wallBottomRightTile);
        }
        





        private void ConnectRooms()
        {
            if (rooms.Count == 0) return;
            


            
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Room currentRoom = roomGrid[row, col];
                    if (currentRoom == null) continue; // Posição vazia no grid
                    if (currentRoom.isBossRoom) continue; // Boss room conectado separadamente
                    

                    if (col < 2)
                    {
                        Room rightRoom = roomGrid[row, col + 1];
                        if (rightRoom != null && !rightRoom.isBossRoom)
                        {
                            ConnectAdjacentRooms(currentRoom, rightRoom, "horizontal");
                        }
                    }
                    

                    if (row < 2)
                    {
                        Room bottomRoom = roomGrid[row + 1, col];
                        if (bottomRoom != null && !bottomRoom.isBossRoom)
                        {
                            ConnectAdjacentRooms(currentRoom, bottomRoom, "vertical");
                        }
                    }
                }
            }
            


        }
        




        private void ConnectIsolatedRooms()
        {

            List<Room> isolatedRooms = new List<Room>();
            
            foreach (Room room in rooms)
            {
                if (room == null || room.isBossRoom) continue; // Boss já foi conectado antes
                

                if (!room.hasTopConnection && !room.hasBottomConnection && 
                    !room.hasLeftConnection && !room.hasRightConnection)
                {
                    isolatedRooms.Add(room);

                }
            }
            

            foreach (Room isolatedRoom in isolatedRooms)
            {
                Room closestRoom = null;
                float closestDistance = float.MaxValue;
                

                foreach (Room candidateRoom in rooms)
                {
                    if (candidateRoom == null) continue;
                    if (candidateRoom == isolatedRoom) continue;
                    

                    Vector2Int isolatedCenter = isolatedRoom.GetCenter();
                    Vector2Int candidateCenter = candidateRoom.GetCenter();
                    float distance = Vector2.Distance(isolatedCenter, candidateCenter);
                    
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestRoom = candidateRoom;
                    }
                }
                

                if (closestRoom != null)
                {

                    ConnectTwoRoomsWithLCorridor(isolatedRoom, closestRoom);
                }
            }
        }
        



        private void ConnectTwoRoomsWithLCorridor(Room roomA, Room roomB)
        {
            Vector2Int pointA = GetRoomEdgePoint(roomA, roomB);
            Vector2Int pointB = GetRoomEdgePoint(roomB, roomA);
            

            Vector2Int corner = new Vector2Int(pointB.x, pointA.y);
            
            CreateCorridor(pointA, corner);
            CreateCorridor(corner, pointB);
        }
        



        private void ConnectAdjacentRooms(Room roomA, Room roomB, string direction)
        {
            Vector2Int pointA, pointB;
            
            if (direction == "horizontal")
            {


                int sharedY = (roomA.GetCenter().y + roomB.GetCenter().y) / 2;
                
                if (roomA.GetCenter().x < roomB.GetCenter().x)
                {

                    pointA = new Vector2Int(roomA.x + roomA.width + 2, sharedY);
                    pointB = new Vector2Int(roomB.x - 3, sharedY);
                    roomA.hasRightConnection = true;
                    roomB.hasLeftConnection = true;
                }
                else
                {

                    pointA = new Vector2Int(roomA.x - 3, sharedY);
                    pointB = new Vector2Int(roomB.x + roomB.width + 2, sharedY);
                    roomA.hasLeftConnection = true;
                    roomB.hasRightConnection = true;
                }
            }
            else // vertical
            {


                int sharedX = (roomA.GetCenter().x + roomB.GetCenter().x) / 2;
                
                if (roomA.GetCenter().y < roomB.GetCenter().y)
                {

                    pointA = new Vector2Int(sharedX, roomA.y + roomA.height + 2);
                    pointB = new Vector2Int(sharedX, roomB.y - 3);
                    roomA.hasTopConnection = true;
                    roomB.hasBottomConnection = true;
                }
                else
                {

                    pointA = new Vector2Int(sharedX, roomA.y - 3);
                    pointB = new Vector2Int(sharedX, roomB.y + roomB.height + 2);
                    roomA.hasBottomConnection = true;
                    roomB.hasTopConnection = true;
                }
            }
            
            CreateCorridor(pointA, pointB);
        }
        
        private Vector2Int GetRoomEdgePoint(Room roomA, Room roomB)
        {
            Vector2Int centerA = roomA.GetCenter();
            Vector2Int centerB = roomB.GetCenter();
            
            int deltaX = centerB.x - centerA.x;
            int deltaY = centerB.y - centerA.y;
            
            int x = centerA.x;
            int y = centerA.y;
            

            bool preferHorizontal = Mathf.Abs(deltaX) >= Mathf.Abs(deltaY);
            

            if (preferHorizontal)
            {
                if (deltaX > 0 && !roomA.hasRightConnection)
                {

                    x = roomA.x + roomA.width + 2;
                    y = roomA.y + roomA.height / 2;
                    roomA.hasRightConnection = true;
                }
                else if (deltaX < 0 && !roomA.hasLeftConnection)
                {

                    x = roomA.x - 3;
                    y = roomA.y + roomA.height / 2;
                    roomA.hasLeftConnection = true;
                }
                else if (deltaY > 0 && !roomA.hasTopConnection)
                {

                    y = roomA.y + roomA.height + 2;
                    x = roomA.x + roomA.width / 2;
                    roomA.hasTopConnection = true;
                }
                else if (deltaY < 0 && !roomA.hasBottomConnection)
                {

                    y = roomA.y - 3;
                    x = roomA.x + roomA.width / 2;
                    roomA.hasBottomConnection = true;
                }
                else
                {

                    if (!roomA.hasRightConnection)
                    {
                        x = roomA.x + roomA.width + 2;
                        y = roomA.y + roomA.height / 2;
                        roomA.hasRightConnection = true;
                    }
                    else if (!roomA.hasLeftConnection)
                    {
                        x = roomA.x - 3;
                        y = roomA.y + roomA.height / 2;
                        roomA.hasLeftConnection = true;
                    }
                    else if (!roomA.hasTopConnection)
                    {
                        y = roomA.y + roomA.height + 2;
                        x = roomA.x + roomA.width / 2;
                        roomA.hasTopConnection = true;
                    }
                    else
                    {
                        y = roomA.y - 3;
                        x = roomA.x + roomA.width / 2;
                        roomA.hasBottomConnection = true;
                    }
                }
            }
            else
            {

                if (deltaY > 0 && !roomA.hasTopConnection)
                {

                    y = roomA.y + roomA.height + 2;
                    x = roomA.x + roomA.width / 2;
                    roomA.hasTopConnection = true;
                }
                else if (deltaY < 0 && !roomA.hasBottomConnection)
                {

                    y = roomA.y - 3;
                    x = roomA.x + roomA.width / 2;
                    roomA.hasBottomConnection = true;
                }
                else if (deltaX > 0 && !roomA.hasRightConnection)
                {

                    x = roomA.x + roomA.width + 2;
                    y = roomA.y + roomA.height / 2;
                    roomA.hasRightConnection = true;
                }
                else if (deltaX < 0 && !roomA.hasLeftConnection)
                {

                    x = roomA.x - 3;
                    y = roomA.y + roomA.height / 2;
                    roomA.hasLeftConnection = true;
                }
                else
                {

                    if (!roomA.hasTopConnection)
                    {
                        y = roomA.y + roomA.height + 2;
                        x = roomA.x + roomA.width / 2;
                        roomA.hasTopConnection = true;
                    }
                    else if (!roomA.hasBottomConnection)
                    {
                        y = roomA.y - 3;
                        x = roomA.x + roomA.width / 2;
                        roomA.hasBottomConnection = true;
                    }
                    else if (!roomA.hasRightConnection)
                    {
                        x = roomA.x + roomA.width + 2;
                        y = roomA.y + roomA.height / 2;
                        roomA.hasRightConnection = true;
                    }
                    else
                    {
                        x = roomA.x - 3;
                        y = roomA.y + roomA.height / 2;
                        roomA.hasLeftConnection = true;
                    }
                }
            }
            
            return new Vector2Int(x, y);
        }
        



        private void CreateCorridor(Vector2Int start, Vector2Int end)
        {

            corridorEntrancePositions.Add(start);
            corridorEntrancePositions.Add(end);
            

            CreateBridgeToRoom(start);
            CreateBridgeToRoom(end);
            


            int deltaX = Mathf.Abs(end.x - start.x);
            int deltaY = Mathf.Abs(end.y - start.y);
            
            if (deltaX >= deltaY)
            {

                

                int minX = Mathf.Min(start.x, end.x);
                int maxX = Mathf.Max(start.x, end.x);
                for (int x = minX; x <= maxX; x++)
                {
                    CreateCorridorTile(new Vector2Int(x, start.y));
                }
                

                int minY = Mathf.Min(start.y, end.y);
                int maxY = Mathf.Max(start.y, end.y);
                for (int y = minY; y <= maxY; y++)
                {
                    CreateCorridorTile(new Vector2Int(end.x, y));
                }
            }
            else
            {

                

                int minY = Mathf.Min(start.y, end.y);
                int maxY = Mathf.Max(start.y, end.y);
                for (int y = minY; y <= maxY; y++)
                {
                    CreateCorridorTile(new Vector2Int(start.x, y));
                }
                

                int minX = Mathf.Min(start.x, end.x);
                int maxX = Mathf.Max(start.x, end.x);
                for (int x = minX; x <= maxX; x++)
                {
                    CreateCorridorTile(new Vector2Int(x, end.y));
                }
            }
        }
        



        private void CreateBridgeToRoom(Vector2Int corridorStart)
        {

            Room nearestRoom = null;
            float minDistance = float.MaxValue;
            
            foreach (Room room in rooms)
            {
                Vector2Int center = room.GetCenter();
                float distance = Vector2Int.Distance(corridorStart, center);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestRoom = room;
                }
            }
            
            if (nearestRoom == null) return;
            

            int roomCenterY = nearestRoom.y + nearestRoom.height / 2;
            int roomCenterX = nearestRoom.x + nearestRoom.width / 2;
            

            if (Mathf.Abs(corridorStart.x - roomCenterX) < 3)
            {
                if (corridorStart.y > nearestRoom.y + nearestRoom.height)
                {

                    for (int y = nearestRoom.y + nearestRoom.height; y < corridorStart.y; y++)
                    {
                        CreateCorridorTile(new Vector2Int(corridorStart.x, y));
                    }
                }
                else if (corridorStart.y < nearestRoom.y)
                {

                    for (int y = corridorStart.y + 1; y <= nearestRoom.y; y++)
                    {
                        CreateCorridorTile(new Vector2Int(corridorStart.x, y));
                    }
                }
            }

            else if (Mathf.Abs(corridorStart.y - roomCenterY) < 3)
            {
                if (corridorStart.x > nearestRoom.x + nearestRoom.width)
                {

                    for (int x = nearestRoom.x + nearestRoom.width; x < corridorStart.x; x++)
                    {
                        CreateCorridorTile(new Vector2Int(x, corridorStart.y));
                    }
                }
                else if (corridorStart.x < nearestRoom.x)
                {

                    for (int x = corridorStart.x + 1; x <= nearestRoom.x; x++)
                    {
                        CreateCorridorTile(new Vector2Int(x, corridorStart.y));
                    }
                }
            }
        }
        



        private void CreateCorridorTile(Vector2Int pos)
        {
            Vector3Int tilePos = new Vector3Int(pos.x, pos.y, 0);
            

            if (IsInsideAnyRoom(pos))
                return;
            

            if (floorTilemap != null && floorTiles != null && floorTiles.Length > 0)
            {
                TileBase randomFloorTile = GetRandomFloorTile();
                floorTilemap.SetTile(tilePos, randomFloorTile);
                corridorPositions.Add(pos);
            }
        }
        



        private TileBase GetRandomFloorTile()
        {
            if (floorTiles == null || floorTiles.Length == 0)
                return null;
            
            return floorTiles[Random.Range(0, floorTiles.Length)];
        }
        



        private bool IsInsideAnyRoom(Vector2Int pos)
        {
            foreach (Room room in rooms)
            {
                if (pos.x >= room.x && pos.x < room.x + room.width &&
                    pos.y >= room.y && pos.y < room.y + room.height)
                {
                    return true;
                }
            }
            return false;
        }
        




        private void GenerateWalls()
        {
            if (wallTilemap == null || floorTilemap == null) return;
            
            BoundsInt bounds = floorTilemap.cellBounds;
            
            for (int x = bounds.xMin - 1; x <= bounds.xMax + 1; x++)
            {
                for (int y = bounds.yMin - 1; y <= bounds.yMax + 1; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    

                    if (floorTilemap.GetTile(pos) == null)
                    {

                        bool hasFloorNeighbor = false;
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            for (int dy = -1; dy <= 1; dy++)
                            {
                                if (dx == 0 && dy == 0) continue;
                                
                                Vector3Int neighbor = new Vector3Int(x + dx, y + dy, 0);
                                if (floorTilemap.GetTile(neighbor) != null)
                                {
                                    hasFloorNeighbor = true;
                                    break;
                                }
                            }
                            if (hasFloorNeighbor) break;
                        }
                        

                        if (hasFloorNeighbor)
                        {

                            if (wallTilemap.GetTile(pos) == null)
                            {

                                TileBase wallToUse = GetCorridorWallTile(pos);
                                if (wallToUse != null)
                                {
                                    wallTilemap.SetTile(pos, wallToUse);
                                }
                            }
                        }
                    }
                }
            }
        }
        




        private TileBase GetCorridorWallTile(Vector3Int pos)
        {

            bool hasFloorLeft = floorTilemap.GetTile(new Vector3Int(pos.x - 1, pos.y, 0)) != null;
            bool hasFloorRight = floorTilemap.GetTile(new Vector3Int(pos.x + 1, pos.y, 0)) != null;
            bool hasFloorTop = floorTilemap.GetTile(new Vector3Int(pos.x, pos.y + 1, 0)) != null;
            bool hasFloorBottom = floorTilemap.GetTile(new Vector3Int(pos.x, pos.y - 1, 0)) != null;
            

            bool hasFloorTopLeft = floorTilemap.GetTile(new Vector3Int(pos.x - 1, pos.y + 1, 0)) != null;
            bool hasFloorTopRight = floorTilemap.GetTile(new Vector3Int(pos.x + 1, pos.y + 1, 0)) != null;
            bool hasFloorBottomLeft = floorTilemap.GetTile(new Vector3Int(pos.x - 1, pos.y - 1, 0)) != null;
            bool hasFloorBottomRight = floorTilemap.GetTile(new Vector3Int(pos.x + 1, pos.y - 1, 0)) != null;
            


            

            if (hasFloorRight && hasFloorBottom && !hasFloorLeft && !hasFloorTop)
            {
                if (corridorInnerCornerTopLeftTile != null)
                    return corridorInnerCornerTopLeftTile;
            }
            

            if (hasFloorLeft && hasFloorBottom && !hasFloorRight && !hasFloorTop)
            {
                if (corridorInnerCornerTopRightTile != null)
                    return corridorInnerCornerTopRightTile;
            }
            

            if (hasFloorRight && hasFloorTop && !hasFloorLeft && !hasFloorBottom)
            {
                if (corridorInnerCornerBottomLeftTile != null)
                    return corridorInnerCornerBottomLeftTile;
            }
            

            if (hasFloorLeft && hasFloorTop && !hasFloorRight && !hasFloorBottom)
            {
                if (corridorInnerCornerBottomRightTile != null)
                    return corridorInnerCornerBottomRightTile;
            }
            


            if (hasFloorTopLeft && !hasFloorLeft && !hasFloorTop && !hasFloorRight && !hasFloorBottom)
            {
                if (corridorOuterCornerTopLeftTile != null)
                    return corridorOuterCornerTopLeftTile;
            }
            

            if (hasFloorTopRight && !hasFloorLeft && !hasFloorTop && !hasFloorRight && !hasFloorBottom)
            {
                if (corridorOuterCornerTopRightTile != null)
                    return corridorOuterCornerTopRightTile;
            }
            

            if (hasFloorBottomLeft && !hasFloorLeft && !hasFloorTop && !hasFloorRight && !hasFloorBottom)
            {
                if (corridorOuterCornerBottomLeftTile != null)
                    return corridorOuterCornerBottomLeftTile;
            }
            

            if (hasFloorBottomRight && !hasFloorLeft && !hasFloorTop && !hasFloorRight && !hasFloorBottom)
            {
                if (corridorOuterCornerBottomRightTile != null)
                    return corridorOuterCornerBottomRightTile;
            }
            


            if (hasFloorRight && !hasFloorLeft)
            {
                if (corridorWallLeftTile != null)
                    return corridorWallLeftTile;
            }
            

            if (hasFloorLeft && !hasFloorRight)
            {
                if (corridorWallRightTile != null)
                    return corridorWallRightTile;
            }
            

            if (hasFloorBottom && !hasFloorTop)
            {
                if (corridorWallTopTile != null)
                    return corridorWallTopTile;
            }
            

            if (hasFloorTop && !hasFloorBottom)
            {
                if (corridorWallBottomTile != null)
                    return corridorWallBottomTile;
            }
            


            if (hasFloorTop && (hasFloorLeft || hasFloorRight) && !hasFloorBottom && corridorCapTopTile != null)
                return corridorCapTopTile;
            

            if (hasFloorBottom && (hasFloorLeft || hasFloorRight) && !hasFloorTop && corridorCapBottomTile != null)
                return corridorCapBottomTile;
            

            if (hasFloorLeft && (hasFloorTop || hasFloorBottom) && !hasFloorRight && corridorCapLeftTile != null)
                return corridorCapLeftTile;
            

            if (hasFloorRight && (hasFloorTop || hasFloorBottom) && !hasFloorLeft && corridorCapRightTile != null)
                return corridorCapRightTile;
            


            return corridorWallLeftTile ?? corridorWallRightTile ?? corridorWallTopTile ?? corridorWallBottomTile;
        }
        
        private void PlaceDoors()
        {
            if (doorPrefab == null) return;
            
            doorWallPositions.Clear(); // Clear previous door wall positions
            
            foreach (var room in rooms)
            {

                List<Vector2Int> doorPositions = FindDoorPositions(room);
                
                foreach (var doorPos in doorPositions)
                {
                    Vector3Int tilePos = new Vector3Int(doorPos.x, doorPos.y, 0);
                    

                    if (wallTilemap != null)
                    {
                        wallTilemap.SetTile(tilePos, null);
                    }
                    
                    Vector3 worldPos = floorTilemap.CellToWorld(tilePos);
                    worldPos += new Vector3(0.5f, 0.5f, 0); // Center in tile
                    

                    bool isVerticalCorridor = IsVerticalCorridor(doorPos);
                    Quaternion rotation = isVerticalCorridor ? Quaternion.Euler(0, 0, 90) : Quaternion.identity;
                    
                    GameObject door;

                    door = Instantiate(doorPrefab, worldPos, rotation, transform);
                    

                    if (room.isBossRoom && !debugBossDoorAlwaysOpen)
                    {
                        var doorController = door.GetComponent<DoorController>();
                        if (doorController != null)
                        {
                            doorController.SetRequiresBossKey(true);
                        }
                    }
                    else if (room.isBossRoom && debugBossDoorAlwaysOpen)
                    {

                    }
                    
                    room.doors.Add(door);
                    

                    RoomSide doorSide = GetDoorRoomSide(doorPos, room);
                    

                    RegisterDoorWalls(tilePos, isVerticalCorridor, doorSide);
                }
            }
        }
        



        private RoomSide GetDoorRoomSide(Vector2Int doorPos, Room room)
        {

            if (doorPos.y == room.y + room.height)
                return RoomSide.Top;
            

            if (doorPos.y == room.y - 1)
                return RoomSide.Bottom;
            

            if (doorPos.x == room.x - 1)
                return RoomSide.Left;
            

            if (doorPos.x == room.x + room.width)
                return RoomSide.Right;
            

            return RoomSide.Top;
        }
        




        private void RegisterDoorWalls(Vector3Int doorPos, bool isVerticalCorridor, RoomSide doorSide)
        {
            if (isVerticalCorridor)
            {

                Vector3Int leftWall = new Vector3Int(doorPos.x - 1, doorPos.y, 0);
                Vector3Int rightWall = new Vector3Int(doorPos.x + 1, doorPos.y, 0);
                
                doorWallPositions.Add(leftWall);
                doorWallPositions.Add(rightWall);
                

                doorWallInfoMap[leftWall] = new DoorWallInfo(doorSide, WallDirection.Left);
                doorWallInfoMap[rightWall] = new DoorWallInfo(doorSide, WallDirection.Right);
            }
            else
            {

                Vector3Int topWall = new Vector3Int(doorPos.x, doorPos.y + 1, 0);
                Vector3Int bottomWall = new Vector3Int(doorPos.x, doorPos.y - 1, 0);
                
                doorWallPositions.Add(topWall);
                doorWallPositions.Add(bottomWall);
                

                doorWallInfoMap[topWall] = new DoorWallInfo(doorSide, WallDirection.Top);
                doorWallInfoMap[bottomWall] = new DoorWallInfo(doorSide, WallDirection.Bottom);
            }
        }
        




        private void PlaceCorridorEntranceWalls()
        {
            if (wallTilemap == null) return;
            
            foreach (var wallPos in doorWallPositions)
            {
                TileBase existingTile = wallTilemap.GetTile(wallPos);
                
                if (existingTile != null)
                {

                    TileBase replacementTile = GetDoorWallTileForPosition(wallPos);
                    
                    if (replacementTile != null)
                    {
                        wallTilemap.SetTile(wallPos, replacementTile);
                    }
                }
                else
                {
                }
            }
        }
        
        private TileBase GetDoorWallTileForPosition(Vector3Int wallPos)
        {

            if (!doorWallInfoMap.ContainsKey(wallPos))
                return null;
            
            DoorWallInfo info = doorWallInfoMap[wallPos];
            


            if (info.doorSide == RoomSide.Top)
            {
                if (info.wallDir == WallDirection.Left) return doorTopWallLeftTile;
                if (info.wallDir == WallDirection.Right) return doorTopWallRightTile;
            }
            

            if (info.doorSide == RoomSide.Bottom)
            {
                if (info.wallDir == WallDirection.Left) return doorBottomWallLeftTile;
                if (info.wallDir == WallDirection.Right) return doorBottomWallRightTile;
            }
            

            if (info.doorSide == RoomSide.Left)
            {
                if (info.wallDir == WallDirection.Top) return doorLeftWallTopTile;
                if (info.wallDir == WallDirection.Bottom) return doorLeftWallBottomTile;
            }
            

            if (info.doorSide == RoomSide.Right)
            {
                if (info.wallDir == WallDirection.Top) return doorRightWallTopTile;
                if (info.wallDir == WallDirection.Bottom) return doorRightWallBottomTile;
            }
            
            return null;
        }
        



        private bool IsVerticalCorridor(Vector2Int pos)
        {
            Vector3Int tilePos = new Vector3Int(pos.x, pos.y, 0);
            

            bool hasFloorAbove = floorTilemap.GetTile(new Vector3Int(pos.x, pos.y + 1, 0)) != null;
            bool hasFloorBelow = floorTilemap.GetTile(new Vector3Int(pos.x, pos.y - 1, 0)) != null;
            

            bool hasFloorLeft = floorTilemap.GetTile(new Vector3Int(pos.x - 1, pos.y, 0)) != null;
            bool hasFloorRight = floorTilemap.GetTile(new Vector3Int(pos.x + 1, pos.y, 0)) != null;
            

            if (hasFloorAbove || hasFloorBelow)
                return true;
            

            return false;
        }
        



        private List<Vector2Int> FindDoorPositions(Room room)
        {
            List<Vector2Int> doorPositions = new List<Vector2Int>();
            

            for (int x = room.x; x < room.x + room.width; x++)
            {
                CheckDoorPosition(new Vector2Int(x, room.y - 1), doorPositions, room);
                CheckDoorPosition(new Vector2Int(x, room.y + room.height), doorPositions, room);
            }
            
            for (int y = room.y; y < room.y + room.height; y++)
            {
                CheckDoorPosition(new Vector2Int(room.x - 1, y), doorPositions, room);
                CheckDoorPosition(new Vector2Int(room.x + room.width, y), doorPositions, room);
            }
            
            if (room.isBossRoom)
            {

            }
            
            return doorPositions;
        }
        



        private void CheckDoorPosition(Vector2Int pos, List<Vector2Int> doorPositions, Room room)
        {
            if (corridorPositions.Contains(pos))
            {
                doorPositions.Add(pos);
                if (room.isBossRoom)
                {

                }
            }
        }
        



        private void PopulateRooms()
        {
            Room bossRoom = null;
            Room startRoom = rooms.Count > 0 ? rooms[0] : null;
            

            foreach (var room in rooms)
            {
                if (room.isBossRoom)
                {
                    bossRoom = room;
                    break;
                }
            }
            

            List<Room> keyEligibleRooms = new List<Room>();
            
            for (int i = 0; i < rooms.Count; i++)
            {
                var room = rooms[i];
                

                if (room == bossRoom || room == startRoom)
                    continue;
                
                keyEligibleRooms.Add(room);
            }
            

            Room keyRoom = null;
            if (keyEligibleRooms.Count > 0)
            {
                keyRoom = keyEligibleRooms[Random.Range(0, keyEligibleRooms.Count)];
            }
            
            foreach (var room in rooms)
            {

                if (room.isBossRoom)
                    continue;
                

                float chestChance = currentLevelConfig != null ? currentLevelConfig.chestSpawnChance : 0.5f;
                int maxChests = currentLevelConfig != null ? currentLevelConfig.maxChestsPerRoom : cratesPerRoom;
                

                bool isKeyRoom = (room == keyRoom);
                int chestsSpawned = 0;
                
                for (int i = 0; i < maxChests; i++)
                {

                    bool shouldSpawn = isKeyRoom && chestsSpawned == 0;
                    

                    if (!shouldSpawn && Random.value > chestChance)
                        continue;
                    
                    Vector2Int cratePos = room.GetRandomPosition();
                    Vector3 worldPos = floorTilemap.CellToWorld(new Vector3Int(cratePos.x, cratePos.y, 0));
                    worldPos += new Vector3(0.5f, 0.5f, 0);
                    
                    if (cratePrefab != null)
                    {
                        GameObject crate = Instantiate(cratePrefab, worldPos, Quaternion.identity, transform);
                        room.crates.Add(crate);
                        chestsSpawned++;
                        

                        if (isKeyRoom && chestsSpawned == 1)
                        {
                            var crateComponent = crate.GetComponent<Items.Crate>();
                            if (crateComponent != null)
                            {
                                crateComponent.SetContainsBossKey(true);

                            }
                        }
                    }
                }
                

                for (int i = 0; i < enemySpawnPointsPerRoom; i++)
                {
                    Vector2Int spawnPos = room.GetRandomPosition();
                    Vector3 worldPos = floorTilemap.CellToWorld(new Vector3Int(spawnPos.x, spawnPos.y, 0));
                    worldPos += new Vector3(0.5f, 0.5f, 0);
                    
                    if (enemySpawnPointPrefab != null)
                    {
                        GameObject spawnPoint = Instantiate(enemySpawnPointPrefab, worldPos, Quaternion.identity, transform);
                        room.enemySpawnPoints.Add(spawnPoint);
                    }
                }
            }
        }
        



        private void PlacePlayer()
        {
            if (rooms.Count == 0) return;
            

            Room centerRoom = roomGrid[1, 1];
            
            if (centerRoom == null)
            {

                return;
            }
            
            Vector2Int spawnPos = centerRoom.GetCenter();
            Vector3 worldPos = floorTilemap.CellToWorld(new Vector3Int(spawnPos.x, spawnPos.y, 0));
            worldPos += new Vector3(0.5f, 0.5f, 0);
            

            var player = FindFirstObjectByType<Controllers.PlayerController>();
            if (player != null)
            {
                player.transform.position = worldPos;

            }
            else if (playerSpawnPoint != null)
            {
                playerSpawnPoint.position = worldPos;

            }
        }
        



        public void RegenerateDungeon()
        {
            GenerateDungeon();
        }
        



        public List<Room> GetRooms()
        {
            return rooms;
        }
    }
}
