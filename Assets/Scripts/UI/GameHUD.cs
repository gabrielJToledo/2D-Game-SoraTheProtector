using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SoraTheProtector.UI
{



    public class GameHUD : MonoBehaviour
    {
        [Header("Health Display")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private Image healthFillImage;
        [SerializeField] private Gradient healthGradient;
        
        [Header("Buttons")]
        [SerializeField] private Button statsButton;
        [SerializeField] private Button pauseButton;
        
        [Header("Weapon Display")]
        [SerializeField] private Image currentWeaponIcon;
        [SerializeField] private TextMeshProUGUI currentWeaponName;
        
        private void Start()
        {

            if (statsButton != null)
                statsButton.onClick.AddListener(OnStatsButtonClicked);
            
            if (pauseButton != null)
                pauseButton.onClick.AddListener(OnPauseButtonClicked);
            

            var player = FindObjectOfType<Controllers.PlayerController>();
            if (player != null)
            {
                player.OnWeaponChanged += UpdateWeaponDisplay;
            }
            

            Managers.AudioManager.Instance?.PlayGameplayMusic();
        }
        
        private void OnDestroy()
        {
            if (statsButton != null)
                statsButton.onClick.RemoveListener(OnStatsButtonClicked);
            
            if (pauseButton != null)
                pauseButton.onClick.RemoveListener(OnPauseButtonClicked);
        }
        



        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
                

                if (healthFillImage != null && healthGradient != null)
                {
                    float normalizedHealth = (float)current / max;
                    healthFillImage.color = healthGradient.Evaluate(normalizedHealth);
                }
            }
            
            if (healthText != null)
                healthText.text = $"{current} / {max}";
        }
        



        public void UpdateWeaponDisplay(Data.WeaponData weapon)
        {
            if (weapon != null)
            {
                if (currentWeaponIcon != null)
                {
                    currentWeaponIcon.sprite = weapon.weaponSprite;
                    currentWeaponIcon.color = weapon.GetRarityColor();
                }
                
                if (currentWeaponName != null)
                    currentWeaponName.text = weapon.weaponName;
            }
            else
            {
                if (currentWeaponIcon != null)
                {
                    currentWeaponIcon.sprite = null;
                    currentWeaponIcon.color = Color.clear;
                }
                
                if (currentWeaponName != null)
                    currentWeaponName.text = "No Weapon";
            }
        }
        
        private void OnStatsButtonClicked()
        {
            Managers.UIManager.Instance?.ToggleStatsPanel();
        }
        
        private void OnPauseButtonClicked()
        {
            Managers.GameManager.Instance?.PauseGame();
        }
    }
}
