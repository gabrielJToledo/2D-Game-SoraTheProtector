using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace SoraTheProtector.Managers
{




    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }
        
        private const string SETTINGS_FILE = "settings.json";
        private const string POWERS_FILE = "powers.json";
        
        private Data.GameSettings currentSettings;
        private List<string> unlockedPowerIDs;
        
        private string SavePath => Application.persistentDataPath;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            

            currentSettings = new Data.GameSettings();
            unlockedPowerIDs = new List<string>();
        }
        



        public void SaveSettings()
        {
            try
            {
                string json = JsonUtility.ToJson(currentSettings, true);
                string path = Path.Combine(SavePath, SETTINGS_FILE);
                File.WriteAllText(path, json);

            }
            catch (System.Exception e)
            {

            }
        }
        



        public void LoadSettings()
        {
            try
            {
                string path = Path.Combine(SavePath, SETTINGS_FILE);
                
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    currentSettings = JsonUtility.FromJson<Data.GameSettings>(json);

                }
                else
                {

                    currentSettings = new Data.GameSettings();
                    SaveSettings();
                }
            }
            catch (System.Exception e)
            {

                currentSettings = new Data.GameSettings();
            }
        }
        



        public void SaveUnlockedPowers()
        {
            try
            {
                PowersSaveData data = new PowersSaveData { unlockedPowerIDs = unlockedPowerIDs };
                string json = JsonUtility.ToJson(data, true);
                string path = Path.Combine(SavePath, POWERS_FILE);
                File.WriteAllText(path, json);

            }
            catch (System.Exception e)
            {

            }
        }
        



        public void LoadUnlockedPowers()
        {
            try
            {
                string path = Path.Combine(SavePath, POWERS_FILE);
                
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    PowersSaveData data = JsonUtility.FromJson<PowersSaveData>(json);
                    unlockedPowerIDs = data.unlockedPowerIDs ?? new List<string>();

                }
                else
                {

                    unlockedPowerIDs = new List<string>();
                }
            }
            catch (System.Exception e)
            {

                unlockedPowerIDs = new List<string>();
            }
        }
        



        public void UnlockPower(string powerID)
        {
            if (!unlockedPowerIDs.Contains(powerID))
            {
                unlockedPowerIDs.Add(powerID);
                SaveUnlockedPowers();

            }
        }
        



        public bool IsPowerUnlocked(string powerID)
        {
            return unlockedPowerIDs.Contains(powerID);
        }
        



        public List<string> GetUnlockedPowerIDs()
        {
            return new List<string>(unlockedPowerIDs);
        }
        



        public Data.GameSettings GetSettings()
        {
            return currentSettings;
        }
        



        public void UpdateSettings(Data.GameSettings newSettings)
        {
            currentSettings = newSettings;
            SaveSettings();
            

            AudioManager.Instance?.ApplySettings(currentSettings);
        }
        



        public void DeleteAllSaveData()
        {
            try
            {
                string settingsPath = Path.Combine(SavePath, SETTINGS_FILE);
                string powersPath = Path.Combine(SavePath, POWERS_FILE);
                
                if (File.Exists(settingsPath))
                    File.Delete(settingsPath);
                
                if (File.Exists(powersPath))
                    File.Delete(powersPath);
                
                currentSettings = new Data.GameSettings();
                unlockedPowerIDs = new List<string>();
                

            }
            catch (System.Exception e)
            {

            }
        }
    }
    



    [System.Serializable]
    public class PowersSaveData
    {
        public List<string> unlockedPowerIDs;
    }
}
