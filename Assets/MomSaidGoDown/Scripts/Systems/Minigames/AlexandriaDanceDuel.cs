using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 5 — «رقص عريس الجنة إسكندراني» (Alexandria Shaabi / Mahraganat Call-and-Response Dance Duel!)
    /// Milestone 1: 1 complete playable Call-and-Response + Freestyle round for playtesting feel, timing & gestures.
    /// - Single flat Alexandrian street dance circle (zero ground collision jitter!)
    /// - 14 circling Alexandrian locals clapping & bouncing on the exact BPM beat
    /// - Randomly picks 1 of 3 opponents: Fish Seller, Tram Conductor, or Very Serious Grandmother
    /// - Swappable song (Resources/Audio/alex_dance_song) + editable DanceBeatMap + named DanceAnimSlots
    /// - Crowd Hype Meter replacing health bars + repeat-freestyle diminishing score penalty
    /// </summary>
    public static class AlexandriaDanceDuel
    {
        struct OpponentSpec
        {
            public string nameAr;
            public string titleAr;
            public CharacterStyle style;
            public bool usesStick;
            public Color propColor;
        }

        static OpponentSpec PickRandomOpponent()
        {
            int pick = UnityEngine.Random.Range(0, 3);
            if (pick == 0)
                return new OpponentSpec
                {
                    nameAr = "المعلم حمو — بيّاع السمك",
                    titleAr = "ملك المينا • شال إسكندراني",
                    style = new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#1565C0"), pants = Pal.H("#263238"), outfit = Outfit.Apron, hairStyle = HairStyle.Short, mustache = true, belly = 1.15f },
                    usesStick = false,
                    propColor = Pal.H("#00ACC1")
                };
            if (pick == 1)
                return new OpponentSpec
                {
                    nameAr = "عم زكريا — كمسري الترام",
                    titleAr = "ترام الرمل الأصفر • عصاية استعراض",
                    style = new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#283593"), pants = Pal.H("#1A237E"), accent = UIKit.Gold, hairStyle = HairStyle.Cap, mustache = true },
                    usesStick = true,
                    propColor = Pal.H("#8D5B34")
                };
            return new OpponentSpec
            {
                nameAr = "تيتة تفيدة — الجد جداً!",
                titleAr = "بصّتها بتجمّد الشارع • وقفات قاضية",
                style = new CharacterStyle { skin = Pal.Skins[0], shirt = Pal.H("#4A148C"), hair = Pal.H("#212121"), outfit = Outfit.Dress, hairStyle = HairStyle.Hijab, glasses = true, belly = 1.18f },
                usesStick = false,
                propColor = Pal.H("#AD1457")
            };
        }

        public static void Launch(Vector3 arenaOrigin, GameObject arenaRoot, Action onDone = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(qte => DuelRoutine(qte, arenaOrigin, arenaRoot, onDone));
        }

        static IEnumerator DuelRoutine(CinematicQTE qte, Vector3 origin, GameObject arenaRoot, Action onDone)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            // ---- 1. Build the Alexandrian Street Dance Circle (single clean floor, zero collision jitter!)
            var root = new GameObject("AlexandriaDanceCircle").transform;
            root.position = origin;
            var crowdRigs = new List<(Transform t, CharacterRig rig, Vector3 basePos)>();
            BuildAlexStreetCircle(root, crowdRigs);

            var beatMap = new DanceBeatMap();
            float spb = beatMap.SecondsPerBeat;

            // Position Player & Random Opponent facing each other inside the clapping circle!
            Vector3 playerPos = origin + new Vector3(-2.1f, 0.02f, 10f);
            Vector3 oppPos = origin + new Vector3(2.1f, 0.02f, 10f);
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.position = playerPos;
            player.transform.rotation = Quaternion.Euler(0, 90f, 0);

            var pSlots = player.gameObject.GetComponent<DanceAnimSlots>() ?? player.gameObject.AddComponent<DanceAnimSlots>();
            pSlots.rig = player.rig;
            pSlots.bpm = beatMap.bpm;
            pSlots.active = true;
            pSlots.SetBaseYaw(90f);
            pSlots.AttachFlourishProp(isStick: false, Pal.H("#E53935"));

            var oppSpec = PickRandomOpponent();
            var oppGo = CharacterBuilder.Build("AlexOpponent", oppSpec.style);
            oppGo.transform.SetParent(root, false);
            oppGo.transform.position = oppPos;
            var oSlots = oppGo.AddComponent<DanceAnimSlots>();
            oSlots.rig = oppGo.GetComponent<CharacterRig>();
            oSlots.bpm = beatMap.bpm;
            oSlots.active = true;
            oSlots.SetBaseYaw(-90f);
            oSlots.AttachFlourishProp(oppSpec.usesStick, oppSpec.propColor);

            if (camCtrl != null) camCtrl.enabled = false;

            // Start the swappable Alexandrian Shaabi track!
            var musicSrc = root.gameObject.AddComponent<AudioSource>();
            musicSrc.clip = beatMap.LoadOrSynthesizeTrack();
            musicSrc.loop = true;
            musicSrc.spatialBlend = 0f;
            musicSrc.volume = 0.45f * SaveManager.Settings.sfx;
            musicSrc.Play();

            // ---- 2. Build Clean Dance Duel HUD (Crowd Hype Meter, Combo Timeline, Beat Pulse, Gesture Legend)
            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;

            // Crowd Hype Meter (Replaces Health Bar!)
            var hypeFrame = UIKit.Bordered(stage, "CrowdHype", UIKit.Dark, UIKit.Gold, 5f);
            UIKit.Place(hypeFrame.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -96), new Vector2(780, 48));
            var hypeOppBg = UIKit.Panel(hypeFrame.transform, "OppFill", Pal.H("#880E4F"));
            UIKit.Stretch(hypeOppBg.rectTransform, 4, 4, 4, 4);
            var hypePlayerFill = UIKit.Panel(hypeFrame.transform, "PlayerFill", UIKit.Gold);
            hypePlayerFill.rectTransform.anchorMin = Vector2.zero; hypePlayerFill.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            hypePlayerFill.rectTransform.offsetMin = new Vector2(4, 4); hypePlayerFill.rectTransform.offsetMax = new Vector2(-4, -4);
            var hypeLbl = UIKit.Label(hypeFrame.transform, "حماس الجمهور (Crowd Hype)", 24, UIKit.Dark, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)hypeLbl.transform);

            // Phase Banner («دور الخصم! اتفرج» / «دورك! قلّده على الإيقاع!» / «فري ستايل!!»)
            var phaseLbl = UIKit.Label(stage, oppSpec.nameAr, 38, UIKit.Gold, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)phaseLbl.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -156), new Vector2(1100, 52));

            // 4-Slot Combo Strip (3 Call-and-Response Moves + 1 Freestyle Slot!)
            var slotFrames = new Image[4];
            var slotLabels = new RtlText[4];
            for (int i = 0; i < 4; i++)
            {
                float x = Mathf.Lerp(-360f, 360f, i / 3f);
                var sf = UIKit.Bordered(stage, "ComboSlot_" + i, new Color(0.1f, 0.1f, 0.16f, 0.85f), i == 3 ? UIKit.Gold : UIKit.Cream, 4f);
                UIKit.Place(sf.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(x, -238), new Vector2(215, 78));
                var sl = UIKit.Label(sf.transform, i == 3 ? "★ فري ستايل!" : "؟", 24, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
                UIKit.Stretch((RectTransform)sl.transform, 6, 4, 6, 4);
                slotFrames[i] = sf;
                slotLabels[i] = sl;
            }

            // Live Beat Pulse Ring (bottom-center — contracts cleanly on every beat so timing is obvious!)
            var beatRing = UIKit.Bordered(stage, "BeatRing", new Color(0, 0, 0, 0), UIKit.Gold, 6f);
            beatRing.sprite = UIKit.Circle; beatRing.type = Image.Type.Simple;
            var brf = beatRing.transform.Find("Fill"); if (brf != null) brf.gameObject.SetActive(false);
            UIKit.Place(beatRing.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 178), new Vector2(110, 110));
            var beatCore = UIKit.Bordered(stage, "BeatCore", UIKit.Dark, UIKit.Cream, 4f);
            beatCore.sprite = UIKit.Circle; beatCore.type = Image.Type.Simple;
            var bcf = beatCore.transform.Find("Fill")?.GetComponent<Image>();
            if (bcf != null) { bcf.sprite = UIKit.Circle; bcf.type = Image.Type.Simple; }
            UIKit.Place(beatCore.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 178), new Vector2(68, 68));
            var beatLbl = UIKit.Label(beatCore.transform, "♪", 32, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)beatLbl.transform);

            // Clean Bottom Move Legend
            var legendBg = UIKit.Bordered(stage, "Legend", new Color(0.08f, 0.06f, 0.14f, 0.90f), UIKit.Gold, 3f);
            UIKit.Place(legendBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 86), new Vector2(1420, 48));
            string legText =
                $"{DanceBeatMap.MoveGlyph(DanceMoveType.Spin)} اللفة   |   " +
                $"{DanceBeatMap.MoveGlyph(DanceMoveType.ShoulderShake)} هزّة الكتف   |   " +
                $"{DanceBeatMap.MoveGlyph(DanceMoveType.Footwork)} الخُطوة   |   " +
                $"{DanceBeatMap.MoveGlyph(DanceMoveType.SharpFreeze)} وقفة ثابتة";
            var legLbl = UIKit.Label(legendBg.transform, legText, 23, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)legLbl.transform);

            float crowdHype = 0.50f; // 0..1 (above 0.5 = Player winning the crowd!)
            float crowdCheerBoost = 0f;

            void AnimateCrowdAndBeat()
            {
                float songBeat = (musicSrc.time - beatMap.firstBeatOffset) / spb;
                float frac = songBeat - Mathf.Floor(songBeat);
                float pulse = 1f - frac; // 1 on beat, shrinks to 0
                beatRing.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(70f, 136f, pulse);
                beatRing.color = pulse > 0.78f ? UIKit.Green : UIKit.Gold;

                if (crowdCheerBoost > 0f) crowdCheerBoost = Mathf.Max(0f, crowdCheerBoost - Time.deltaTime * 2f);
                float hop = Mathf.Abs(Mathf.Sin(songBeat * Mathf.PI)) * (0.14f + crowdCheerBoost * 0.25f);
                foreach (var c in crowdRigs)
                {
                    if (c.t == null) continue;
                    c.t.position = c.basePos + Vector3.up * hop;
                    if (c.rig != null) c.rig.waving = true;
                }
                hypePlayerFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(crowdHype), 1f);
            }

            // ---- 3. INTRO CAMERA SWEEP AROUND THE CLAPPING ALEXANDRIAN CIRCLE (1.5s)
            UIManager.ComicPop("تحدي رقص عريس الجنة!!", UIKit.Gold);
            Vector3 circleMid = origin + new Vector3(0f, 1.3f, 10f);
            for (float t = 0f; t < 1.5f; t += Time.deltaTime)
            {
                float ang = Mathf.Lerp(-0.9f, 0.2f, t / 1.5f);
                cam.transform.position = circleMid + new Vector3(Mathf.Sin(ang) * 7.2f, 2.2f, -Mathf.Cos(ang) * 7.2f);
                cam.transform.LookAt(circleMid);
                AnimateCrowdAndBeat();
                yield return null;
            }

            // ---- 4. MILESTONE 1 — ROUND 1: CALL PHASE (Opponent performs 3 moves on the beat!)
            var combo = beatMap.roundCombos[0];
            phaseLbl.Set("راوند ١ — اتفرج على " + oppSpec.nameAr + "!");
            Vector3 oppCamPos = origin + new Vector3(-2.8f, 2.0f, 4.6f);

            for (int i = 0; i < combo.Length; i++)
            {
                var move = combo[i];
                oSlots.PlayMove(move, spb * 1.4f);
                slotFrames[i].color = DanceBeatMap.MoveColor(move);
                slotLabels[i].Set(DanceBeatMap.MoveGlyph(move) + "\n" + DanceBeatMap.MoveNameAr(move));
                AudioManager.Play("whoosh", 0.55f, 1.15f + i * 0.1f);

                float wait = spb * beatMap.beatsPerMove;
                for (float t = 0f; t < wait; t += Time.deltaTime)
                {
                    cam.transform.position = Vector3.Lerp(cam.transform.position, oppCamPos, Time.deltaTime * 6f);
                    cam.transform.LookAt(oppPos + Vector3.up * 1.2f);
                    AnimateCrowdAndBeat();
                    yield return null;
                }
            }

            // ---- 5. ROUND 1: RESPONSE PHASE + FREESTYLE BEAT!
            phaseLbl.Set("دورك! قلّد الحركات على الإيقاع + حركة فري ستايل!");
            Vector3 playerCamPos = origin + new Vector3(2.8f, 2.0f, 4.6f);
            var detector = new DanceGestureDetector();
            DanceMoveType lastFreestyle = DanceMoveType.None;
            int totalHits = 0;

            for (int step = 0; step < combo.Length + 1; step++)
            {
                bool isFreestyle = step == combo.Length;
                DanceMoveType expected = isFreestyle ? DanceMoveType.None : combo[step];
                detector.Reset();

                if (isFreestyle)
                {
                    phaseLbl.Set("★ فري ستايل!! اعمل أي حركة من عندك على الإيقاع! ★");
                    UIManager.ComicPop("فري ستايل!!", UIKit.Gold);
                }

                // Highlight active slot
                slotFrames[step].rectTransform.localScale = Vector3.one * 1.16f;
                float stepDur = spb * beatMap.beatsPerMove;
                float targetTime = stepDur * 0.55f; // sweet-spot beat inside the window
                bool resolved = false;

                for (float t = 0f; t < stepDur; t += Time.deltaTime)
                {
                    cam.transform.position = Vector3.Lerp(cam.transform.position, playerCamPos, Time.deltaTime * 6f);
                    cam.transform.LookAt(playerPos + Vector3.up * 1.2f);
                    AnimateCrowdAndBeat();

                    if (!resolved)
                    {
                        var performed = detector.Poll(Time.deltaTime);
                        if (performed != DanceMoveType.None)
                        {
                            resolved = true;
                            pSlots.PlayMove(performed, spb * 1.4f);

                            float timingErr = Mathf.Abs(t - targetTime);
                            bool correctMove = isFreestyle || performed == expected;

                            if (correctMove)
                            {
                                totalHits++;
                                bool repeatedFreestyle = isFreestyle && performed == lastFreestyle;
                                if (isFreestyle)
                                {
                                    lastFreestyle = performed;
                                    slotFrames[step].color = DanceBeatMap.MoveColor(performed);
                                    slotLabels[step].Set(DanceBeatMap.MoveNameAr(performed));
                                }

                                bool perfect = timingErr <= beatMap.perfectWindowSec;
                                float gain = perfect ? 0.14f : 0.09f;
                                if (repeatedFreestyle) gain *= 0.45f;
                                crowdHype = Mathf.Clamp01(crowdHype + gain);
                                crowdCheerBoost = perfect ? 1.0f : 0.5f;

                                AudioManager.Play("ding", 0.85f, perfect ? 1.35f : 1.05f);
                                GameInput.Rumble(0.25f, perfect ? 0.65f : 0.35f, 0.1f);
                                string pop = repeatedFreestyle ? "مكرّرة! نص النقط" : (perfect ? "عريس الجنة!! PERFECT!" : "حلوة! GOOD!");
                                UIManager.ComicPop(pop, perfect ? UIKit.Gold : UIKit.Green);
                            }
                            else
                            {
                                crowdHype = Mathf.Clamp01(crowdHype - 0.10f);
                                AudioManager.Play("error", 0.75f);
                                GameInput.Rumble(0.45f, 0.25f, 0.14f);
                                UIManager.ComicPop("حركة غلط!", UIKit.Red);
                            }
                        }
                    }
                    yield return null;
                }

                if (!resolved)
                {
                    crowdHype = Mathf.Clamp01(crowdHype - 0.10f);
                    AudioManager.Play("error", 0.7f);
                    UIManager.ComicPop("فاتك الإيقاع!", UIKit.Red);
                }
                slotFrames[step].rectTransform.localScale = Vector3.one;
            }

            // ---- 6. ROUND 1 FINISH & PAYOUT
            bool won = crowdHype >= 0.55f || totalHits >= 3;
            musicSrc.Stop();
            pSlots.active = false;
            oSlots.active = false;
            UIKit.Clear(stage);

            if (won)
            {
                AudioManager.Play("success", 1f);
                GameInput.Rumble(0.55f, 0.9f, 0.3f);
                UIManager.ComicPop("الجمهور اتجنن!! كسبت راوند ١!", UIKit.Gold);
                EdgarWrightDirector.SpawnCoinExplosion(playerPos, 24, "عريس الجنة!! +60ج");
                yield return new WaitForSeconds(1.25f);

                GameManager.Instance.Run.sideQuestsDone++;
                MoneyManager.Break200("alexandria_dance");
                MoneyManager.Add(60, "alexandria_favor");
                MoneyManager.AddScore(3000, "رقصة إسكندراني!");
                player.SpeedMultiplier = Mathf.Max(player.SpeedMultiplier, 1.18f);
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                UIManager.ComicPop("الخصم خد الجمهور! حاول تاني!", UIKit.Red);
                yield return new WaitForSeconds(1.0f);
            }

            // Cleanup & return cleanly to Cairo!
            if (cc != null) cc.enabled = true;
            if (camCtrl != null) camCtrl.enabled = true;
            UnityEngine.Object.Destroy(root.gameObject);

            ModeSwitchManager.Instance?.ExitSetpiece3D("رجعت شارع المحطة!", arenaRoot, () =>
            {
                if (won) UIManager.MamaToast("كسبت تحدي الرقص في إسكندرية! +60 جنيه + فكة!", null);
                onDone?.Invoke();
            });
        }

        static void BuildAlexStreetCircle(Transform root, List<(Transform t, CharacterRig rig, Vector3 basePos)> crowd)
        {
            var cobble = MaterialLibrary.Get(Pal.H("#D9CBB5"), 0.25f);
            var ringMat = MaterialLibrary.Emissive(UIKit.Gold, 1.1f);
            var seaMat = MaterialLibrary.Get(Pal.H("#00838F"), 0.85f);
            var bulbMat = MaterialLibrary.Emissive(Pal.H("#FFF59D"), 2.0f);

            // Single solid flat plaza floor (zero colliding overlap!) + golden dance circle outline
            WorldKit.Box(root, "DancePlaza", new Vector3(0, -0.25f, 10f), new Vector3(26f, 0.5f, 26f), cobble, true);
            WorldKit.Cyl(root, "DanceRing", new Vector3(0, 0.01f, 10f), 4.6f, 0.03f, ringMat, false);
            WorldKit.Box(root, "MediterraneanSea", new Vector3(0, -0.5f, 36f), new Vector3(80f, 0.4f, 32f), seaMat, false);

            // Iconic Yellow Alexandria Tram parked behind the street circle!
            var tram = WorldKit.Group(root, "ParkedYellowTram");
            tram.localPosition = new Vector3(0f, 0.1f, 20.5f);
            WorldKit.Box(tram, "Body", new Vector3(0, 1.7f, 0), new Vector3(13f, 3.2f, 2.8f), MaterialLibrary.Get(Pal.H("#FBC02D"), 0.5f), false);
            WorldKit.Box(tram, "Roof", new Vector3(0, 3.4f, 0), new Vector3(13.2f, 0.28f, 2.9f), MaterialLibrary.Get(Pal.H("#ECEFF1")), false);
            WorldKit.Box(tram, "Win", new Vector3(0, 2.2f, 0), new Vector3(11.4f, 1.0f, 2.88f), MaterialLibrary.Emissive(Pal.H("#B3E5FC"), 0.8f), false);

            // Overhead warm Alexandrian street festoon lights
            for (int l = -4; l <= 4; l++)
                WorldKit.Sphere(root, "Festoon_" + l, new Vector3(l * 1.5f, 4.6f, 10f), Vector3.one * 0.24f, bulbMat);

            // 14 Alexandrian locals circling the dancers, clapping & bouncing on the beat!
            int count = 14;
            for (int i = 0; i < count; i++)
            {
                float ang = (i / (float)count) * Mathf.PI * 2f;
                // Leave a clean opening on the front camera side (-Z)
                if (Mathf.Sin(ang) < -0.78f) continue;
                Vector3 pos = root.position + new Vector3(Mathf.Cos(ang) * 5.6f, 0.02f, 10f + Mathf.Sin(ang) * 5.6f);
                var local = CharacterBuilder.Build("AlexLocal_" + i, CharacterStyle.Random(new System.Random(1500 + i), female: i % 3 == 0));
                local.transform.SetParent(root, false);
                local.transform.position = pos;
                local.transform.LookAt(root.position + new Vector3(0, 0.02f, 10f));
                crowd.Add((local.transform, local.GetComponent<CharacterRig>(), pos));
            }
        }
    }
}
