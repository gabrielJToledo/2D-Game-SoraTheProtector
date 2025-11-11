using UnityEngine;
using UnityEngine.SceneManagement;
using SoraTheProtector.Data;

namespace SoraTheProtector.Managers
{




    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.Menu;
        
        [Header("Player Reference")]
        [SerializeField] private GameObject playerPrefab;
        private GameObject playerInstance;
        
        [Header("Scene Names")]
        [SerializeField] private string homeSceneName = "HomeScreen";
        [SerializeField] private string gameSceneName = "GameScene";
        

        public System.Action<GameState> OnGameStateChanged;
        public System.Action OnPlayerDeath;
        
        private void Awake()
        {

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        private void Start()
        {

            AudioManager.Instance?.Initialize();
            SaveSystem.Instance?.LoadSettings();
        }
        



        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;
            
            currentState = newState;
            OnGameStateChanged?.Invoke(newState);
            

            switch (newState)
            {
                case GameState.Menu:
                    Time.timeScale = 1f;
                    break;
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 0f;
                    OnPlayerDeath?.Invoke();
                    break;
            }
        }
        



        public void StartNewGame()
        {
            SetGameState(GameState.Loading);
            SceneManager.LoadScene(gameSceneName);
            SetGameState(GameState.Playing);
        }
        



        public void ReturnToHome()
        {
            SetGameState(GameState.Menu);
            
            if (playerInstance != null)
            {
                Destroy(playerInstance);
            }
            
            SceneManager.LoadScene(homeSceneName);
        }
        



        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                SetGameState(GameState.Paused);
                UIManager.Instance?.ShowPauseMenu();
            }
        }
        



        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                SetGameState(GameState.Playing);
                UIManager.Instance?.HidePauseMenu();
            }
        }
        



        public void PlayerDied()
        {
            SetGameState(GameState.GameOver);
            UIManager.Instance?.ShowGameOverScreen();
        }
        



        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            SetGameState(GameState.Playing);
        }
        



        public void QuitGame()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        
        public GameState GetCurrentState() => currentState;
    }
    



    public enum GameState
    {
        Menu,       // Home screen or menus
        Loading,    // Loading scene/assets
        Playing,    // Active gameplay
        Paused,     // Game paused
        GameOver    // Player died
    }
}
