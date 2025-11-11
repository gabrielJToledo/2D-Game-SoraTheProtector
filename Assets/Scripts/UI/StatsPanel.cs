using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SoraTheProtector.Data;

namespace SoraTheProtector.UI
{




    public class StatsPanel : MonoBehaviour
    {
        [Header("Stat Text Elements")]
        [SerializeField] private TextMeshProUGUI strengthValueText;
        [SerializeField] private TextMeshProUGUI agilityValueText;
        [SerializeField] private TextMeshProUGUI magicValueText;
        
        [Header("Weapon Display")]
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private TextMeshProUGUI weaponDescriptionText;
        [SerializeField] private Image weaponIconImage;
        [SerializeField] private Image rarityBorderImage;
        
        [Header("Additional Stats")]
        [SerializeField] private TextMeshProUGUI damageText;
        [SerializeField] private TextMeshProUGUI attackSpeedText;
        [SerializeField] private TextMeshProUGUI rangeText;
        
        [Header("Close Button")]
        [SerializeField] private Button closeButton;
        
        private void Start()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(OnCloseClicked);
            
            var player = FindFirstObjectByType<Controllers.PlayerController>();
            if (player != null)
            {
                player.OnStatsChanged += UpdateStats;
                player.OnWeaponChanged += UpdateWeapon;
            }
        }
        
        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(OnCloseClicked);
        }
        



        public void UpdateStats(PlayerStats stats)
        {
            if (strengthValueText != null)
                strengthValueText.text = stats.strength.ToString();
            
            if (agilityValueText != null)
                agilityValueText.text = stats.agility.ToString();
            
            if (magicValueText != null)
                magicValueText.text = stats.magic.ToString();
        }
        



        public void UpdateWeapon(WeaponData weapon)
        {
            if (weapon != null)
            {
                if (weaponNameText != null)
                    weaponNameText.text = weapon.weaponName;
                
                if (weaponDescriptionText != null)
                    weaponDescriptionText.text = weapon.description;
                
                if (weaponIconImage != null)
                {
                    weaponIconImage.sprite = weapon.weaponSprite;
                    weaponIconImage.color = Color.white;
                }
                
                if (rarityBorderImage != null)
                    rarityBorderImage.color = weapon.GetRarityColor();
                
                if (damageText != null)
                    damageText.text = $"Damage: {weapon.baseDamage}";
                
                if (attackSpeedText != null)
                    attackSpeedText.text = $"Attack Speed: {weapon.attackSpeed:F1}x";
                
                if (rangeText != null)
                    rangeText.text = $"Range: Variable";
            }
            else
            {

                if (weaponNameText != null)
                    weaponNameText.text = "No Weapon";
                
                if (weaponDescriptionText != null)
                    weaponDescriptionText.text = "Find a weapon in a crate!";
                
                if (weaponIconImage != null)
                {
                    weaponIconImage.sprite = null;
                    weaponIconImage.color = Color.clear;
                }
                
                if (rarityBorderImage != null)
                    rarityBorderImage.color = Color.gray;
            }
        }
        
        private void OnCloseClicked()
        {
            Managers.UIManager.Instance?.ToggleStatsPanel();
        }
    }
}
