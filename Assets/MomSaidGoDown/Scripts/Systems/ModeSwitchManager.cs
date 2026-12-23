using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    public enum ModeSwitchStyle { ComicSmash, CrtWipe, SubspacePortal, RoundFight }

    /// <summary>
    /// Unified Scott Pilgrim Mode-Switch & Out-of-Bounds 3D Setpiece bridge.
    /// - Pauses 3D street actors cleanly via GameManager.Lock(this)
    /// - Plays a snappy comic smash-cut / CRT wipe / Subspace portal transition
    /// - Activates either a 2D overlay mini-game OR an isolated out-of-bounds 3D setpiece arena
    ///   (zero scene-loading hitch!)
    /// - Restores the player to their exact Cairo street position with rewards applied.
    /// </summary>
    public class ModeSwitchManager : MonoBehaviour
    {
        public static ModeSwitchManager Instance { get; private set; }
        public bool Active { get; private set; }

        Canvas _canvas;
        RectTransform _overlayRoot, _wipeRoot, _contentRoot;
        Image _wipeBg;
        RtlText _wipeText;

        Vector3 _savedPos;
        float _savedYaw;
        bool _hasSavedPos;

        void Awake()
        {
            Instance = this;
            BuildCanvas();
        }

        void BuildCanvas()
        {
            var go = new GameObject("ModeSwitchUI", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 50;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();

            _overlayRoot = UIKit.Stretch(UIKit.Rect((RectTransform)go.transform, "Overlay"));
            var dim = UIKit.Panel(_overlayRoot, "Dim", new Color(0.06f, 0.04f, 0.08f, 0.72f), false);
            UIKit.Stretch(dim.rectTransform);
            _contentRoot = UIKit.Stretch(UIKit.Rect(_overlayRoot, "Content"));
            _overlayRoot.gameObject.SetActive(false);

            _wipeRoot = UIKit.Stretch(UIKit.Rect((RectTransform)go.transform, "Wipe"));
            _wipeBg = UIKit.Panel(_wipeRoot, "WipeBG", UIKit.Red, false);
            UIKit.Stretch(_wipeBg.rectTransform);
            _wipeText = UIKit.Label(_wipeRoot, "", 96, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)_wipeText.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1600, 180));
            _wipeRoot.gameObject.SetActive(false);
        }

        /// <summary>Loads an optional user-generated 2D PNG sprite from Resources/Minigames/{questId}/{name} or Resources/Minigames/{name}.</summary>
        public static Sprite LoadArt(string questId, string spriteName)
        {
            return Resources.Load<Sprite>($"Minigames/{questId}/{spriteName}")
                ?? Resources.Load<Sprite>($"Minigames/{spriteName}");
        }

        /// <summary>Loads a Texture2D for RawImage / UV-rect spritesheet slicing (requires zero Sprite Editor setup).</summary>
        public static Texture2D LoadTexture(string questId, string texName)
        {
            return Resources.Load<Texture2D>($"Minigames/{questId}/{texName}")
                ?? Resources.Load<Texture2D>($"Minigames/{texName}");
        }

        /// <summary>Launches a 2D overlay mini-game inside the comic frame.</summary>
        public void Run2D(string splashTitle, ModeSwitchStyle style, Func<RectTransform, IEnumerator> gameRoutine, Action onComplete = null)
        {
            if (Active) return;
            StartCoroutine(Run2DRoutine(splashTitle, style, gameRoutine, onComplete));
        }

        IEnumerator Run2DRoutine(string splashTitle, ModeSwitchStyle style, Func<RectTransform, IEnumerator> gameRoutine, Action onComplete)
        {
            Active = true;
            GameManager.Instance?.Lock(this);
            yield return PlayWipe(splashTitle, style, entering: true);

            UIKit.Clear(_contentRoot);
            _overlayRoot.gameObject.SetActive(true);
            _wipeRoot.gameObject.SetActive(false);

            if (gameRoutine != null) yield return StartCoroutine(gameRoutine(_contentRoot));

            _overlayRoot.gameObject.SetActive(false);
            UIKit.Clear(_contentRoot);
            GameManager.Instance?.Unlock(this);
            Active = false;
            onComplete?.Invoke();
        }

        /// <summary>
        /// Teleports the player into an isolated out-of-bounds 3D setpiece arena (e.g. Alexandria Corniche,
        /// Tok-Tok Drift Alley) with zero scene loading, then returns them cleanly to their saved Cairo spot.
        /// </summary>
        public void EnterSetpiece3D(string splashTitle, ModeSwitchStyle style, GameObject arenaRoot, Vector3 arenaSpawn, float arenaYaw, Action onEntered = null)
        {
            if (Active) return;
            StartCoroutine(EnterSetpieceRoutine(splashTitle, style, arenaRoot, arenaSpawn, arenaYaw, onEntered));
        }

        IEnumerator EnterSetpieceRoutine(string splashTitle, ModeSwitchStyle style, GameObject arenaRoot, Vector3 arenaSpawn, float arenaYaw, Action onEntered)
        {
            Active = true;
            var p = PlayerController.Instance;
            if (p != null)
            {
                _savedPos = p.transform.position;
                _savedYaw = p.transform.eulerAngles.y;
                _hasSavedPos = true;
            }
            yield return PlayWipe(splashTitle, style, entering: true);
            if (arenaRoot != null) arenaRoot.SetActive(true);
            if (p != null) p.Teleport(arenaSpawn, arenaYaw);
            _wipeRoot.gameObject.SetActive(false);
            onEntered?.Invoke();
        }

        public void ExitSetpiece3D(string splashTitle, GameObject arenaRoot, Action onExited = null)
        {
            StartCoroutine(ExitSetpieceRoutine(splashTitle, arenaRoot, onExited));
        }

        IEnumerator ExitSetpieceRoutine(string splashTitle, GameObject arenaRoot, Action onExited)
        {
            yield return PlayWipe(splashTitle, ModeSwitchStyle.ComicSmash, entering: false);
            if (arenaRoot != null) arenaRoot.SetActive(false);
            var p = PlayerController.Instance;
            if (p != null && _hasSavedPos)
            {
                p.Teleport(_savedPos, _savedYaw);
                _hasSavedPos = false;
            }
            _wipeRoot.gameObject.SetActive(false);
            Active = false;
            onExited?.Invoke();
        }

        IEnumerator PlayWipe(string title, ModeSwitchStyle style, bool entering)
        {
            Color bg =
                style == ModeSwitchStyle.SubspacePortal ? Pal.H("#006064") :
                style == ModeSwitchStyle.RoundFight ? Pal.H("#B71C1C") :
                style == ModeSwitchStyle.CrtWipe ? Pal.H("#1A237E") :
                UIKit.Gold;

            _wipeBg.color = bg;
            _wipeText.Text.color = bg == UIKit.Gold ? UIKit.Dark : UIKit.Cream;
            _wipeText.Set(title);
            _wipeRoot.gameObject.SetActive(true);
            AudioManager.Play(style == ModeSwitchStyle.RoundFight ? "carhorn" : "whoosh", 0.85f);
            GameInput.Rumble(0.3f, 0.55f, 0.16f);

            float dur = entering ? 0.58f : 0.4f;
            for (float t = 0f; t < dur; t += Time.unscaledDeltaTime)
            {
                float k = t / dur;
                float s = k < 0.25f ? Mathf.Lerp(1.6f, 1.0f, k / 0.25f) : 1f;
                _wipeText.transform.localScale = Vector3.one * s;
                _wipeText.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-6f, 0f, Mathf.Clamp01(k * 3f)));
                yield return null;
            }
            _wipeText.transform.localScale = Vector3.one;
            _wipeText.transform.localRotation = Quaternion.identity;
        }
    }
}
