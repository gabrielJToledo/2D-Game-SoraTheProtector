using UnityEngine;
using System.Collections.Generic;

namespace SoraTheProtector.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Dungeon.DungeonGenerator dungeonGenerator;
        [SerializeField] private GameObject player;
        
        [Header("Enemy Prefabs (Fallback - usar LevelConfig)")]
        [SerializeField] private GameObject[] enemyPrefabs;
        
        [Header("Boss Settings (Fallback - usar LevelConfig)")]
        [SerializeField] private GameObject bossPrefab;
        
        [Header("Spawn Settings (Fallback - usar LevelConfig)")]
        [SerializeField] private int enemiesPerRoom = 3;
        [SerializeField] private int enemiesPerBossRoom = 12;
        
        private bool roomsLogged = false;
        private Data.LevelConfig currentLevelConfig; // Config do nível atual
        



        public void SetCurrentLevelConfig(Data.LevelConfig config)
        {
            currentLevelConfig = config;
            roomsLogged = false; // Reset para spawnar inimigos do novo nível
            
            if (config != null)
            {

            }
        }
        
        private void Update()
        {
            if (dungeonGenerator == null)
            {
                dungeonGenerator = FindFirstObjectByType<Dungeon.DungeonGenerator>();
            }
            
            if (dungeonGenerator == null) return;
            
            List<Dungeon.Room> rooms = dungeonGenerator.GetRooms();
            
            if (rooms == null || rooms.Count == 0) return;
            
            if (!roomsLogged)
            {
                roomsLogged = true;
                
                if (player == null)
                {

                    return;
                }
                
                int playerRoomIndex = GetPlayerRoomIndex(player.transform.position, rooms);
                
                for (int i = 0; i < rooms.Count; i++)
                {
                    Dungeon.Room room = rooms[i];
                    
                    if (i == playerRoomIndex)
                    {

                        continue;
                    }
                    

                    if (room.isBossRoom)
                    {
                        SpawnBossRoom(room);

                    }
                    else
                    {
                        SpawnEnemiesInRoom(room);

                    }
                }
            }
        }
        




        private void SpawnBossRoom(Dungeon.Room room)
        {

            GameObject[] enemiesToSpawn = currentLevelConfig != null ? currentLevelConfig.enemyPrefabs : enemyPrefabs;
            GameObject bossToSpawn = currentLevelConfig != null ? currentLevelConfig.bossPrefab : bossPrefab;
            int enemyCount = currentLevelConfig != null ? currentLevelConfig.enemiesPerBossRoom : enemiesPerBossRoom;
            
            if (enemiesToSpawn == null || enemiesToSpawn.Length == 0)
            {

                return;
            }
            

            if (bossToSpawn != null)
            {
                Vector3 bossPosition = new Vector3(
                    room.x + room.width / 2f,
                    room.y + room.height / 2f,
                    0
                );
                GameObject boss = Instantiate(bossToSpawn, bossPosition, Quaternion.identity);
                

                ApplyDifficultyMultiplier(boss);
            }
            else
            {

            }
            

            for (int i = 0; i < enemyCount; i++)
            {
                Vector3 spawnPosition = GetBossRoomEnemyPosition(room);
                

                GameObject randomEnemyPrefab = enemiesToSpawn[Random.Range(0, enemiesToSpawn.Length)];
                GameObject enemy = Instantiate(randomEnemyPrefab, spawnPosition, Quaternion.identity);
                

                ApplyDifficultyMultiplier(enemy);
            }
        }
        



        private Vector3 GetBossRoomEnemyPosition(Dungeon.Room room)
        {
            Vector2 centerPos = new Vector2(room.x + room.width / 2f, room.y + room.height / 2f);
            float minDistanceFromBoss = 3f; // Distância mínima do boss
            
            Vector3 spawnPosition;
            int attempts = 0;
            int maxAttempts = 20;
            
            do
            {
                float randomX = Random.Range(room.x + 2, room.x + room.width - 2);
                float randomY = Random.Range(room.y + 2, room.y + room.height - 2);
                spawnPosition = new Vector3(randomX, randomY, 0);
                attempts++;
            }
            while (Vector2.Distance(spawnPosition, centerPos) < minDistanceFromBoss && attempts < maxAttempts);
            
            return spawnPosition;
        }
        
        private void SpawnEnemiesInRoom(Dungeon.Room room)
        {

            GameObject[] enemiesToSpawn = currentLevelConfig != null ? currentLevelConfig.enemyPrefabs : enemyPrefabs;
            int enemyCount = currentLevelConfig != null ? currentLevelConfig.enemiesPerRoom : enemiesPerRoom;
            
            if (enemiesToSpawn == null || enemiesToSpawn.Length == 0)
            {

                return;
            }
            
            for (int i = 0; i < enemyCount; i++)
            {
                float randomX = Random.Range(room.x + 1, room.x + room.width - 1);
                float randomY = Random.Range(room.y + 1, room.y + room.height - 1);
                Vector3 spawnPosition = new Vector3(randomX, randomY, 0);
                
                GameObject randomEnemyPrefab = enemiesToSpawn[Random.Range(0, enemiesToSpawn.Length)];
                GameObject enemy = Instantiate(randomEnemyPrefab, spawnPosition, Quaternion.identity);
                

                ApplyDifficultyMultiplier(enemy);
            }
        }
        



        private void ApplyDifficultyMultiplier(GameObject enemy)
        {
            if (currentLevelConfig == null || currentLevelConfig.difficultyMultiplier <= 1f)
                return;
            
            var baseEnemy = enemy.GetComponent<BaseEnemy>();
            if (baseEnemy != null)
            {

                var type = typeof(BaseEnemy);
                var maxHealthField = type.GetField("maxHealth", 
                    System.Reflection.BindingFlags.NonPublic | 
                    System.Reflection.BindingFlags.Instance);
                var currentHealthField = type.GetField("currentHealth", 
                    System.Reflection.BindingFlags.NonPublic | 
                    System.Reflection.BindingFlags.Instance);
                
                if (maxHealthField != null && currentHealthField != null)
                {
                    int originalMaxHealth = (int)maxHealthField.GetValue(baseEnemy);
                    int newMaxHealth = Mathf.RoundToInt(originalMaxHealth * currentLevelConfig.difficultyMultiplier);
                    
                    maxHealthField.SetValue(baseEnemy, newMaxHealth);
                    currentHealthField.SetValue(baseEnemy, newMaxHealth);
                }
            }
        }
        
        private int GetPlayerRoomIndex(Vector3 playerPosition, List<Dungeon.Room> rooms)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                Dungeon.Room room = rooms[i];
                if (playerPosition.x >= room.x && 
                    playerPosition.x < room.x + room.width &&
                    playerPosition.y >= room.y && 
                    playerPosition.y < room.y + room.height)
                {
                    return i;
                }
            }
            
            return -1;
        }
    }
}
