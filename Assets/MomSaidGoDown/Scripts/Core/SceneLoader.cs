using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MomGame
{
    /// <summary>Async scene loading behind a loading screen with a funny tip.</summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }
        public static bool IsLoading { get; private set; }

        static readonly string[] Tips =
        {
            "نصيحة: ماما دايماً على حق... حتى لو مش على حق.",
            "نصيحة: الغطا الأزرق مش زي الغطا الأحمر. صدقني.",
            "نصيحة: التوك توك مابيقفش. إنت اللي توقف.",
            "نصيحة: عدّ الباقي قبل ما تمشي من الكاشير.",
            "نصيحة: لو أم سيد وقفتك... ربنا معاك.",
            "نصيحة: رد على ماما من أول رنة. التانية فيها عقاب.",
            "نصيحة: العيش البلدي مدوّر، الفينو طويل. ماتتلخبطش.",
        };

        void Awake() { Instance = this; }

        public static void Load(string scene)
        {
            if (Instance == null || IsLoading) return;
            Instance.StartCoroutine(Instance.LoadRoutine(scene));
        }

        IEnumerator LoadRoutine(string scene)
        {
            IsLoading = true;
            Time.timeScale = 1f;
            var ui = UIManager.Instance;
            string tip = Tips[Random.Range(0, Tips.Length)];
            if (ui != null) { ui.ShowLoading(true, tip); ui.SetLoadingProgress(0f); }
            AudioManager.Ring(false);
            yield return null;
            var op = SceneManager.LoadSceneAsync(scene);
            if (op == null)
            {
                Debug.LogError("[SceneLoader] Scene not in build settings: " + scene);
                IsLoading = false;
                if (ui != null) ui.ShowLoading(false, null);
                yield break;
            }
            op.allowSceneActivation = false;
            float shown = 0f;
            while (op.progress < 0.9f || shown < 0.9f)
            {
                shown = Mathf.MoveTowards(shown, Mathf.Min(op.progress, 0.9f) + 0.0001f, Time.unscaledDeltaTime * 1.5f);
                if (ui != null) ui.SetLoadingProgress(shown / 0.9f);
                yield return null;
            }
            if (ui != null) ui.SetLoadingProgress(1f);
            yield return new WaitForSecondsRealtime(0.35f);
            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;
            yield return null;
            if (ui != null) ui.ShowLoading(false, null);
            IsLoading = false;
        }
    }
}
