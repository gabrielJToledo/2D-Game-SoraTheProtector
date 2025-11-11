using UnityEngine;
using UnityEngine.SceneManagement;

namespace SoraTheProtector.UI
{



    public class PauseMenu : MonoBehaviour
    {
        [Header("Menu Panels")]
        [SerializeField] private GameObject pauseMenuPanel;
        
        [Header("Settings")]
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
        
        private bool isPaused = false;
        
        private void Start()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }
            
            Resume();
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(pauseKey))
            {
                if (isPaused)
                {
                    Resume();
                }
                else
                {
                    Pause();
                }
            }
        }
        
        public void Pause()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(true);
            }
            
            Time.timeScale = 0f;
            isPaused = true;
        }
        
        public void Resume()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }
            
            Time.timeScale = 1f;
            isPaused = false;
        }
        
        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        public void QuitToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("HomeScreen");
        }
        
        public void QuitGame()
        {
            Time.timeScale = 1f;
            
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        
        public bool IsPaused()
        {
            return isPaused;
        }
        
        public void TogglePause()
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
}
