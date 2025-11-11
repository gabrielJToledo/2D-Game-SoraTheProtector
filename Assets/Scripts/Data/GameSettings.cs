using UnityEngine;

namespace SoraTheProtector.Data
{




    [System.Serializable]
    public class GameSettings
    {
        [Header("Audio Settings")]
        [Range(0f, 1f)]
        public float masterVolume = 1f;
        
        [Range(0f, 1f)]
        public float musicVolume = 0.7f;
        
        [Range(0f, 1f)]
        public float sfxVolume = 0.8f;
        
        public bool musicEnabled = true;
        public bool sfxEnabled = true;
        
        [Header("Graphics Settings")]
        public bool particlesEnabled = true;
        public bool screenShakeEnabled = true;
        
        [Header("Gameplay Settings")]
        public bool autoAim = true;
        public float joystickSensitivity = 1f;
    }
}
