using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MomGame
{
    /// <summary>
    /// Persistent root of the game. Owns the current RunState, pause and input-lock state, and
    /// the flow between levels. Lives on the "GameSystems" object created by Bootstrap.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public RunState Run = new RunState();
        public RunState LevelStartSnapshot;
        public int CurrentLevel { get; private set; }
        public bool Paused { get; private set; }
        public bool InRunFromLevelOne;

        readonly HashSet<object> _locks = new HashSet<object>();
        public bool InputLocked => _locks.Count > 0 || Paused;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplySettings();
        }

        void OnDestroy()
        {
            if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnSceneLoaded(Scene s, LoadSceneMode m)
        {
            _locks.Clear();
            SetPaused(false);
        }

        public void Lock(object owner) { if (owner != null) _locks.Add(owner); }
        public void Unlock(object owner) { if (owner != null) _locks.Remove(owner); }

        public void SetPaused(bool p)
        {
            Paused = p;
            Time.timeScale = p ? 0f : 1f;
            AudioListener.pause = false;
        }

        public static void ApplySettings()
        {
            var s = SaveManager.Settings;
            AudioListener.volume = s.master;
            if (s.quality >= 0 && s.quality < QualitySettings.names.Length) QualitySettings.SetQualityLevel(s.quality, true);
#if !UNITY_WEBGL
            if (!Application.isEditor) Screen.fullScreen = s.fullscreen;
#endif
            AudioManager.RefreshVolumes();
        }

        // ------------------------------------------------------------- flow
        public void NewGame()
        {
            Run = GameContent.DefaultRunForLevel(1);
            InRunFromLevelOne = true;
            SaveManager.SetContinue(1, Run);
            LoadLevel(1);
        }

        public void ContinueGame()
        {
            var d = SaveManager.Data;
            if (!d.hasContinue || d.continueRun == null) { NewGame(); return; }
            Run = d.continueRun.Clone();
            InRunFromLevelOne = true;
            LoadLevel(d.continueLevel);
        }

        public void PlayLevelFromSelect(int level)
        {
            var d = SaveManager.Data;
            // Reuse the saved run if it is at exactly this level, otherwise use a fair default.
            if (d.hasContinue && d.continueLevel == level && d.continueRun != null) Run = d.continueRun.Clone();
            else Run = GameContent.DefaultRunForLevel(level);
            InRunFromLevelOne = false;
            LoadLevel(level);
        }

        public void LoadLevel(int level)
        {
            CurrentLevel = level;
            Run.levelReached = level;
            LevelStartSnapshot = Run.Clone();
            SceneLoader.Load(GameContent.SceneNames[level]);
        }

        public void RestartLevel()
        {
            if (LevelStartSnapshot != null) Run = LevelStartSnapshot.Clone();
            LoadLevel(CurrentLevel);
        }

        public void GoToMenu()
        {
            CurrentLevel = 0;
            SceneLoader.Load(GameContent.SceneNames[0]);
        }

        /// <summary>Called by LevelManager when a level is beaten.</summary>
        public void OnLevelCompleted(int level, float time)
        {
            Run.totalTime += time;
            if (level < 5)
            {
                SaveManager.UnlockLevel(level + 1);
                var next = Run.Clone();
                next.levelReached = level + 1;
                SaveManager.SetContinue(level + 1, next);
            }
            else
            {
                SaveManager.Data.gamesFinished++;
                SaveManager.SetContinue(1, null);
            }
        }

        public void SetCurrentLevelForScene(int level)
        {
            if (CurrentLevel != level)
            {
                // Scene opened directly (editor play / autotest): use a sensible default run.
                CurrentLevel = level;
                if (Run == null || Run.levelReached != level) Run = GameContent.DefaultRunForLevel(level);
                Run.levelReached = level;
                LevelStartSnapshot = Run.Clone();
            }
        }

        public void Log(string s)
        {
            Run.log.Add(s);
        }

        public void AddMistake(string reason)
        {
            Run.mistakes++;
            Log("mistake:" + reason);
        }

        public void CompleteOptional(string id)
        {
            if (!Run.optionalDone.Contains(id)) Run.optionalDone.Add(id);
        }
    }
}
