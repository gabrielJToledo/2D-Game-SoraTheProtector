using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SoraTheProtector.UI
{



    public class PlayerHUD : MonoBehaviour
    {
        [Header("Health Bar")]
        [SerializeField] private Image healthFillImage;
        [SerializeField] private TextMeshProUGUI healthText;
        
        [Header("Mana Bar")]
        [SerializeField] private Image manaFillImage;
        [SerializeField] private TextMeshProUGUI manaText;
        
        [Header("Weapon Display")]
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private Image weaponIconImage;
        
        [Header("Kill Counter (Optional)")]
        [SerializeField] private TextMeshProUGUI killCountText;
        
        private Controllers.PlayerController player;
        private int killCount = 0;
        
        private void Start()
        {
            player = FindFirstObjectByType<Controllers.PlayerController>();
            
            if (player == null)
            {

            }
        }
        
        private void Update()
        {
            if (player != null)
            {
                UpdateHealthBar();
                UpdateManaBar();
                UpdateWeaponDisplay();
            }
        }
        
        private void UpdateHealthBar()
        {
            float currentHealth = player.GetCurrentHealth();
            float maxHealth = player.GetMaxHealth();
            
            if (healthFillImage != null)
            {
                float fillAmount = maxHealth > 0 ? currentHealth / maxHealth : 0f;
                

                if (healthFillImage.type == Image.Type.Filled)
                {
                    healthFillImage.fillAmount = fillAmount;
                }
                else
                {

                    RectTransform rt = healthFillImage.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.localScale = new Vector3(fillAmount, 1f, 1f);
                    }
                }
            }
            
            if (healthText != null)
            {
                healthText.text = $"{currentHealth:F0}/{maxHealth:F0}";
            }
        }
        
        private void UpdateManaBar()
        {
            float currentMana = player.GetCurrentMana();
            float maxMana = player.GetMaxMana();
            
            if (manaFillImage != null)
            {
                float fillAmount = maxMana > 0 ? currentMana / maxMana : 0f;
                

                if (manaFillImage.type == Image.Type.Filled)
                {
                    manaFillImage.fillAmount = fillAmount;
                }
                else
                {

                    RectTransform rt = manaFillImage.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.localScale = new Vector3(fillAmount, 1f, 1f);
                    }
                }
            }
            
            if (manaText != null)
            {
                manaText.text = $"{currentMana:F0}/{maxMana:F0}";
            }
        }
        
        private void UpdateWeaponDisplay()
        {
            var weaponData = player.GetCurrentWeapon();
            
            if (weaponData != null)
            {
                if (weaponNameText != null)
                {
                    weaponNameText.text = weaponData.weaponName;
                }
                
                if (weaponIconImage != null && weaponData.weaponSprite != null)
                {
                    weaponIconImage.sprite = weaponData.weaponSprite;
                    weaponIconImage.enabled = true;
                }
            }
            else
            {
                if (weaponNameText != null)
                {
                    weaponNameText.text = "No Weapon";
                }
                
                if (weaponIconImage != null)
                {
                    weaponIconImage.enabled = false;
                }
            }
        }
        
        public void AddKill()
        {
            killCount++;
            if (killCountText != null)
            {
                killCountText.text = $"Kills: {killCount}";
            }
        }
        
        public void ResetKillCount()
        {
            killCount = 0;
            if (killCountText != null)
            {
                killCountText.text = "Kills: 0";
            }
        }
    }
}
