using UnityEngine;

namespace SoraTheProtector.Data
{



    [System.Serializable]
    public class PlayerStats
    {
        [Header("Core Stats")]
        [Tooltip("Base health points")]
        public int maxHealth = 100;
        
        [Tooltip("Current health")]
        public int currentHealth = 100;
        
        [Tooltip("Maximum mana points")]
        public float maxMana = 100f;
        
        [Tooltip("Current mana")]
        public float currentMana = 100f;
        
        [Tooltip("Mana regeneration per second")]
        public float manaRegenRate = 5f;
        
        [Tooltip("Base movement speed")]
        public float baseMovementSpeed = 5f;
        
        [Header("Combat Stats")]
        [Tooltip("Strength affects physical damage")]
        public int strength = 10;
        
        [Tooltip("Agility affects movement and dodge")]
        public int agility = 10;
        
        [Tooltip("Magic affects spell power")]
        public int magic = 10;
        



        public void ResetToBase()
        {
            strength = 10;
            agility = 10;
            magic = 10;
        }
        



        public void ApplyWeaponBonuses(WeaponData weapon)
        {
            if (weapon == null) return;
            
            strength += weapon.strengthBonus;
            agility += weapon.agilityBonus;
            magic += weapon.magicBonus;
        }
        



        public bool TakeDamage(int damage)
        {
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);
            return currentHealth <= 0;
        }
        



        public void Heal(int amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }
    }
}
