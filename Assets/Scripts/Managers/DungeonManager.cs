using UnityEngine;
using System.Collections;

namespace SoraTheProtector.Managers
{





    public class DungeonManager : MonoBehaviour
    {
        public static DungeonManager Instance { get; private set; }
        
        [Header("Level Configurations")]
        [Tooltip("Array de configurações de nível (Level 1, 2, 3...). Ordem = ordem dos níveis.")]
        [SerializeField] private Data.LevelConfig[] levelConfigs;
        
        [Header("References")]
        [SerializeField] private Dungeon.DungeonGenerator dungeonGenerator;
        [SerializeField] private Enemies.EnemySpawner enemySpawner;
        [SerializeField] private Items.WeaponSpawner weaponSpawner;
        [SerializeField] private Dungeon.DecorationSpawner decorationSpawner;
        
        [Header("Portal")]
        [SerializeField] private GameObject portalPrefab;
        [SerializeField] private float portalSpawnDelay = 2f; // Delay após morte do boss
        
        [Header("Player")]
        [SerializeField] private Controllers.PlayerController player;
        
        [Header("Transition")]
        [SerializeField] private float levelTransitionDelay = 1.5f;
        [SerializeField] private bool fadeTransition = true;
        
        private int currentLevelIndex = 0; // 0 = Level 1, 1 = Level 2, etc.
        private GameObject activePortal;
        private bool isTransitioning = false;
        
        private void Awake()
        {

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
        }
        
        private void Start()
        {

            if (levelConfigs == null || levelConfigs.Length == 0)
            {

                return;
            }
            

            if (dungeonGenerator == null)
                dungeonGenerator = FindFirstObjectByType<Dungeon.DungeonGenerator>();
            
            if (enemySpawner == null)
                enemySpawner = FindFirstObjectByType<Enemies.EnemySpawner>();
            
            if (weaponSpawner == null)
                weaponSpawner = FindFirstObjectByType<Items.WeaponSpawner>();
            
            if (decorationSpawner == null)
                decorationSpawner = FindFirstObjectByType<Dungeon.DecorationSpawner>();
            
            if (player == null)
                player = FindFirstObjectByType<Controllers.PlayerController>();
            

            GenerateCurrentLevel();
        }
        



        public void GenerateCurrentLevel()
        {
            if (currentLevelIndex >= levelConfigs.Length)
            {

                currentLevelIndex = levelConfigs.Length - 1;
            }
            
            Data.LevelConfig config = levelConfigs[currentLevelIndex];
            

            

            if (dungeonGenerator != null)
            {
                dungeonGenerator.GenerateWithConfig(config);
            }
            else
            {

            }
            

            if (enemySpawner != null)
                enemySpawner.SetCurrentLevelConfig(config);
            
            if (weaponSpawner != null)
                weaponSpawner.SetCurrentLevelConfig(config);
        }
        



        public void OnBossDefeated(Vector3 bossPosition)
        {

            
            if (portalPrefab == null)
            {

                return;
            }
            

            

            StartCoroutine(SpawnPortalAfterDelay(bossPosition));
        }
        



        private IEnumerator SpawnPortalAfterDelay(Vector3 position)
        {

            yield return new WaitForSeconds(portalSpawnDelay);
            
            if (portalPrefab == null)
            {

                yield break;
            }
            

            

            activePortal = Instantiate(portalPrefab, position, Quaternion.identity);
            

            

            var portalHandler = activePortal.GetComponent<Dungeon.PortalHandler>();
            if (portalHandler != null)
            {

                portalHandler.PlaySpawnAnimation(position);
            }
            else
            {

            }
            

        }
        



        public void LoadNextLevel()
        {
            if (isTransitioning)
            {

                return;
            }
            
            isTransitioning = true;
            

            if (player != null && player.HasBossKey())
            {
                player.RemoveBossKey();
            }
            
            StartCoroutine(TransitionToNextLevel());
        }
        



        private IEnumerator TransitionToNextLevel()
        {

            if (fadeTransition)
            {

            }
            
            yield return new WaitForSeconds(levelTransitionDelay);
            

            if (activePortal != null)
                Destroy(activePortal);
            

            currentLevelIndex++;
            

            if (currentLevelIndex >= levelConfigs.Length)
            {


                currentLevelIndex = levelConfigs.Length - 1; // Loop no último nível
            }
            

            GenerateCurrentLevel();
            

            
            isTransitioning = false;
        }
        



        public void ResetToFirstLevel()
        {
            currentLevelIndex = 0;
            isTransitioning = false;
            
            if (activePortal != null)
                Destroy(activePortal);
            
            GenerateCurrentLevel();
        }
        



        public int GetCurrentLevel()
        {
            return currentLevelIndex + 1;
        }
        



        public Data.LevelConfig GetCurrentLevelConfig()
        {
            if (currentLevelIndex >= 0 && currentLevelIndex < levelConfigs.Length)
                return levelConfigs[currentLevelIndex];
            
            return null;
        }
        



        public string GetCurrentLevelName()
        {
            var config = GetCurrentLevelConfig();
            return config != null ? config.levelName : "Unknown";
        }
    }
}
