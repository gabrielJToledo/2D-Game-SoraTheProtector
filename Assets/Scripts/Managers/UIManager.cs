using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SoraTheProtector.Managers
{




    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        
        [Header("Canvas Groups")]
        [SerializeField] private CanvasGroup homeScreenGroup;
        [SerializeField] private CanvasGroup gameHUDGroup;
        [SerializeField] private CanvasGroup statsPanelGroup;
        [SerializeField] private CanvasGroup pauseMenuGroup;
        [SerializeField] private CanvasGroup gameOverGroup;
        [SerializeField] private CanvasGroup unlockedPowersGroup;
        [SerializeField] private CanvasGroup optionsGroup;
        
        [Header("Stats Panel Elements")]
        [SerializeField] private TextMeshProUGUI strengthText;
        [SerializeField] private TextMeshProUGUI agilityText;
        [SerializeField] private TextMeshProUGUI magicText;
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private Image weaponIcon;
        
        [Header("HUD Elements")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;
        
        [Header("Weapon Pickup Notification")]
        [SerializeField] private GameObject weaponPickupNotification;
        [SerializeField] private TextMeshProUGUI pickupWeaponName;
        [SerializeField] private Image pickupWeaponIcon;
        [SerializeField] private float notificationDuration = 2f;
        
        private bool isStatsPanelOpen = false;
        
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

            HideAllPanels();
            
            if (weaponPickupNotification != null)
                weaponPickupNotification.SetActive(false);
        }
        



        private void HideAllPanels()
        {
            SetCanvasGroupActive(statsPanelGroup, false);
            SetCanvasGroupActive(pauseMenuGroup, false);
            SetCanvasGroupActive(gameOverGroup, false);
            SetCanvasGroupActive(unlockedPowersGroup, false);
            SetCanvasGroupActive(optionsGroup, false);
        }
        



        public void ShowHomeScreen()
        {
            HideAllPanels();
            SetCanvasGroupActive(homeScreenGroup, true);
            SetCanvasGroupActive(gameHUDGroup, false);
        }
        



        public void ShowGameHUD()
        {
            SetCanvasGroupActive(homeScreenGroup, false);
            SetCanvasGroupActive(gameHUDGroup, true);
        }
        



        public void ToggleStatsPanel()
        {
            isStatsPanelOpen = !isStatsPanelOpen;
            SetCanvasGroupActive(statsPanelGroup, isStatsPanelOpen);
            AudioManager.Instance?.PlayButtonClick();
        }
        



        public void UpdateStatsPanel(Data.PlayerStats stats, Data.WeaponData currentWeapon)
        {
            if (strengthText != null)
                strengthText.text = $"Strength: {stats.strength}";
            
            if (agilityText != null)
                agilityText.text = $"Agility: {stats.agility}";
            
            if (magicText != null)
                magicText.text = $"Magic: {stats.magic}";
            
            if (currentWeapon != null)
            {
                if (weaponNameText != null)
                    weaponNameText.text = currentWeapon.weaponName;
                
                if (weaponIcon != null)
                    weaponIcon.sprite = currentWeapon.weaponSprite;
            }
            else
            {
                if (weaponNameText != null)
                    weaponNameText.text = "No Weapon";
                
                if (weaponIcon != null)
                    weaponIcon.sprite = null;
            }
        }
        



        public void UpdateHealthBar(int currentHealth, int maxHealth)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = maxHealth;
                healthBar.value = currentHealth;
            }
            
            if (healthText != null)
                healthText.text = $"{currentHealth}/{maxHealth}";
        }
        



        public void ShowWeaponPickupNotification(Data.WeaponData weapon)
        {
            if (weaponPickupNotification == null || weapon == null) return;
            
            if (pickupWeaponName != null)
                pickupWeaponName.text = weapon.weaponName;
            
            if (pickupWeaponIcon != null)
            {
                pickupWeaponIcon.sprite = weapon.weaponSprite;
                pickupWeaponIcon.color = weapon.GetRarityColor();
            }
            
            weaponPickupNotification.SetActive(true);
            CancelInvoke(nameof(HideWeaponPickupNotification));
            Invoke(nameof(HideWeaponPickupNotification), notificationDuration);
        }
        



        private void HideWeaponPickupNotification()
        {
            if (weaponPickupNotification != null)
                weaponPickupNotification.SetActive(false);
        }
        



        public void ShowPauseMenu()
        {
            SetCanvasGroupActive(pauseMenuGroup, true);
        }
        



        public void HidePauseMenu()
        {
            SetCanvasGroupActive(pauseMenuGroup, false);
        }
        



        public void ShowGameOverScreen()
        {
            SetCanvasGroupActive(gameOverGroup, true);
        }
        



        public void ShowUnlockedPowers()
        {
            SetCanvasGroupActive(unlockedPowersGroup, true);
            AudioManager.Instance?.PlayButtonClick();
        }
        



        public void HideUnlockedPowers()
        {
            SetCanvasGroupActive(unlockedPowersGroup, false);
            AudioManager.Instance?.PlayButtonClick();
        }
        



        public void ShowOptions()
        {
            SetCanvasGroupActive(optionsGroup, true);
            AudioManager.Instance?.PlayButtonClick();
        }
        



        public void HideOptions()
        {
            SetCanvasGroupActive(optionsGroup, false);
            AudioManager.Instance?.PlayButtonClick();
        }
        



        private void SetCanvasGroupActive(CanvasGroup group, bool active)
        {
            if (group == null) return;
            
            group.alpha = active ? 1f : 0f;
            group.interactable = active;
            group.blocksRaycasts = active;
        }
        

        public void OnStartGameButton()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.StartNewGame();
        }
        
        public void OnResumeButton()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.ResumeGame();
        }
        
        public void OnRestartButton()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.RestartGame();
        }
        
        public void OnHomeButton()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.ReturnToHome();
        }
        
        public void OnQuitButton()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.QuitGame();
        }
    }
}
