using UnityEngine;

namespace SoraTheProtector.Data
{





    [CreateAssetMenu(fileName = "New Weapon", menuName = "SoraTheProtector/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Weapon Identity")]
        public string weaponName;
        
        [TextArea(2, 4)]
        public string description;
        
        public Sprite weaponSprite;
        
        [Header("Weapon Prefab")]
        public GameObject weaponPrefab;
        
        [Header("Rarity")]
        public WeaponRarity rarity;
        
        [Header("Base Stats")]
        [Range(1f, 100f)]
        public float baseDamage = 10f;
        
        [Range(0.5f, 3f)]
        public float attackSpeed = 1f;
        
        [Header("Knockback")]
        [Tooltip("Força do knockback aplicado ao inimigo")]
        [Range(0f, 20f)]
        public float knockbackForce = 5f;
        
        [Tooltip("Duração do knockback em segundos")]
        [Range(0f, 1f)]
        public float knockbackDuration = 0.2f;
        
        [Header("Stat Modifiers")]
        [Range(0, 100)]
        public int strengthBonus;
        
        [Range(0, 100)]
        public int agilityBonus;
        
        [Range(0, 100)]
        public int magicBonus;
        
        [Header("Visual Effects")]
        public Color rarityColor = Color.white;
        
        public Color GetRarityColor()
        {
            switch (rarity)
            {
                case WeaponRarity.Common:
                    return new Color(0.8f, 0.8f, 0.8f);
                case WeaponRarity.Rare:
                    return new Color(0.3f, 0.5f, 1f);
                case WeaponRarity.Epic:
                    return new Color(0.6f, 0.2f, 0.9f);
                case WeaponRarity.Legendary:
                    return new Color(1f, 0.8f, 0f);
                default:
                    return Color.white;
            }
        }
        
        public int GetTotalStatBonus()
        {
            return strengthBonus + agilityBonus + magicBonus;
        }
    }
}
