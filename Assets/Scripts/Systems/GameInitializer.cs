using UnityEngine;
using SoraTheProtector.Managers;

namespace SoraTheProtector.Systems
{





    public class GameInitializer : MonoBehaviour
    {
        [Header("Manager Prefabs (Optional)")]
        [SerializeField] private GameObject gameManagerPrefab;
        [SerializeField] private GameObject audioManagerPrefab;
        [SerializeField] private GameObject saveSystemPrefab;
        [SerializeField] private GameObject uiManagerPrefab;
        
        [Header("Settings")]
        [SerializeField] private bool autoInitialize = true;
        [SerializeField] private bool createMissingManagers = true;
        
        private void Awake()
        {
            if (autoInitialize)
            {
                Initialize();
            }
        }
        



        public void Initialize()
        {

            

            if (createMissingManagers)
            {
                EnsureManagerExists<GameManager>("GameManager", gameManagerPrefab);
                EnsureManagerExists<AudioManager>("AudioManager", audioManagerPrefab);
                EnsureManagerExists<SaveSystem>("SaveSystem", saveSystemPrefab);

            }
            

            if (SaveSystem.Instance != null)
            {
                SaveSystem.Instance.LoadSettings();
                SaveSystem.Instance.LoadUnlockedPowers();

            }
            

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Initialize();

            }
            

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGameState(GameState.Menu);

            }
            

        }
        



        private void EnsureManagerExists<T>(string managerName, GameObject prefab) where T : MonoBehaviour
        {
            T manager = FindObjectOfType<T>();
            
            if (manager == null)
            {

                
                if (prefab != null)
                {
                    GameObject managerObj = Instantiate(prefab);
                    managerObj.name = managerName;

                }
                else
                {
                    GameObject managerObj = new GameObject(managerName);
                    managerObj.AddComponent<T>();

                }
            }
            else
            {

            }
        }
    }
}
