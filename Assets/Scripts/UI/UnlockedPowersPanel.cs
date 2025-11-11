using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace SoraTheProtector.UI
{




    public class UnlockedPowersPanel : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Transform powerListContainer;
        [SerializeField] private GameObject powerItemPrefab;
        [SerializeField] private Button closeButton;
        
        [Header("Empty State")]
        [SerializeField] private GameObject emptyStatePanel;
        [SerializeField] private TextMeshProUGUI emptyStateText;
        
        [Header("Power Data")]
        [SerializeField] private Data.PowerData[] allPowers;
        
        private void Start()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(OnCloseClicked);
            
            RefreshPowerList();
        }
        
        private void OnEnable()
        {
            RefreshPowerList();
        }
        



        public void RefreshPowerList()
        {

            foreach (Transform child in powerListContainer)
            {
                Destroy(child.gameObject);
            }
            

            List<string> unlockedIDs = Managers.SaveSystem.Instance?.GetUnlockedPowerIDs();
            
            if (unlockedIDs == null || unlockedIDs.Count == 0)
            {
                ShowEmptyState();
                return;
            }
            

            if (emptyStatePanel != null)
                emptyStatePanel.SetActive(false);
            

            foreach (var powerID in unlockedIDs)
            {
                Data.PowerData power = GetPowerByID(powerID);
                if (power != null)
                {
                    CreatePowerListItem(power);
                }
            }
        }
        



        private void ShowEmptyState()
        {
            if (emptyStatePanel != null)
            {
                emptyStatePanel.SetActive(true);
                
                if (emptyStateText != null)
                    emptyStateText.text = "No powers unlocked yet!\nPlay the game to unlock special abilities.";
            }
        }
        



        private void CreatePowerListItem(Data.PowerData power)
        {
            if (powerItemPrefab == null || powerListContainer == null) return;
            
            GameObject item = Instantiate(powerItemPrefab, powerListContainer);
            

            var nameText = item.transform.Find("PowerName")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
                nameText.text = power.powerName;
            
            var descText = item.transform.Find("PowerDescription")?.GetComponent<TextMeshProUGUI>();
            if (descText != null)
                descText.text = power.description;
            
            var icon = item.transform.Find("PowerIcon")?.GetComponent<Image>();
            if (icon != null)
                icon.sprite = power.powerIcon;
            
            var levelText = item.transform.Find("PowerLevel")?.GetComponent<TextMeshProUGUI>();
            if (levelText != null)
                levelText.text = $"Level {power.level}";
        }
        



        private Data.PowerData GetPowerByID(string powerID)
        {
            if (allPowers == null) return null;
            
            foreach (var power in allPowers)
            {
                if (power != null && power.powerID == powerID)
                    return power;
            }
            
            return null;
        }
        
        private void OnCloseClicked()
        {
            Managers.UIManager.Instance?.HideUnlockedPowers();
        }
    }
}
