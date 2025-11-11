using UnityEngine;
using SoraTheProtector.Data;

namespace SoraTheProtector.Items
{




    public class WeaponSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Dungeon.DungeonGenerator dungeonGenerator;
        
        [Header("Weapon Pickup")]
        [SerializeField] private GameObject weaponPickupPrefab;
        
        [Header("Available Weapons (Fallback - usar LevelConfig)")]
        [SerializeField] private WeaponData[] availableWeapons;
        
        [Header("Spawn Settings")]
        [SerializeField] private int weaponsPerRoom = 1;
        [SerializeField] private bool spawnOnStart = true;
        [SerializeField] private bool spawnInStartingRoom = false;
        
        private bool hasSpawned = false;
        private Data.LevelConfig currentLevelConfig; // Config do nível atual
        



        public void SetCurrentLevelConfig(Data.LevelConfig config)
        {
            currentLevelConfig = config;
            hasSpawned = false; // Reset para spawnar armas do novo nível
            
            if (config != null)
            {

            }
        }
        
        private void Update()
        {

            if (!hasSpawned && spawnOnStart)
            {

                if (dungeonGenerator == null)
                {
                    dungeonGenerator = FindFirstObjectByType<Dungeon.DungeonGenerator>();
                }
                

                if (dungeonGenerator != null)
                {
                    var rooms = dungeonGenerator.GetRooms();
                    

                    if (rooms != null && rooms.Count > 0)
                    {
                        SpawnWeaponsInRooms();
                        hasSpawned = true;
                    }
                }
            }
        }
        



        public void SpawnWeaponsInRooms()
        {
            if (weaponPickupPrefab == null)
            {

                return;
            }
            
            if (availableWeapons == null || availableWeapons.Length == 0)
            {

                return;
            }
            
            if (dungeonGenerator == null)
            {

                return;
            }
            

            var rooms = dungeonGenerator.GetRooms();
            

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            int playerRoomIndex = -1;
            
            if (player != null && !spawnInStartingRoom)
            {
                playerRoomIndex = GetPlayerRoomIndex(player.transform.position, rooms);
            }
            

            for (int i = 0; i < rooms.Count; i++)
            {

                if (!spawnInStartingRoom && i == playerRoomIndex)
                {
                    continue;
                }
                
                SpawnWeaponsInRoom(rooms[i]);
            }
            

        }
        



        private void SpawnWeaponsInRoom(Dungeon.Room room)
        {

            WeaponData[] weaponPool = currentLevelConfig != null ? currentLevelConfig.weaponPool : availableWeapons;
            
            if (weaponPool == null || weaponPool.Length == 0)
            {

                return;
            }
            
            for (int i = 0; i < weaponsPerRoom; i++)
            {

                float randomX = Random.Range(room.x + 1, room.x + room.width - 1);
                float randomY = Random.Range(room.y + 1, room.y + room.height - 1);
                Vector3 spawnPosition = new Vector3(randomX, randomY, 0);
                

                GameObject pickupObj = Instantiate(weaponPickupPrefab, spawnPosition, Quaternion.identity);
                

                WeaponPickup pickup = pickupObj.GetComponent<WeaponPickup>();
                if (pickup != null)
                {
                    WeaponData randomWeapon = weaponPool[Random.Range(0, weaponPool.Length)];
                    pickup.SetWeaponData(randomWeapon);
                }
            }
        }
        



        private int GetPlayerRoomIndex(Vector3 playerPosition, System.Collections.Generic.List<Dungeon.Room> rooms)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                Dungeon.Room room = rooms[i];
                

                if (playerPosition.x >= room.x && playerPosition.x < room.x + room.width &&
                    playerPosition.y >= room.y && playerPosition.y < room.y + room.height)
                {
                    return i;
                }
            }
            
            return -1; // Player não está em nenhuma sala (está em corredor)
        }
        




        public void SpawnWeapon(WeaponData weaponData, Vector3 position)
        {
            if (weaponPickupPrefab == null || weaponData == null) return;
            
            GameObject pickupObj = Instantiate(weaponPickupPrefab, position, Quaternion.identity);
            WeaponPickup pickup = pickupObj.GetComponent<WeaponPickup>();
            
            if (pickup != null)
            {
                pickup.SetWeaponData(weaponData);
            }
        }
        



        public void ManualSpawnWeapons()
        {
            if (!hasSpawned)
            {
                SpawnWeaponsInRooms();
                hasSpawned = true;
            }
        }
    }
}
