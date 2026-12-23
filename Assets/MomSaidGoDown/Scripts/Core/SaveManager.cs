using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MomGame
{
    [Serializable]
    public class SaveData
    {
        public int unlockedLevel = 1;
        public List<string> achievements = new List<string>();
        public int bestScore = -1;
        public string bestEnding = "";
        public bool hasContinue;
        public int continueLevel = 1;
        public RunState continueRun;
        public int gamesFinished;
    }

    [Serializable]
    public class GameSettings
    {
        public float master = 0.9f;
        public float music = 0.55f;
        public float sfx = 0.9f;
        public float sensitivity = 1f;
        public bool invertY;
        public bool fullscreen = true;
        public int quality = -1;
        public int difficulty = 1;
        public bool minimap = true;
        public bool rumble = true;
    }

    /// <summary>Persists progress (JSON file) and settings (PlayerPrefs).</summary>
    public static class SaveManager
    {
        static SaveData _data;
        static GameSettings _settings;
        public static string OverridePath; // used by automated tests

        public static string SavePath => OverridePath ?? Path.Combine(Application.persistentDataPath, "mom_said_go_down_save.json");

        public static SaveData Data
        {
            get { if (_data == null) Load(); return _data; }
        }

        public static GameSettings Settings
        {
            get
            {
                if (_settings == null)
                {
                    string json = PlayerPrefs.GetString("msgd_settings", "");
                    _settings = string.IsNullOrEmpty(json) ? new GameSettings() : JsonUtility.FromJson<GameSettings>(json);
                    if (_settings == null) _settings = new GameSettings();
                }
                return _settings;
            }
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    _data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] Could not read save: " + e.Message);
            }
            if (_data == null) _data = new SaveData();
        }

        public static void Save()
        {
            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(Data, true));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] Could not write save: " + e.Message);
            }
        }

        public static void SaveSettings()
        {
            PlayerPrefs.SetString("msgd_settings", JsonUtility.ToJson(Settings));
            PlayerPrefs.Save();
        }

        public static void UnlockLevel(int level)
        {
            if (level > Data.unlockedLevel) Data.unlockedLevel = Mathf.Min(level, 5);
            Save();
        }

        public static void SetContinue(int level, RunState run)
        {
            Data.hasContinue = run != null;
            Data.continueLevel = level;
            Data.continueRun = run?.Clone();
            Save();
        }

        public static bool UnlockAchievement(string id)
        {
            if (Data.achievements.Contains(id)) return false;
            Data.achievements.Add(id);
            Save();
            return true;
        }

        public static void ResetProgress()
        {
            _data = new SaveData();
            Save();
        }
    }
}
