using UnityEngine;

namespace SoraTheProtector.Data
{




    [CreateAssetMenu(fileName = "New Power", menuName = "SoraTheProtector/Power Data")]
    public class PowerData : ScriptableObject
    {
        [Header("Power Identity")]
        [Tooltip("Display name of the power")]
        public string powerName;
        
        [Tooltip("Description of what this power does")]
        [TextArea(2, 4)]
        public string description;
        
        [Tooltip("Icon for the power")]
        public Sprite powerIcon;
        
        [Header("Power Properties")]
        [Tooltip("Unique ID for save system")]
        public string powerID;
        
        [Tooltip("Is this power currently unlocked?")]
        public bool isUnlocked = false;
        
        [Tooltip("Power level (can be upgraded)")]
        [Range(1, 10)]
        public int level = 1;
        
        [Header("Effects")]
        [Tooltip("Percentage increase to damage")]
        [Range(0f, 100f)]
        public float damageIncrease = 0f;
        
        [Tooltip("Percentage increase to move speed")]
        [Range(0f, 100f)]
        public float speedIncrease = 0f;
        
        [Tooltip("Flat health increase")]
        [Range(0, 500)]
        public int healthIncrease = 0;
    }
}
