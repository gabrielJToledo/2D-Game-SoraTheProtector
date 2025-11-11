using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SoraTheProtector.UI
{



    public class OptionsPanel : MonoBehaviour
    {
        [Header("Audio Settings")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Toggle sfxToggle;
        
        [Header("Gameplay Settings")]
        [SerializeField] private Slider joystickSensitivitySlider;
        [SerializeField] private Toggle autoAimToggle;
        
        [Header("Graphics Settings")]
        [SerializeField] private Toggle particlesToggle;
        [SerializeField] private Toggle screenShakeToggle;
        
        [Header("Buttons")]
        [SerializeField] private Button closeButton;
        [SerializeField] private Button resetButton;
        
        private void Start()
        {

            if (masterVolumeSlider != null)
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            
            if (musicVolumeSlider != null)
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            
            if (sfxVolumeSlider != null)
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            
            if (musicToggle != null)
                musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
            
            if (sfxToggle != null)
                sfxToggle.onValueChanged.AddListener(OnSFXToggleChanged);
            
            if (joystickSensitivitySlider != null)
                joystickSensitivitySlider.onValueChanged.AddListener(OnJoystickSensitivityChanged);
            
            if (closeButton != null)
                closeButton.onClick.AddListener(OnCloseClicked);
            
            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetClicked);
            

            LoadSettings();
        }
        



        private void LoadSettings()
        {
            var settings = Managers.SaveSystem.Instance?.GetSettings();
            if (settings == null) return;
            
            if (masterVolumeSlider != null)
                masterVolumeSlider.value = settings.masterVolume;
            
            if (musicVolumeSlider != null)
                musicVolumeSlider.value = settings.musicVolume;
            
            if (sfxVolumeSlider != null)
                sfxVolumeSlider.value = settings.sfxVolume;
            
            if (musicToggle != null)
                musicToggle.isOn = settings.musicEnabled;
            
            if (sfxToggle != null)
                sfxToggle.isOn = settings.sfxEnabled;
            
            if (joystickSensitivitySlider != null)
                joystickSensitivitySlider.value = settings.joystickSensitivity;
            
            if (autoAimToggle != null)
                autoAimToggle.isOn = settings.autoAim;
            
            if (particlesToggle != null)
                particlesToggle.isOn = settings.particlesEnabled;
            
            if (screenShakeToggle != null)
                screenShakeToggle.isOn = settings.screenShakeEnabled;
        }
        



        private void SaveSettings()
        {
            var settings = Managers.SaveSystem.Instance?.GetSettings();
            if (settings == null) return;
            
            Managers.SaveSystem.Instance?.UpdateSettings(settings);
        }
        
        private void OnMasterVolumeChanged(float value)
        {
            Managers.AudioManager.Instance?.SetMasterVolume(value);
            SaveSettings();
        }
        
        private void OnMusicVolumeChanged(float value)
        {
            Managers.AudioManager.Instance?.SetMusicVolume(value);
            SaveSettings();
        }
        
        private void OnSFXVolumeChanged(float value)
        {
            Managers.AudioManager.Instance?.SetSFXVolume(value);
            SaveSettings();
        }
        
        private void OnMusicToggleChanged(bool enabled)
        {
            var settings = Managers.SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                settings.musicEnabled = enabled;
                Managers.AudioManager.Instance?.ToggleMusic(enabled);
                SaveSettings();
            }
        }
        
        private void OnSFXToggleChanged(bool enabled)
        {
            var settings = Managers.SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                settings.sfxEnabled = enabled;
                Managers.AudioManager.Instance?.ToggleSFX(enabled);
                SaveSettings();
            }
        }
        
        private void OnJoystickSensitivityChanged(float value)
        {
            var settings = Managers.SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                settings.joystickSensitivity = value;
                SaveSettings();
            }
        }
        
        private void OnCloseClicked()
        {
            Managers.UIManager.Instance?.HideOptions();
        }
        
        private void OnResetClicked()
        {
            var settings = new Data.GameSettings();
            Managers.SaveSystem.Instance?.UpdateSettings(settings);
            LoadSettings();
        }
    }
}
