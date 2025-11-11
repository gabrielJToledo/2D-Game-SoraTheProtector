using UnityEngine;
using SoraTheProtector.Data;

namespace SoraTheProtector.Controllers
{



    public class PlayerInventory : MonoBehaviour
    {
        [Header("Current Equipment")]
        [SerializeField] private WeaponData equippedWeapon = null;
        
        [Header("References")]
        [SerializeField] private PlayerStats playerStats;
        
        private void Start()
        {
            if (equippedWeapon != null)
            {
                EquipWeapon(equippedWeapon);
            }
        }
        
        public void EquipWeapon(WeaponData weapon)
        {
            if (equippedWeapon != null)
            {
                playerStats.ResetToBase();
            }
            
            equippedWeapon = weapon;
            
            if (equippedWeapon != null)
            {
                playerStats.ApplyWeaponBonuses(equippedWeapon);

            }
        }
        
        public void UnequipWeapon()
        {
            if (equippedWeapon != null)
            {

                equippedWeapon = null;
                playerStats.ResetToBase();
            }
        }
        
        public WeaponData GetEquippedWeapon()
        {
            return equippedWeapon;
        }
        
        public bool HasWeaponEquipped()
        {
            return equippedWeapon != null;
        }
    }
}
