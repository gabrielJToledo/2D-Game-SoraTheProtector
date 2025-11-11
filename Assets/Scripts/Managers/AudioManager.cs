using UnityEngine;

namespace SoraTheProtector.Managers
{




    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        
        [Header("Music Clips")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip gameplayMusic;
        
        [Header("SFX Clips")]
        [SerializeField] private AudioClip buttonClick;
        [SerializeField] private AudioClip weaponPickup;
        [SerializeField] private AudioClip crateOpen;
        [SerializeField] private AudioClip attack;
        [SerializeField] private AudioClip playerHit;
        [SerializeField] private AudioClip playerDeath;
        
        private void Awake()
        {

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }
            
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
        }
        



        public void Initialize()
        {
            var settings = SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                ApplySettings(settings);
            }
        }
        



        public void ApplySettings(Data.GameSettings settings)
        {
            musicSource.volume = settings.musicVolume * settings.masterVolume;
            sfxSource.volume = settings.sfxVolume * settings.masterVolume;
            musicSource.mute = !settings.musicEnabled;
            sfxSource.mute = !settings.sfxEnabled;
        }
        



        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (clip == null || musicSource.clip == clip && musicSource.isPlaying) return;
            
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }
        



        public void StopMusic()
        {
            musicSource.Stop();
        }
        



        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, volumeScale);
        }
        



        public void PlayMenuMusic()
        {
            if (menuMusic != null)
                PlayMusic(menuMusic);
        }
        



        public void PlayGameplayMusic()
        {
            if (gameplayMusic != null)
                PlayMusic(gameplayMusic);
        }
        

        public void PlayButtonClick() => PlaySFX(buttonClick);
        public void PlayWeaponPickup() => PlaySFX(weaponPickup);
        public void PlayCrateOpen() => PlaySFX(crateOpen);
        public void PlayAttack() => PlaySFX(attack);
        public void PlayPlayerHit() => PlaySFX(playerHit);
        public void PlayPlayerDeath() => PlaySFX(playerDeath);
        



        public void ToggleMusic(bool enabled)
        {
            musicSource.mute = !enabled;
        }
        



        public void ToggleSFX(bool enabled)
        {
            sfxSource.mute = !enabled;
        }
        



        public void SetMasterVolume(float volume)
        {
            var settings = SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                settings.masterVolume = Mathf.Clamp01(volume);
                ApplySettings(settings);
            }
        }
        



        public void SetMusicVolume(float volume)
        {
            var settings = SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                settings.musicVolume = Mathf.Clamp01(volume);
                ApplySettings(settings);
            }
        }
        



        public void SetSFXVolume(float volume)
        {
            var settings = SaveSystem.Instance?.GetSettings();
            if (settings != null)
            {
                settings.sfxVolume = Mathf.Clamp01(volume);
                ApplySettings(settings);
            }
        }
    }
}
