using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SoraTheProtector.Managers;

namespace SoraTheProtector.UI
{



    public class HomeScreenUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button unlockedPowersButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button quitButton;
        
        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        
        [Header("Title")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private string gameTitle = "SORA THE PROTECTOR";
        
        private void Start()
        {

            if (startGameButton != null)
                startGameButton.onClick.AddListener(OnStartGameClicked);
            
            if (unlockedPowersButton != null)
                unlockedPowersButton.onClick.AddListener(OnUnlockedPowersClicked);
            
            if (optionsButton != null)
                optionsButton.onClick.AddListener(OnOptionsClicked);
            
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);
            

            if (titleText != null)
                titleText.text = gameTitle;
            

            AudioManager.Instance?.PlayMenuMusic();
        }
        
        private void OnDestroy()
        {

            if (startGameButton != null)
                startGameButton.onClick.RemoveListener(OnStartGameClicked);
            
            if (unlockedPowersButton != null)
                unlockedPowersButton.onClick.RemoveListener(OnUnlockedPowersClicked);
            
            if (optionsButton != null)
                optionsButton.onClick.RemoveListener(OnOptionsClicked);
            
            if (quitButton != null)
                quitButton.onClick.RemoveListener(OnQuitClicked);
        }
        
        private void OnStartGameClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.OnStartGameButton();
        }
        
        private void OnUnlockedPowersClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowUnlockedPowers();
        }
        
        private void OnOptionsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowOptions();
        }
        
        private void OnQuitClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.OnQuitButton();
        }
    }
}
