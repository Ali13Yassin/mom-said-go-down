using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Scott Pilgrim / Edgar Wright cinematic presentation controller:
    /// - Whip-pan camera zoom onto interrupting NPCs
    /// - Freeze-frame comic Character Title Card with quirky Egyptian stats
    /// - Explicit Reward Preview badge so the player always knows what they gain before accepting
    /// - 3D physical bouncing 1-EGP Coin Shower explosions on quest completion & boss K.O.!
    /// </summary>
    public class EdgarWrightDirector : MonoBehaviour
    {
        public static EdgarWrightDirector Instance { get; private set; }
        public bool Active { get; private set; }

        Canvas _canvas;
        RectTransform _cardRoot;

        void Awake()
        {
            Instance = this;
            BuildCanvas();
        }

        void BuildCanvas()
        {
            var go = new GameObject("EdgarWrightUI", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 45;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920, 1080);
            sc.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            _cardRoot = UIKit.Stretch(UIKit.Rect((RectTransform)go.transform, "CardRoot"));
        }

        /// <summary>
        /// Whip-pans to the NPC, slows time for a Scott Pilgrim freeze-frame character title card
        /// with an explicit Reward Preview, and lets the player Accept [A] or Brush Off [B].
        /// </summary>
        public void PlayInterceptionCard(NPCController npc, QuestOffer offer, Action onAccept, Action onDecline = null)
        {
            if (Active || offer == null) return;
            if (ModeSwitchManager.Instance != null && ModeSwitchManager.Instance.Active) return;
            StartCoroutine(InterceptionRoutine(npc, offer, onAccept, onDecline));
        }

        IEnumerator InterceptionRoutine(NPCController npc, QuestOffer offer, Action onAccept, Action onDecline)
        {
            Active = true;
            var gm = GameManager.Instance;
            gm?.Lock(this);

            var cam = CameraController.Instance;
            Transform prevFocus = cam != null ? cam.focusOverride : null;
            if (npc != null)
            {
                if (PlayerController.Instance != null) npc.FaceTarget(PlayerController.Instance.transform, 4f);
                npc.rig?.Talk(2.5f);
                if (cam != null) cam.focusOverride = npc.transform;
            }

            AudioManager.Play("whoosh", 0.85f, 1.15f);
            GameInput.Rumble(0.25f, 0.5f, 0.14f);

            // Dramatic Edgar Wright slow-mo freeze-frame
            Time.timeScale = 0.12f;

            UIKit.Clear(_cardRoot);
            // Subtle letterbox bars top & bottom for instant movie feel
            var topBar = UIKit.Panel(_cardRoot, "LetterboxTop", UIKit.Dark, false);
            UIKit.Place(topBar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1920, 82));
            var botBar = UIKit.Panel(_cardRoot, "LetterboxBot", UIKit.Dark, false);
            UIKit.Place(botBar.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1920, 82));

            // Angled Scott Pilgrim Character Title Card on the side
            var card = UIKit.Bordered(_cardRoot, "TitleCard", Pal.H("#181524"), offer.accent, 7f);
            UIKit.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(1120, 560));
            card.rectTransform.localRotation = Quaternion.Euler(0, 0, -1.6f);

            // Top neon ribbon: Character Name + Egyptian stat line
            var ribbon = UIKit.Panel(card.transform, "Ribbon", offer.accent, false);
            UIKit.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -12), new Vector2(1080, 118));
            var fg = (offer.accent == UIKit.Gold || offer.accent == UIKit.Cream) ? UIKit.Dark : Color.white;
            var nameLbl = UIKit.Label(ribbon.transform, offer.npcNameAr, 54, fg, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)nameLbl.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -6), new Vector2(1020, 68));
            var statLbl = UIKit.Label(ribbon.transform, offer.npcStatLineAr, 24, fg, TextAnchor.LowerCenter, false, true);
            UIKit.Place((RectTransform)statLbl.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(1020, 38));

            // Quest Title & Punchy 1-Line Pitch
            var qTitle = UIKit.Label(card.transform, offer.titleAr, 34, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)qTitle.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -148), new Vector2(1020, 48));
            var pitch = UIKit.Label(card.transform, "«" + offer.pitchLineAr + "»", 30, UIKit.Cream, TextAnchor.MiddleCenter, false, true);
            UIKit.Place((RectTransform)pitch.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -214), new Vector2(1000, 92));

            // EXPLICIT REWARD PREVIEW PILL (Gold bordered box clearly showing what you gain!)
            var rewardBox = UIKit.Bordered(card.transform, "RewardBox", Pal.H("#243B2E"), UIKit.Gold, 4f);
            UIKit.Place(rewardBox.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 128), new Vector2(980, 86));
            var rewardLbl = UIKit.Label(rewardBox.transform, "المكافأة لو قبلت:  " + offer.rewardPreviewAr, 28, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)rewardLbl.transform, 16, 6, 16, 6);

            // Choice state
            int choice = 0; // 1 = accept, -1 = decline
            var acceptBtn = UIKit.Btn(card.transform, $"يلا بينا! {GameInput.Glyph("jump")}", UIKit.Green, Color.white, 30, () => choice = 1, "AcceptQuest");
            UIKit.Place((RectTransform)acceptBtn.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60, 26), new Vector2(440, 78));

            var declineBtn = UIKit.Btn(card.transform, $"مش فاضيلك! {GameInput.Glyph("cancel")}", UIKit.Red, Color.white, 28, () => choice = -1, "DeclineQuest");
            UIKit.Place((RectTransform)declineBtn.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(60, 26), new Vector2(440, 78));

            UIKit.SelectFirst(card.transform);

            // Punch-in animation
            for (float t = 0f; t < 0.2f; t += Time.unscaledDeltaTime)
            {
                card.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.35f, 1f, t / 0.2f);
                yield return null;
            }
            card.rectTransform.localScale = Vector3.one;

            // Brief 0.25s guard so accidental held buttons don't insta-skip
            float guard = 0.25f;
            while (choice == 0)
            {
                float dt = Time.unscaledDeltaTime;
                if (guard > 0f) guard -= dt;
                else
                {
                    if (GameInput.JumpPressed || GameInput.InteractPressed) choice = 1;
                    else if (GameInput.CancelPressed || GameInput.PausePressed) choice = -1;
                }
                yield return null;
            }

            // Restore time, camera, and input lock cleanly
            Time.timeScale = 1f;
            UIKit.Clear(_cardRoot);
            if (cam != null) cam.focusOverride = prevFocus;
            gm?.Unlock(this);
            Active = false;

            if (choice == 1)
            {
                AudioManager.Play("ding", 0.85f, 1.15f);
                onAccept?.Invoke();
            }
            else
            {
                AudioManager.Play("clunk", 0.5f);
                onDecline?.Invoke();
            }
        }

        /// <summary>Scott Pilgrim-style 3D golden 1-EGP coin burst on quest completion / boss K.O.!</summary>
        public static void SpawnCoinExplosion(Vector3 worldPos, int count = 16, string bannerText = "فكة!!")
        {
            if (Instance == null) return;
            Instance.StartCoroutine(Instance.CoinExplosionRoutine(worldPos, count, bannerText));
        }

        IEnumerator CoinExplosionRoutine(Vector3 origin, int count, string bannerText)
        {
            if (!string.IsNullOrEmpty(bannerText))
                UIManager.ComicPop(bannerText, UIKit.Gold);

            var goldMat = MaterialLibrary.Emissive(UIKit.Gold, 1.8f);
            var coins = new Transform[count];
            var vels = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                var c = WorldKit.Cyl(null, "BurstCoin_" + i, origin + Vector3.up * 1.1f, 0.24f, 0.06f, goldMat, false, Quaternion.Euler(90, UnityEngine.Random.Range(0, 360), 0));
                coins[i] = c.transform;
                Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(2.2f, 6.0f);
                vels[i] = new Vector3(dir.x, UnityEngine.Random.Range(5.5f, 9.5f), dir.y);
            }

            float nextChime = 0f;
            int chimes = 0;
            for (float t = 0f; t < 1.35f; t += Time.deltaTime)
            {
                float dt = Time.deltaTime;
                nextChime -= dt;
                if (nextChime <= 0f && chimes < 6)
                {
                    AudioManager.Play("coin", 0.65f, 0.95f + chimes * 0.1f);
                    chimes++;
                    nextChime = 0.09f;
                }
                for (int i = 0; i < count; i++)
                {
                    if (coins[i] == null) continue;
                    vels[i].y -= 20f * dt;
                    Vector3 p = coins[i].position + vels[i] * dt;
                    if (p.y < origin.y + 0.15f)
                    {
                        p.y = origin.y + 0.15f;
                        vels[i].y = Mathf.Abs(vels[i].y) * 0.45f;
                        vels[i].x *= 0.78f; vels[i].z *= 0.78f;
                    }
                    coins[i].position = p;
                    coins[i].Rotate(0, 480f * dt, 0, Space.World);
                    if (t > 1.0f) coins[i].localScale = Vector3.one * Mathf.Lerp(1f, 0.01f, (t - 1.0f) / 0.35f);
                }
                yield return null;
            }
            for (int i = 0; i < count; i++)
                if (coins[i] != null) Destroy(coins[i].gameObject);
        }
    }
}
