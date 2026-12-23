using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 10 — «شوطة الكشري السريعة» (Authentic 3D Egyptian Koshary Counter!)
    /// - Takes place inside Ma'allem Sayed's tiled Koshary shop with real layered 3D Koshary bowls
    ///   (bowl rim + rice + brown lentils + yellow pasta + dark-red tomato salsa!)
    /// - 3 Authentic Egyptian Koshary Stations (ZERO cyan!):
    ///   1. LEFT (←):  «دقة» — Amber glass garlic-vinegar squeeze bottle that physically LIFTS, TILTS & SQUIRTS droplets!
    ///   2. UP   (↑):  «شطة» — Deep crimson chili-oil pot with a 3D metal ladle that SWINGS & SPLASHES fiery sauce!
    ///   3. RIGHT(→):  «بصل» — Wide stainless-steel tray heaped with crispy caramel fried onions that RAINS onto the bowl!
    /// </summary>
    public static class KosharySymphonyQuest
    {
        static readonly Vector3 InteriorOrigin = new Vector3(640f, 0f, -100f);

        class SlidingBowl
        {
            public Transform root;
            public int wanted; // 0 = Left (Da'aa), 1 = Up (Shatta), 2 = Right (Crispy Onions)
            public float x;
            public bool served;
            public bool missed;
            public RectTransform tagUi;
        }

        public static void Launch(NPCController sayed, Action onWin = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(qte => KosharyRoutine(qte, sayed, onWin));
        }

        static IEnumerator KosharyRoutine(CinematicQTE qte, NPCController sayed, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            Vector3 savedPos = player.transform.position;
            float savedYaw = player.transform.eulerAngles.y;
            if (camCtrl != null) camCtrl.enabled = false;

            // ---- 1. Build Authentic 3D Egyptian Koshary Shop Interior at (640, 0, -100)
            var roomRoot = new GameObject("Interior_Koshary").transform;
            roomRoot.position = InteriorOrigin;

            var tileWall = MaterialLibrary.Get(Pal.H("#FFF8E1"), 0.25f);
            var redTile = MaterialLibrary.Get(Pal.H("#C62828"), 0.3f);
            var steelMat = MaterialLibrary.Get(Pal.H("#CFD8DC"), 0.85f);
            var steelDark = MaterialLibrary.Get(Pal.H("#78909C"), 0.8f);
            var zoneMat = MaterialLibrary.Emissive(UIKit.Gold, 1.2f);

            // Authentic Koshary food materials (ZERO cyan!)
            var riceMat = MaterialLibrary.Get(Pal.H("#FFFDF5"), 0.2f);
            var lentilMat = MaterialLibrary.Get(Pal.H("#5D4037"), 0.25f);
            var pastaMat = MaterialLibrary.Get(Pal.H("#F4D06F"), 0.25f);
            var salsaMat = MaterialLibrary.Get(Pal.H("#B71C1C"), 0.45f);
            var daaaMat = MaterialLibrary.Get(Pal.H("#F5E6B3"), 0.65f);      // Warm garlic-vinegar amber-cream
            var shattaMat = MaterialLibrary.Emissive(Pal.H("#D50000"), 1.2f); // Fiery chili-oil crimson
            var onionMat = MaterialLibrary.Get(Pal.H("#8D4E18"), 0.3f);       // Crispy caramel fried onions
            var bowlRimMat = MaterialLibrary.Get(Pal.H("#D32F2F"), 0.5f);     // Classic red-rimmed Egyptian Koshary dish

            Color[] uiCols = { Pal.H("#F5D76E"), Pal.H("#D32F2F"), Pal.H("#8D4E18") };
            string[] uiLabels = { "← دقة", "↑ شطة", "→ بصل" };

            // Shop walls, menu sign, big steel Koshary cauldrons & Ma'allem Sayed
            WorldKit.Box(roomRoot, "Floor", new Vector3(0, -0.1f, 0), new Vector3(10f, 0.2f, 8f), MaterialLibrary.Get(Pal.H("#BCAAA4")), false);
            WorldKit.Box(roomRoot, "WallBack", new Vector3(0, 2.3f, 2.8f), new Vector3(10f, 4.6f, 0.3f), tileWall, false);
            WorldKit.Box(roomRoot, "RedBand", new Vector3(0, 1.5f, 2.62f), new Vector3(10f, 0.45f, 0.08f), redTile, false);
            WorldKit.Sign(roomRoot, "كشري المعلم سيد — دقة وشطة وبصل!", new Vector3(0, 3.2f, 2.58f), Quaternion.Euler(0, 180, 0), 5.6f, 0.8f, Pal.H("#B71C1C"), UIKit.Gold, 0.05f);

            for (int i = -1; i <= 1; i++)
                WorldKit.Cyl(roomRoot, "BigCauldron_" + i, new Vector3(i * 1.6f, 1.35f, 1.6f), 0.55f, 0.75f, steelMat, false);

            var sayedDummy = CharacterBuilder.Build("SayedInterior", new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#D84315"), outfit = Outfit.Apron, hairStyle = HairStyle.Bald, mustache = true, belly = 1.25f });
            sayedDummy.transform.SetParent(roomRoot, false);
            sayedDummy.transform.localPosition = new Vector3(0, 0.1f, 1.95f);
            sayedDummy.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var sRig = sayedDummy.GetComponent<CharacterRig>();
            if (sRig != null) { sRig.waving = true; sRig.Talk(10f); }

            // Stainless-steel counter + Glowing Gold Serving Mat in center
            WorldKit.Box(roomRoot, "SteelCounter", new Vector3(0, 0.55f, 0f), new Vector3(8.0f, 1.1f, 1.7f), steelMat, false);
            WorldKit.Box(roomRoot, "ServeMat", new Vector3(0, 1.11f, 0.18f), new Vector3(1.85f, 0.04f, 1.1f), zoneMat, false);

            // ---- 2. Build the 3 Authentic 3D Topping Stations in the Foreground!
            // Station 0 (LEFT): Glass Squeeze Bottle of Garlic-Vinegar Da'aa (دقة)
            var daaaBottle = WorldKit.Group(roomRoot, "Station_Daaa");
            daaaBottle.localPosition = new Vector3(-1.65f, 1.12f, -0.45f);
            WorldKit.Cyl(daaaBottle, "BottleBody", new Vector3(0, 0.24f, 0), 0.15f, 0.44f, daaaMat, false);
            WorldKit.Cyl(daaaBottle, "BottleNeck", new Vector3(0, 0.50f, 0), 0.07f, 0.12f, MaterialLibrary.Get(Color.white), false);
            WorldKit.Cyl(daaaBottle, "Spout", new Vector3(0, 0.60f, 0), 0.03f, 0.12f, MaterialLibrary.Get(UIKit.Red), false);

            // Station 1 (CENTER/UP): Fiery Chili-Oil Shatta Pot + Metal Ladle (شطة)
            var shattaPot = WorldKit.Group(roomRoot, "Station_Shatta");
            shattaPot.localPosition = new Vector3(0f, 1.12f, -0.48f);
            WorldKit.Cyl(shattaPot, "PotShell", new Vector3(0, 0.18f, 0), 0.28f, 0.34f, steelDark, false);
            WorldKit.Cyl(shattaPot, "ChiliOil", new Vector3(0, 0.33f, 0), 0.25f, 0.06f, shattaMat, false);
            var shattaLadle = WorldKit.Group(shattaPot, "LadlePivot");
            shattaLadle.localPosition = new Vector3(0, 0.36f, 0);
            WorldKit.Cyl(shattaLadle, "Handle", new Vector3(0.14f, 0.26f, -0.05f), 0.025f, 0.52f, steelMat, false, Quaternion.Euler(0, 0, -28));
            WorldKit.Cyl(shattaLadle, "Scoop", new Vector3(0, 0.02f, 0), 0.10f, 0.06f, shattaMat, false);

            // Station 2 (RIGHT): Wide Stainless Tray Heaped with Crispy Fried Onions (ورد بصل)
            var onionTray = WorldKit.Group(roomRoot, "Station_Onions");
            onionTray.localPosition = new Vector3(1.65f, 1.12f, -0.45f);
            WorldKit.Box(onionTray, "SteelTray", new Vector3(0, 0.08f, 0), new Vector3(0.75f, 0.14f, 0.52f), steelDark, false);
            for (int o = 0; o < 12; o++)
                WorldKit.Box(onionTray, "OnionCrisp_" + o,
                    new Vector3(UnityEngine.Random.Range(-0.26f, 0.26f), 0.17f + (o % 3) * 0.05f, UnityEngine.Random.Range(-0.16f, 0.16f)),
                    new Vector3(0.14f, 0.06f, 0.08f), onionMat, false, Quaternion.Euler(0, UnityEngine.Random.Range(0, 180), 0));

            // Camera angled over the counter so all 3 authentic containers + layered bowls are crystal clear!
            cam.transform.position = InteriorOrigin + new Vector3(0f, 2.55f, -2.85f);
            cam.transform.LookAt(InteriorOrigin + new Vector3(0f, 1.18f, 0.25f));

            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;
            var scoreLbl = UIKit.Label(stage, "الطلبات: 0 / 5", 42, UIKit.Gold, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)scoreLbl.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -96), new Vector2(420, 56));

            // World-projected static labels right below each of the 3 foreground containers so player knows what each one IS!
            Transform[] stationAnchors = { daaaBottle, shattaPot, onionTray };
            for (int s = 0; s < 3; s++)
            {
                Vector3 sp = cam.WorldToScreenPoint(stationAnchors[s].position + Vector3.down * 0.12f);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, new Vector2(sp.x, sp.y), null, out var lp))
                {
                    var pill = UIKit.Bordered(stage, "StationLabel_" + s, uiCols[s], UIKit.Dark, 3f);
                    UIKit.Place(pill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), lp + new Vector2(0, -34), new Vector2(160, 44));
                    var pl = UIKit.Label(pill.transform, uiLabels[s], 24, s == 0 ? UIKit.Dark : Color.white, TextAnchor.MiddleCenter, true, true);
                    UIKit.Stretch((RectTransform)pl.transform);
                }
            }

            // ---- 3. Quick 1.1s Visual Intro bouncing each authentic container!
            UIManager.ComicPop("ظبّط أطباق الكشري!!", Pal.H("#D84315"));
            for (int s = 0; s < 3; s++)
            {
                stationAnchors[s].localScale = Vector3.one * 1.3f;
                AudioManager.Play("coin", 0.6f, 1.05f + s * 0.18f);
                yield return new WaitForSecondsRealtime(0.32f);
                stationAnchors[s].localScale = Vector3.one;
            }

            // ---- 4. 7 Sliding Layered 3D Koshary Bowls + Live 3D Pour / Ladle / Sprinkle Animations!
            var bowls = new List<SlidingBowl>();
            int servedCount = 0;
            int spawned = 0;
            int totalBowls = 7;
            float spawnCd = 0.35f;
            float inputCd = 0f;

            while (spawned < totalBowls || bowls.Count > 0)
            {
                float dt = Time.unscaledDeltaTime;
                if (inputCd > 0f) inputCd -= dt;

                if (spawned < totalBowls)
                {
                    spawnCd -= dt;
                    if (spawnCd <= 0f)
                    {
                        spawned++;
                        spawnCd = 1.55f;
                        int wanted = UnityEngine.Random.Range(0, 3);
                        var bRoot = BuildLayeredKosharyDish(roomRoot, "KosharyDish_" + spawned, new Vector3(-3.8f, 1.14f, 0.2f),
                            steelMat, bowlRimMat, riceMat, lentilMat, pastaMat, salsaMat);

                        var aRt = UIKit.Rect(stage, "OrderTag_" + spawned);
                        UIKit.Place(aRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(138, 52));
                        var aBg = UIKit.Bordered(aRt, "BG", uiCols[wanted], UIKit.Dark, 4f);
                        UIKit.Stretch(aBg.rectTransform);
                        var aLbl = UIKit.Label(aRt, uiLabels[wanted], 26, wanted == 0 ? UIKit.Dark : Color.white, TextAnchor.MiddleCenter, true, true);
                        UIKit.Stretch((RectTransform)aLbl.transform);

                        bowls.Add(new SlidingBowl { root = bRoot, wanted = wanted, x = -3.8f, tagUi = aRt });
                        AudioManager.Play("coin", 0.4f, 1.5f);
                    }
                }

                // Read directional flick input (LS / RS / WASD)
                int flicked = -1;
                if (inputCd <= 0f)
                {
                    Vector2 inp = GameInput.Move;
                    if (inp.sqrMagnitude < 0.1f) inp = GameInput.RightStick;
                    if (inp.x < -0.52f) flicked = 0;
                    else if (inp.y > 0.52f) flicked = 1;
                    else if (inp.x > 0.52f) flicked = 2;
                    if (flicked >= 0) inputCd = 0.24f;
                }

                for (int i = bowls.Count - 1; i >= 0; i--)
                {
                    var b = bowls[i];
                    b.x += (b.served ? 6.0f : 2.15f) * dt;
                    b.root.localPosition = new Vector3(b.x, 1.14f, 0.2f);

                    if (b.tagUi != null)
                    {
                        Vector3 sp = cam.WorldToScreenPoint(b.root.position + Vector3.up * 0.55f);
                        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, new Vector2(sp.x, sp.y), null, out var lp))
                            b.tagUi.anchoredPosition = lp;
                        bool inZone = Mathf.Abs(b.x) < 1.25f;
                        b.tagUi.localScale = Vector3.one * (inZone ? 1.22f : 0.92f);
                    }

                    if (!b.served && !b.missed && flicked >= 0 && Mathf.Abs(b.x) < 1.35f)
                    {
                        if (flicked == b.wanted)
                        {
                            b.served = true;
                            servedCount++;
                            scoreLbl.Set($"الطلبات: {servedCount} / 5");
                            if (b.tagUi != null) b.tagUi.gameObject.SetActive(false);

                            // Play the real 3D pouring / ladling / onion-sprinkling animation!
                            if (flicked == 0)
                                qte.StartCoroutine(AnimateDaaaPour(roomRoot, daaaBottle, b.root, daaaMat));
                            else if (flicked == 1)
                                qte.StartCoroutine(AnimateShattaLadle(roomRoot, shattaLadle, b.root, shattaMat));
                            else
                                qte.StartCoroutine(AnimateOnionSprinkle(roomRoot, onionTray, b.root, onionMat));

                            AudioManager.Play("hit", 0.85f, 1.25f + servedCount * 0.05f);
                            GameInput.Rumble(0.25f, 0.55f, 0.08f);
                            UIManager.ComicPop(flicked == 1 ? "شطة مولّعة!!" : flicked == 0 ? "دقة بالتوم!" : "ورد مقرمش!", uiCols[flicked]);
                        }
                        else
                        {
                            b.missed = true;
                            AudioManager.Play("error", 0.75f);
                            UIManager.ComicPop("إضافة غلط!", UIKit.Red);
                        }
                        flicked = -1;
                    }

                    if (b.x > 4.0f)
                    {
                        if (b.tagUi != null) UnityEngine.Object.Destroy(b.tagUi.gameObject);
                        UnityEngine.Object.Destroy(b.root.gameObject);
                        bowls.RemoveAt(i);
                    }
                }
                yield return null;
            }

            // Cleanup & restore back to street
            UnityEngine.Object.Destroy(roomRoot.gameObject);
            player.Teleport(savedPos, savedYaw);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            if (servedCount >= 5)
            {
                AudioManager.Play("success", 0.95f);
                var run = GameManager.Instance.Run;
                run.sideQuestsDone++;
                if (MoneyManager.HasUnbroken200) MoneyManager.Break200("koshary_symphony");
                MoneyManager.Add(35, "koshary_rush");
                MoneyManager.AddScore(1200, "كشري سوبر!!");
                UIManager.MamaToast($"ظبّطت {servedCount}/7 أطباق كشري! سرعة شطة 30ث + فكة!", null);
                EdgarWrightDirector.SpawnCoinExplosion(savedPos, 20, "سرعة شطة!! +35ج");
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                TimerManager.Instance?.Penalty(10f);
                UIManager.Toast($"ظبّطت {servedCount}/7 بس! حاول تاني مع المعلم سيد!", UIKit.Red, 2.5f);
            }
        }

        /// <summary>Builds a recognizable layered Egyptian Koshary bowl (red-rimmed dish, rice, lentils, pasta, tomato salsa).</summary>
        static Transform BuildLayeredKosharyDish(Transform parent, string name, Vector3 localPos,
            Material steel, Material rim, Material rice, Material lentil, Material pasta, Material salsa)
        {
            var t = WorldKit.Group(parent, name);
            t.localPosition = localPos;
            // Tapered dish base + wider classic red rim
            WorldKit.Cyl(t, "DishBase", new Vector3(0, 0.06f, 0), 0.30f, 0.12f, steel, false);
            WorldKit.Cyl(t, "DishRim", new Vector3(0, 0.15f, 0), 0.42f, 0.08f, rim, false);
            // Layered Koshary ingredients visible inside the dish!
            WorldKit.Cyl(t, "RiceBase", new Vector3(0, 0.18f, 0), 0.37f, 0.05f, rice, false);
            WorldKit.Cyl(t, "Lentils", new Vector3(-0.08f, 0.21f, 0.04f), 0.18f, 0.04f, lentil, false);
            WorldKit.Box(t, "PastaA", new Vector3(0.08f, 0.22f, -0.05f), new Vector3(0.24f, 0.05f, 0.18f), pasta, false, Quaternion.Euler(0, 22, 0));
            WorldKit.Cyl(t, "TomatoSalsa", new Vector3(0, 0.23f, 0), 0.22f, 0.04f, salsa, false);
            return t;
        }

        /// <summary>Lifts the glass Da'aa squeeze bottle, tilts it over the dish, and squirts golden droplets onto it!</summary>
        static IEnumerator AnimateDaaaPour(Transform room, Transform bottle, Transform dish, Material daaaMat)
        {
            Vector3 home = bottle.localPosition;
            Vector3 over = new Vector3(-0.25f, 1.72f, 0.05f);
            for (float t = 0f; t < 0.14f; t += Time.unscaledDeltaTime)
            {
                if (bottle == null) yield break;
                float k = t / 0.14f;
                bottle.localPosition = Vector3.Lerp(home, over, k);
                bottle.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, -130f, k));
                yield return null;
            }
            // Squirt golden Da'aa droplets onto the dish!
            if (dish != null)
            {
                WorldKit.Cyl(dish, "DaaaGloss", new Vector3(0, 0.255f, 0), 0.28f, 0.02f, daaaMat, false);
                for (int d = 0; d < 5; d++)
                {
                    var drop = WorldKit.Box(room, "Drop_" + d, over + new Vector3(UnityEngine.Random.Range(-0.12f, 0.12f), -0.2f - d * 0.06f, 0.1f), Vector3.one * 0.06f, daaaMat, false);
                    UnityEngine.Object.Destroy(drop, 0.18f);
                }
            }
            for (float t = 0f; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                if (bottle == null) yield break;
                float k = t / 0.18f;
                bottle.localPosition = Vector3.Lerp(over, home, k);
                bottle.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-130f, 0, k));
                yield return null;
            }
            if (bottle != null) { bottle.localPosition = home; bottle.localRotation = Quaternion.identity; }
        }

        /// <summary>Swings the metal ladle forward over the bowl and splashes fiery red Shatta chili oil onto it!</summary>
        static IEnumerator AnimateShattaLadle(Transform room, Transform ladle, Transform dish, Material shattaMat)
        {
            Vector3 home = ladle.localPosition;
            Vector3 over = new Vector3(0f, 0.65f, 0.58f);
            for (float t = 0f; t < 0.14f; t += Time.unscaledDeltaTime)
            {
                if (ladle == null) yield break;
                float k = t / 0.14f;
                ladle.localPosition = Vector3.Lerp(home, over, k);
                ladle.localRotation = Quaternion.Euler(Mathf.Lerp(0, 65f, k), 0, 0);
                yield return null;
            }
            if (dish != null)
            {
                WorldKit.Cyl(dish, "ShattaPool", new Vector3(0, 0.26f, 0), 0.25f, 0.03f, shattaMat, false);
                for (int f = 0; f < 5; f++)
                {
                    var spark = WorldKit.Box(room, "Flame_" + f, dish.localPosition + new Vector3(UnityEngine.Random.Range(-0.18f, 0.18f), 0.35f + f * 0.08f, 0), Vector3.one * 0.09f, shattaMat, false);
                    UnityEngine.Object.Destroy(spark, 0.22f);
                }
            }
            for (float t = 0f; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                if (ladle == null) yield break;
                float k = t / 0.18f;
                ladle.localPosition = Vector3.Lerp(over, home, k);
                ladle.localRotation = Quaternion.Euler(Mathf.Lerp(65f, 0, k), 0, 0);
                yield return null;
            }
            if (ladle != null) { ladle.localPosition = home; ladle.localRotation = Quaternion.identity; }
        }

        /// <summary>Tosses a shower of crispy caramel-brown fried onions arcing from the tray onto the top of the Koshary dish!</summary>
        static IEnumerator AnimateOnionSprinkle(Transform room, Transform tray, Transform dish, Material onionMat)
        {
            tray.localScale = new Vector3(1.18f, 0.85f, 1.18f);
            var bits = new List<Transform>();
            Vector3 start = tray.localPosition + Vector3.up * 0.25f;
            for (int o = 0; o < 8; o++)
            {
                var bit = WorldKit.Box(room, "FlyOnion_" + o, start, new Vector3(0.11f, 0.05f, 0.07f), onionMat, false);
                bits.Add(bit.transform);
            }
            for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.22f;
                Vector3 end = dish != null ? dish.localPosition + Vector3.up * 0.26f : new Vector3(0, 1.4f, 0.2f);
                for (int o = 0; o < bits.Count; o++)
                {
                    if (bits[o] == null) continue;
                    Vector3 p = Vector3.Lerp(start, end + new Vector3((o - 3.5f) * 0.05f, 0, (o % 3 - 1) * 0.06f), k);
                    p.y += Mathf.Sin(k * Mathf.PI) * (0.45f + (o % 3) * 0.12f);
                    bits[o].localPosition = p;
                    bits[o].Rotate(360f * Time.unscaledDeltaTime, 240f * Time.unscaledDeltaTime, 0);
                }
                yield return null;
            }
            foreach (var b in bits) if (b != null) UnityEngine.Object.Destroy(b.gameObject);
            if (dish != null)
            {
                for (int o = 0; o < 6; o++)
                    WorldKit.Box(dish, "TopOnion_" + o,
                        new Vector3(UnityEngine.Random.Range(-0.18f, 0.18f), 0.27f, UnityEngine.Random.Range(-0.16f, 0.16f)),
                        new Vector3(0.11f, 0.05f, 0.07f), onionMat, false, Quaternion.Euler(0, o * 35f, 0));
            }
            if (tray != null) tray.localScale = Vector3.one;
        }
    }
}
