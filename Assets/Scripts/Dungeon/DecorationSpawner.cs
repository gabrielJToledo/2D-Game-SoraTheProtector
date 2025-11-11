using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace SoraTheProtector.Dungeon
{





    public class DecorationSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Tilemap floorTilemap;
        [SerializeField] private Transform decorationParent; // Parent para organizar hierarchy
        
        [Header("Spawn Settings")]
        [SerializeField] private float wallDecorationOffset = 0.5f; // Distância da parede
        [SerializeField] private float minDistanceBetweenDecorations = 1.5f;
        [SerializeField] private float safeZoneRadius = 2f; // Raio ao redor de portas/baús
        
        private List<Vector3> occupiedPositions = new List<Vector3>();
        



        public void SpawnDecorationsInRoom(Room room, Data.DecorationType[] decorationTypes, int count, List<GameObject> doorsAndChests)
        {
            if (decorationTypes == null || decorationTypes.Length == 0)
            {

                return;
            }
            

            
            occupiedPositions.Clear();
            

            RegisterOccupiedPositions(room, doorsAndChests);
            
            int spawnedCount = 0;
            int attempts = 0;
            int maxAttempts = count * 10; // Evita loop infinito
            
            while (spawnedCount < count && attempts < maxAttempts)
            {
                attempts++;
                

                Data.DecorationType decorationType = ChooseRandomDecorationType(decorationTypes);
                
                if (decorationType == null)
                {

                    continue;
                }
                
                if (decorationType.prefab == null)
                {

                    continue;
                }
                

                Vector3 spawnPosition;
                Quaternion spawnRotation;
                
                if (decorationType.placement == Data.DecorationPlacement.Wall)
                {
                    if (TryGetWallPosition(room, decorationType.allowedWalls, out spawnPosition, out spawnRotation))
                    {

                        SpawnDecoration(decorationType, spawnPosition, spawnRotation);
                        spawnedCount++;
                    }
                    else
                    {

                    }
                }
                else // Floor
                {
                    if (TryGetFloorPosition(room, out spawnPosition))
                    {
                        spawnRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

                        SpawnDecoration(decorationType, spawnPosition, spawnRotation);
                        spawnedCount++;
                    }
                    else
                    {

                    }
                }
            }
            
            if (spawnedCount < count)
            {

            }
            else
            {

            }
        }
        



        private void RegisterOccupiedPositions(Room room, List<GameObject> doorsAndChests)
        {

            Vector3 centerPos = new Vector3(
                room.x + room.width / 2f,
                room.y + room.height / 2f,
                0
            );
            occupiedPositions.Add(centerPos);
            

            if (doorsAndChests != null)
            {
                foreach (var obj in doorsAndChests)
                {
                    if (obj != null)
                        occupiedPositions.Add(obj.transform.position);
                }
            }
        }
        



        private Data.DecorationType ChooseRandomDecorationType(Data.DecorationType[] types)
        {

            List<Data.DecorationType> validTypes = new List<Data.DecorationType>();
            
            foreach (var type in types)
            {
                if (Random.value <= type.spawnChance)
                {
                    validTypes.Add(type);
                }
            }
            
            if (validTypes.Count == 0)
                return null;
            
            return validTypes[Random.Range(0, validTypes.Count)];
        }
        



        private bool TryGetWallPosition(Room room, Data.WallSide allowedWalls, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            

            List<int> validWalls = new List<int>();
            if ((allowedWalls & Data.WallSide.Top) != 0) validWalls.Add(0);
            if ((allowedWalls & Data.WallSide.Bottom) != 0) validWalls.Add(1);
            if ((allowedWalls & Data.WallSide.Left) != 0) validWalls.Add(2);
            if ((allowedWalls & Data.WallSide.Right) != 0) validWalls.Add(3);
            
            if (validWalls.Count == 0)
            {

                return false;
            }
            

            int wall = validWalls[Random.Range(0, validWalls.Count)];
            
            float x = 0, y = 0;
            
            switch (wall)
            {
                case 0: // Top wall
                    x = Random.Range(room.x + 2, room.x + room.width - 2);
                    y = room.y + room.height - 1 - wallDecorationOffset; // -1 para entrar na parede
                    rotation = Quaternion.Euler(0, 0, 0);
                    break;
                    
                case 1: // Bottom wall
                    x = Random.Range(room.x + 2, room.x + room.width - 2);
                    y = room.y + 1 + wallDecorationOffset; // +1 para entrar na parede
                    rotation = Quaternion.Euler(0, 0, 180);
                    break;
                    
                case 2: // Left wall
                    x = room.x + 1 + wallDecorationOffset; // +1 para entrar na parede
                    y = Random.Range(room.y + 2, room.y + room.height - 2);
                    rotation = Quaternion.Euler(0, 0, 90);
                    break;
                    
                case 3: // Right wall
                    x = room.x + room.width - 1 - wallDecorationOffset; // -1 para entrar na parede
                    y = Random.Range(room.y + 2, room.y + room.height - 2);
                    rotation = Quaternion.Euler(0, 0, -90);
                    break;
            }
            
            position = new Vector3(x, y, 0);
            

            return !IsTooCloseToOccupied(position);
        }
        



        private bool TryGetFloorPosition(Room room, out Vector3 position)
        {

            float x = Random.Range(room.x + 2, room.x + room.width - 2);
            float y = Random.Range(room.y + 2, room.y + room.height - 2);
            
            position = new Vector3(x, y, 0);
            

            return !IsTooCloseToOccupied(position);
        }
        



        private bool IsTooCloseToOccupied(Vector3 position)
        {
            foreach (var occupied in occupiedPositions)
            {
                if (Vector3.Distance(position, occupied) < safeZoneRadius)
                    return true;
            }
            

            foreach (var decorationPos in occupiedPositions)
            {
                if (Vector3.Distance(position, decorationPos) < minDistanceBetweenDecorations)
                    return true;
            }
            
            return false;
        }
        



        private void SpawnDecoration(Data.DecorationType decorationType, Vector3 position, Quaternion rotation)
        {
            GameObject decoration = Instantiate(decorationType.prefab, position, rotation, decorationParent);
            

            var spriteRenderer = decoration.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {

                string layerName = string.IsNullOrEmpty(decorationType.sortingLayerName) ? "Items" : decorationType.sortingLayerName;
                spriteRenderer.sortingLayerName = layerName;
                

                int baseOrder = Mathf.RoundToInt(-position.y * 100);
                spriteRenderer.sortingOrder = baseOrder + decorationType.sortingOrderOffset;
                

            }
            

            occupiedPositions.Add(position);
        }
        



        public void ClearDecorations()
        {
            if (decorationParent != null)
            {
                foreach (Transform child in decorationParent)
                {
                    Destroy(child.gameObject);
                }
            }
            
            occupiedPositions.Clear();
        }
    }
}
