using System.Collections;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Per-scene level controller: initialises the run for this level, wires mission/timer/random
    /// event systems, places the player, and handles completion / failure / respawn.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        public int levelIndex = 1;
        public Transform playerSpawn;
        public bool indoor;
        public string ambience = "amb_street";
        public LevelDirector director;

        public LevelConfig Config { get; private set; }
        public bool Finished { get; private set; }
        public bool Completed { get; private set; }
        public QuestManager Quest { get; private set; }
        public TimerManager Timer { get; private set; }
        public RandomEventManager Events { get; private set; }
        public ObjectiveMarker Marker { get; private set; }
        Vector3 _checkpoint;
        float _checkpointYaw;

        void Awake()
        {
            Instance = this;
            Quest = GetComponent<QuestManager>(); if (Quest == null) Quest = gameObject.AddComponent<QuestManager>();
            Timer = GetComponent<TimerManager>(); if (Timer == null) Timer = gameObject.AddComponent<TimerManager>();
            Events = GetComponent<RandomEventManager>(); if (Events == null) Events = gameObject.AddComponent<RandomEventManager>();
            if (director == null) director = FindAnyObjectByType<LevelDirector>();
        }

        void Start()
        {
            var gm = GameManager.Instance;
            gm.SetCurrentLevelForScene(levelIndex);
            Config = ContentDatabase.Level(levelIndex);
            PriceBook.Reset();
            TrafficMover.HitsThisLevel = 0;
            PhoneCallManager.Instance?.ClearAll();
            DialogueManager.Instance?.StopAll();
            Marker = ObjectiveMarker.Create();

            Quest.Init(Config);
            Events.Init(Config);
            Timer.StartTimer(Config.timeLimit * Difficulty.TimeMul);

            if (playerSpawn != null && PlayerController.Instance != null)
            {
                PlayerController.Instance.Teleport(playerSpawn.position, playerSpawn.eulerAngles.y);
                SetCheckpoint(playerSpawn.position, playerSpawn.eulerAngles.y);
            }

            UIManager.Instance.EnterGameplay(Config);
            AudioManager.Music("music_game");
            AudioManager.Ambience(ambience);
            if (director != null) director.Begin(this);
        }

        public void SetCheckpoint(Vector3 pos, float yaw) { _checkpoint = pos; _checkpointYaw = yaw; }

        public void RespawnPlayer()
        {
            PlayerController.Instance?.Teleport(_checkpoint + Vector3.up * 0.2f, _checkpointYaw);
            UIManager.Toast("رجعناك لآخر مكان... خلي بالك!", UIKit.Teal);
        }

        public void Complete()
        {
            if (Finished) return;
            Finished = true; Completed = true;
            Timer.Stop();
            PhoneCallManager.Instance?.ClearAll();
            var gm = GameManager.Instance;
            float time = Timer.Elapsed;
            GameEvents.Raise("level_complete:" + levelIndex);
            CheckLevelAchievements(time);
            gm.OnLevelCompleted(levelIndex, time);
            AudioManager.Play("success");
            if (levelIndex < 5) StartCoroutine(ShowCompleteSoon(time));
        }

        IEnumerator ShowCompleteSoon(float time)
        {
            yield return new WaitForSeconds(0.6f);
            UIManager.Instance.ShowLevelComplete(Config, time);
        }

        void CheckLevelAchievements(float time)
        {
            var run = GameManager.Instance.Run;
            if (levelIndex == 2)
            {
                if (TrafficMover.HitsThisLevel == 0)
                {
                    Quest.Complete("opt_nohit");
                    Achievements.Unlock("untouchable");
                }
                if (time < 100f) Achievements.Unlock("speedy");
            }
        }

        public void Fail(string reason)
        {
            if (Finished) return;
            Finished = true;
            Timer.Stop();
            PhoneCallManager.Instance?.ClearAll();
            DialogueManager.Instance?.StopAll();
            AudioManager.Play("fail");
            GameEvents.Raise("level_failed:" + levelIndex);
            UIManager.Instance.ShowGameOver(reason);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
