using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace MomGame
{
    /// <summary>
    /// Creates the persistent "GameSystems" object before the first scene runs, so every scene
    /// (including ones opened directly in the editor) has the managers it needs.
    /// </summary>
    public static class Bootstrap
    {
        public static GameObject Systems { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            if (Systems != null) return;
#if UNITY_WEBGL
            Application.targetFrameRate = -1;
#else
            Application.targetFrameRate = 120;
#endif
            Systems = new GameObject("GameSystems");
            Object.DontDestroyOnLoad(Systems);
            Systems.AddComponent<GameManager>();
            Systems.AddComponent<MoneyManager>();
            Systems.AddComponent<InventoryManager>();
            Systems.AddComponent<ShoppingListManager>();
            Systems.AddComponent<AudioManager>();
            Systems.AddComponent<SceneLoader>();
            Systems.AddComponent<DialogueManager>();
            Systems.AddComponent<PhoneCallManager>();
            Systems.AddComponent<ModeSwitchManager>();
            Systems.AddComponent<EdgarWrightDirector>();
            Systems.AddComponent<CinematicQTE>();
            Systems.AddComponent<UIManager>();

            var es = new GameObject("EventSystem");
            es.transform.SetParent(Systems.transform);
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
            if (AutoPilot.Requested) Systems.AddComponent<AutoPilot>();
        }
    }
}
