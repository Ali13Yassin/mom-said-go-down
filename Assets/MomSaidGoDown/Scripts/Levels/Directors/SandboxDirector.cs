using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Phase 1 + Phase 2 Arcade Director for «شارع المحطة»:
    /// - Rolls 1 of 6 Day Modifiers with a Scott Pilgrim comic splash screen
    /// - Shuffles roadblocks (Street Wedding marquee, Floor 4 Movers, Payday Fakka coins)
    /// - Drives shortcuts: Walkable Roof + Clothesline Zipline + Balcony Basket (السبت) lift
    /// - Manages 200 EGP Fakka economy, Mama's Patience escalation, Mido chaser, and «تفتيش ماما» S+..F Inspection.
    /// </summary>
    public class SandboxDirector : LevelDirector
    {
        public NPCController mom, bawab, ahwaNpc, koshkNpc, kosharyNpc, grocerNpc, bakerNpc, makwagiNpc;
        public MidoChaser mido;
        public Transform doorHinge;
        public Transform bakeryTarget, groceryTarget, homeTarget;
        public GameObject weddingRoadblock, moversRoadblock;
        public Vector3 ziplineStart, ziplineEnd;
        public AlexandriaRunner alexandriaRunner;
        public Vector3 alexandriaOrigin;
        public GameObject houdaNpc;

        bool _doorOpen, _visitedStreet, _busyMove, _finishing, _elevatorBroken, _mamaCheckFired, _alexDone, _houdaDefeated;
        int _coinsPicked;
        DayModifierInfo _modifier;
        WalletScenarioInfo _wallet;
        Transform _antarCat;
        readonly List<StreetInterrupter> _interrupters = new List<StreetInterrupter>();

        protected override void OnBegin()
        {
            // 1. Roll randomized Wallet Scenario (Unbroken 200 / Tight Exact Cash / Mixed Bills / Impossible Craving) + Starter List
            _wallet = RunRandomizer.SetupRunEconomy(Run);

            // 2. Roll 1 of 6 Day Modifiers & shuffle roadblocks
            _modifier = DayModifiers.Roll();
            Run.dayModifierId = _modifier.id;
            ApplyDayModifier(_modifier);

            // 3. Independent 50/50 Floor 4 movers shuffle
            if (moversRoadblock != null)
                moversRoadblock.SetActive(Random.value < 0.5f);

            // 4. Attach Ambient Street Barks, Spatial 3D Ahwa Radio & spawn Randomized Active Street Interrupters!
            AudioManager.Music(""); // Ambient-first soundscape: let real Cairo ambience + 3D Ahwa radio carry the vibe!
            AudioManager.SpawnSpatialAmbience("amb_ahwa", new Vector3(20f, 1.8f, -17.2f), 22f, 0.36f);
            if (GetComponent<AmbientStreetBarks>() == null) gameObject.AddComponent<AmbientStreetBarks>();
            SetupRandomizedStreetInterrupters();

            UIManager.Instance.RefreshHud();
            Mark(doorHinge, 2.5f);

            After(0.4f, () =>
            {
                UIManager.ShowModifierSplash(_modifier);
                UIManager.MamaToast("هات عيش وتعالى بسرعة!", "bread_baladi");
            });
            After(3.6f, () =>
            {
                UIManager.ShowWalletSplash(_wallet);
            });
        }

        void SetupRandomizedStreetInterrupters()
        {
            // Fallback lookups so Phase A works even before running "1. Build Everything"
            var allNpcs = FindObjectsByType<NPCController>(FindObjectsSortMode.None);
            if (ahwaNpc == null) ahwaNpc = allNpcs.FirstOrDefault(n => n.name.Contains("صبي القهوة") || n.GetComponent<EventInteractable>()?.id == "break_200_ahwa");
            if (koshkNpc == null) koshkNpc = allNpcs.FirstOrDefault(n => n.name.Contains("عم مجدي"));
            if (kosharyNpc == null) kosharyNpc = allNpcs.FirstOrDefault(n => n.name.Contains("المعلم سيد"));
            if (grocerNpc == null) grocerNpc = allNpcs.FirstOrDefault(n => n.name.Contains("Cashier") || n.name.Contains("الحاج مرزوق"));
            if (bakerNpc == null) bakerNpc = allNpcs.FirstOrDefault(n => n.name.Contains("Baker") || n.name.Contains("الأسطى رجب"));
            if (makwagiNpc == null) makwagiNpc = allNpcs.FirstOrDefault(n => n.name.Contains("فوزي") || n.name.Contains("Makwagi"));
            var houdaCtrl = houdaNpc != null ? houdaNpc.GetComponent<NPCController>() : null;

            // Spawn cute stylized 3D Boss Cat «عنتر» & Captain Sika (Tok-Tok Drift!)
            var antarNpc = SpawnAntarBossCat();
            _antarCat = antarNpc.transform;
            var sikaNpc = SpawnCaptainSika();

            var pool = new List<(string id, NPCController npc, string shout, QuestOffer offer)>();

            if (houdaCtrl != null)
                pool.Add(("houda_sayes", houdaCtrl, "رايح فين يا كابتن؟ الشارع ده تبعي!", new QuestOffer
                {
                    id = "houda_sayes",
                    npcNameAr = "حودة السايس",
                    npcStatLineAr = "المهنة: إمبراطور الركنة  •  السلاح: صفارة نحاس وقُمع",
                    titleAr = "حودة السايس — راوند ١!",
                    pitchLineAr = "عايز تعدّي من الزقاق بتاعي؟ هات ٢٠ جنيه يا إما تنزل لي راوند ١!",
                    rewardPreviewAr = "فتح زقاق الاختصار + 40 جنيه كاش + 2500 نقطة",
                    accent = Pal.H("#AD1457"),
                    onAccept = () => GameEvents.Raise("interact:challenge_houda")
                }));

            if (koshkNpc != null && alexandriaRunner != null)
                pool.Add(("alex_fridge", koshkNpc, "يا بطل! عندي ليك مشوار إسكندرية في ٦٠ ثانية!", new QuestOffer
                {
                    id = "alex_fridge",
                    npcNameAr = "عم مجدي بتاع الكشك",
                    npcStatLineAr = "المهنة: حارس تلاجة إسكندرية  •  السر: بوابة الكورنيش",
                    titleAr = "مشوار إسكندرية في ٦٠ ثانية!",
                    pitchLineAr = "خش من تلاجة الكوكاكولا اللي ورا، هات كبدة إسكندراني وارجع قبل ما تقفل!",
                    rewardPreviewAr = "فكّ الـ 200 + 50 جنيه كاش + سرعة إسكندراني + 3000 نقطة",
                    accent = Pal.H("#00838F"),
                    onAccept = () => GameEvents.Raise("interact:ask_fridge_alex")
                }));

            if (ahwaNpc != null)
                pool.Add(("ahwa_fakka", ahwaNpc, "يا نجم! تعالى القهوة أفكّلك فلوسك!", new QuestOffer
                {
                    id = "ahwa_fakka",
                    npcNameAr = "صبي القهوة",
                    npcStatLineAr = "المهنة: صبي قهوة المحطة  •  الخبرة: ملوك الفكة",
                    titleAr = "فزعة القهوة والفكة!",
                    pitchLineAr = "شايفك متعطل يا بطل! ظبّطلي صينية الشاي ثانية وهفكّلك فلوسك وأكرمك!",
                    rewardPreviewAr = "فكّ الـ 200 فوراً + 25 جنيه كاش + 500 نقطة",
                    accent = UIKit.Gold,
                    onAccept = () => CompleteAhwaFavor()
                }));

            if (bawab != null)
                pool.Add(("bawab_alibi", bawab, "استنى هنا يا أستاذ! إنت دايس على السلم الممسوح!", new QuestOffer
                {
                    id = "bawab_alibi",
                    npcNameAr = "عم عبده البواب",
                    npcStatLineAr = "المهنة: حارس العمارة  •  المهارة: تغطية قدام ماما",
                    titleAr = "تغطية عم عبده البواب!",
                    pitchLineAr = "لسه ماسح المدخل بفينيك! ظبّطني بس وهجمّد عصبية ماما 90 ثانية!",
                    rewardPreviewAr = "تجميد صبر ماما 90 ثانية + 30 جنيه كاش + 750 نقطة",
                    accent = UIKit.Teal,
                    onAccept = () => CompleteBawabFavor()
                }));

            if (kosharyNpc != null)
                pool.Add(("koshary_rush", kosharyNpc, "ارمي! تعالى ساعدني في زحمة الكشري!", new QuestOffer
                {
                    id = "koshary_rush",
                    npcNameAr = "المعلم سيد كشري",
                    npcStatLineAr = "المهنة: أسرع معلقة في مصر  •  السلاح: شطة مولّعة",
                    titleAr = "شوطة الكشري السريعة!",
                    pitchLineAr = "الزباين هتموتني! ظبّط الدقة والشطة على السير وخد فكة وسرعة شطة!",
                    rewardPreviewAr = "فكّ الـ 200 + سرعة شطة 30 ثانية + 35 جنيه + 1200 نقطة",
                    accent = Pal.H("#E65100"),
                    onAccept = () => DebugStartKosharySymphony()
                }));

            if (sikaNpc != null)
                pool.Add(("toktok_drift", sikaNpc, "اركب يا نجم! امسك المراية دي بعمرك!", new QuestOffer
                {
                    id = "toktok_drift",
                    npcNameAr = "الكابتن سيكا",
                    npcStatLineAr = "العمر: 14 سنة  •  التوك توك: ليد أزرق وسماعات فرح",
                    titleAr = "دريفت التوك توك والمراية!",
                    pitchLineAr = "المنافس كسر عليّا! اعكس ليزر الفرح بالمراية وخد ×3 فوضى و45 جنيه!",
                    rewardPreviewAr = "×3 مضاعف فوضى + 45 جنيه كاش + 1800 نقطة",
                    accent = Pal.H("#FF1744"),
                    onAccept = () => DebugStartTokTokDrift()
                }));

            if (makwagiNpc != null)
                pool.Add(("makwagi_iron", makwagiNpc, "الحق قميص أبوك قبل ما المكوة تنفجر!", new QuestOffer
                {
                    id = "makwagi_iron",
                    npcNameAr = "الأسطى فوزي المكوجي",
                    npcStatLineAr = "السلاح: مكوة رجل حديد  •  الحرارة: 900 درجة",
                    titleAr = "إعصار المكوجي!",
                    pitchLineAr = "اكوي قميص أبوك بسرعة قبل ما يطير في الشارع تحت الميكروباص!",
                    rewardPreviewAr = "قميص بابا ببلاش + 2500 نقطة بونص سري!",
                    accent = Pal.H("#00695C"),
                    onAccept = () => DebugStartMakwagiIron()
                }));

            if (grocerNpc != null)
                pool.Add(("chiclets_duel", grocerNpc, "يا كابتن! تعالى عندي لبان بالباقي... قصدي فكة!", new QuestOffer
                {
                    id = "chiclets_duel",
                    npcNameAr = "الحاج مرزوق البقال",
                    npcStatLineAr = "المهنة: ملك البقالة  •  السلاح: ٦ علب لبان شيكليتس",
                    titleAr = "البقال وحرب اللبان!",
                    pitchLineAr = "تراهن إنك تقدر تاخد الفكة بالجنيه من غير ما أضحك عليك بلبان شيكليتس؟",
                    rewardPreviewAr = "كارت الفكة (مفيش لبان تاني!) + فكّ الـ 200 + 35 جنيه + 1200 نقطة",
                    accent = UIKit.Red,
                    onAccept = () => ChicletsDuelQuest.Launch(grocerNpc, () => MarkInterrupterDone("chiclets_duel"))
                }));

            if (bakerNpc != null)
                pool.Add(("bakery_queue", bakerNpc, "الطابور ٣٠ واحد! الحق خطة الروبابيكيا!", new QuestOffer
                {
                    id = "bakery_queue",
                    npcNameAr = "الأسطى رجب والحاجة كوثر",
                    npcStatLineAr = "المهنة: أسرع مطرحة عيش  •  العقبة: الحاجة كوثر من ٦ الصبح",
                    titleAr = "طابور الفرن البلدي!",
                    pitchLineAr = "الطابور واقف! شدّهم بميكروفون الروبابيكيا واستلقى ٥ أرغفة سخن من على المطرحة!",
                    rewardPreviewAr = "5 عيش بلدي ببلاش + سرعة عيش سخن + 1100 نقطة",
                    accent = Pal.H("#D84315"),
                    onAccept = () => BakeryInfiltrationQuest.Launch(bakerNpc, () => MarkInterrupterDone("bakery_queue"))
                }));

            if (antarNpc != null)
                pool.Add(("cat_cartel", antarNpc, "ميااااو! (عدّي الشاورما يا كابتن!)", new QuestOffer
                {
                    id = "cat_cartel",
                    npcNameAr = "عنتر — زعيم قطط الشارع",
                    npcStatLineAr = "المهنة: رئيس عصابة الزقاق  •  نقطة الضعف: شاورما فراخ",
                    titleAr = "زعيم قطط الشارع!",
                    pitchLineAr = "ميااااو! ارمي شاورما لعصابتي وهنحرسك ونطفّش أخوك ميدو من الشارع!",
                    rewardPreviewAr = "حراسة القطط (تطفّش ميدو!) + 30 جنيه + 1400 نقطة",
                    accent = Pal.H("#FF6F00"),
                    onAccept = () => CatCartelQuest.Launch(_antarCat, () => MarkInterrupterDone("cat_cartel"))
                }));

            // Randomly activate 5 out of the 8-quest pool so every run has a lively, fresh mix of street interrupters!
            var pickedIds = RunRandomizer.PickActiveQuests(pool.Select(p => p.id), Mathf.Min(5, pool.Count));
            foreach (var entry in pool)
            {
                if (!pickedIds.Contains(entry.id) || entry.npc == null) continue;
                var si = entry.npc.gameObject.AddComponent<StreetInterrupter>();
                si.npc = entry.npc;
                si.offer = entry.offer;
                si.shoutText = entry.shout;
                _interrupters.Add(si);
            }
        }

        void MarkInterrupterDone(string id)
        {
            foreach (var si in _interrupters)
                if (si != null && si.offer != null && si.offer.id == id)
                    si.MarkCompleted();
        }

        void CompleteAhwaFavor()
        {
            MarkInterrupterDone("ahwa_fakka");
            if (MoneyManager.HasUnbroken200) MoneyManager.Break200("ahwa_favor");
            MoneyManager.Add(25, "ahwa_tip");
            Run.sideQuestsDone++;
            MoneyManager.AddScore(500, "جدعنة القهوة!");
            Achievements.Unlock("good_listener");
            if (PlayerController.Instance != null)
                EdgarWrightDirector.SpawnCoinExplosion(PlayerController.Instance.transform.position, 16, "فكة +25 جنيه!");
        }

        void CompleteBawabFavor()
        {
            MarkInterrupterDone("bawab_alibi");
            TimerManager.Instance?.FreezePatience(90f);
            MoneyManager.Add(30, "bawab_tip");
            Run.sideQuestsDone++;
            MoneyManager.AddScore(750, "تغطية عم عبده!");
            if (PlayerController.Instance != null)
                EdgarWrightDirector.SpawnCoinExplosion(PlayerController.Instance.transform.position, 18, "ماما متجمّدة 90ث!");
        }

        void CompleteKosharyFavor()
        {
            MarkInterrupterDone("koshary_rush");
            if (MoneyManager.HasUnbroken200) MoneyManager.Break200("koshary_favor");
            MoneyManager.Add(30, "koshary_tip");
            Run.sideQuestsDone++;
            MoneyManager.AddScore(800, "شطة سوبر!");
            StartCoroutine(KosharyTurboRoutine());
            if (PlayerController.Instance != null)
                EdgarWrightDirector.SpawnCoinExplosion(PlayerController.Instance.transform.position, 18, "سرعة شطة!!");
        }

        IEnumerator KosharyTurboRoutine()
        {
            var p = PlayerController.Instance;
            if (p == null) yield break;
            float prev = p.SpeedMultiplier;
            p.SpeedMultiplier = Mathf.Max(prev, 1.38f);
            yield return new WaitForSeconds(30f);
            if (p != null) p.SpeedMultiplier = prev;
        }

        NPCController SpawnAntarBossCat()
        {
            var go = new GameObject("Antar_BossCat");
            go.transform.position = new Vector3(SandboxBuilder.EastStreetX - 5.2f, 0.15f, SandboxBuilder.BackAlleyZ);
            var orange = MaterialLibrary.Get(Pal.H("#EF6C00"), 0.25f);
            var stripe = MaterialLibrary.Get(Pal.H("#4E342E"), 0.2f);
            var eyeGold = MaterialLibrary.Emissive(UIKit.Gold, 1.8f);
            // Chubby stylized Cairo boss cat body + head + ears + tail + golden eye patch
            WorldKit.Box(go.transform, "Body", new Vector3(0, 0.42f, 0), new Vector3(0.58f, 0.48f, 0.85f), orange, false);
            WorldKit.Box(go.transform, "Head", new Vector3(0, 0.72f, 0.44f), new Vector3(0.46f, 0.42f, 0.44f), orange, false);
            WorldKit.Box(go.transform, "EarL", new Vector3(-0.15f, 1.0f, 0.46f), new Vector3(0.12f, 0.18f, 0.1f), stripe, false);
            WorldKit.Box(go.transform, "EarR", new Vector3(0.15f, 1.0f, 0.46f), new Vector3(0.12f, 0.18f, 0.1f), stripe, false);
            WorldKit.Box(go.transform, "Tail", new Vector3(0, 0.72f, -0.52f), new Vector3(0.12f, 0.55f, 0.12f), stripe, false, Quaternion.Euler(-25, 0, 0));
            WorldKit.Box(go.transform, "Eye", new Vector3(0.11f, 0.76f, 0.67f), new Vector3(0.09f, 0.09f, 0.04f), eyeGold, false);
            WorldKit.Box(go.transform, "Patch", new Vector3(-0.11f, 0.76f, 0.67f), new Vector3(0.12f, 0.1f, 0.04f), MaterialLibrary.Get(UIKit.Dark), false);
            var npc = go.AddComponent<NPCController>();
            npc.mode = NPCMode.Idle;
            return npc;
        }

        NPCController SpawnCaptainSika()
        {
            var style = new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#00E5FF"), pants = Pal.H("#212121"), hairStyle = HairStyle.Cap, glasses = true };
            var go = CharacterBuilder.Build("CaptainSika", style);
            go.transform.position = new Vector3(-28f, 0.15f, -30.5f);
            go.transform.rotation = Quaternion.Euler(0, 0, 0);
            var npc = go.AddComponent<NPCController>();
            npc.mode = NPCMode.Idle;
            npc.waveAtPlayer = true;
            return npc;
        }

        public void DebugStartChicletsDuel() => ChicletsDuelQuest.Launch(grocerNpc, () => MarkInterrupterDone("chiclets_duel"));
        public void DebugStartBakeryQuest() => BakeryInfiltrationQuest.Launch(bakerNpc, () => MarkInterrupterDone("bakery_queue"));
        public void DebugStartCatCartel() => CatCartelQuest.Launch(_antarCat, () => MarkInterrupterDone("cat_cartel"));
        public void DebugStartTokTokDrift() => TokTokDriftQuest.Launch(() => MarkInterrupterDone("toktok_drift"));
        public void DebugStartMakwagiIron() => MakwagiIronQuest.Launch(makwagiNpc, () => MarkInterrupterDone("makwagi_iron"));
        public void DebugStartKosharySymphony() => KosharySymphonyQuest.Launch(kosharyNpc, () => { MarkInterrupterDone("koshary_rush"); StartCoroutine(KosharyTurboRoutine()); });

        public void DebugCycleWallet()
        {
            var kinds = (WalletScenarioKind[])System.Enum.GetValues(typeof(WalletScenarioKind));
            int nextIdx = (System.Array.FindIndex(kinds, k => k.ToString().ToLower().Contains(Run.walletScenario.Split('_')[0])) + 1) % kinds.Length;
            _wallet = RunRandomizer.SetupRunEconomy(Run, kinds[nextIdx]);
            UIManager.Instance.RefreshHud();
            UIManager.ShowWalletSplash(_wallet);
        }

        void ApplyDayModifier(DayModifierInfo mod)
        {
            switch (mod.kind)
            {
                case DayModifierKind.FridayRush:
                    foreach (var tm in FindObjectsByType<TrafficMover>(FindObjectsSortMode.None)) tm.speed *= 1.45f;
                    foreach (var n in FindObjectsByType<NPCController>(FindObjectsSortMode.None)) n.walkSpeed *= 1.45f;
                    break;

                case DayModifierKind.DerbyNight:
                    StartCoroutine(DerbyGoalRoutine());
                    break;

                case DayModifierKind.PowerCut:
                    _elevatorBroken = true;
                    RenderSettings.ambientIntensity *= 0.65f;
                    break;

                case DayModifierKind.SurpriseGuests:
                    Run.chaosMultiplier = 1.5f;
                    After(22f, () => AddMamaExtraItem("juice", 1));
                    After(48f, () => AddMamaExtraItem("ghee", 1));
                    break;

                case DayModifierKind.StreetWedding:
                    if (weddingRoadblock != null) weddingRoadblock.SetActive(true);
                    break;

                case DayModifierKind.PaydayChaos:
                    SpawnFakkaCoins();
                    break;
            }
        }

        void SpawnFakkaCoins()
        {
            Vector3[] spots =
            {
                new Vector3(-14f, 0.8f, -18f), new Vector3(14f, 0.8f, -18f),
                new Vector3(-34f, 0.8f, -38f), new Vector3(-34f, 0.8f, -62f),
                new Vector3(34f, 0.8f, -38f), new Vector3(34f, 0.8f, -62f),
                new Vector3(0f, 0.8f, SandboxBuilder.BackAlleyZ),
                new Vector3(-18f, 0.8f, SandboxBuilder.BackAlleyZ),
                new Vector3(18f, 0.8f, SandboxBuilder.BackAlleyZ),
            };
            var goldMat = MaterialLibrary.Emissive(UIKit.Gold, 1.8f);
            for (int i = 0; i < spots.Length; i++)
            {
                var coin = WorldKit.Cyl(transform, "FakkaCoin_" + i, spots[i], 0.55f, 0.1f, goldMat, false, Quaternion.Euler(90, 0, 0));
                coin.AddComponent<FakkaCoinPickup>();
            }
        }

        IEnumerator DerbyGoalRoutine()
        {
            while (!LM.Finished)
            {
                yield return new WaitForSeconds(Random.Range(28f, 44f));
                if (LM.Finished) yield break;
                UIManager.ComicPop("جوووووون!! الشارع وقف!", UIKit.Red);
                AudioManager.Play("success", 0.7f);
                var movers = FindObjectsByType<TrafficMover>(FindObjectsSortMode.None);
                var speeds = movers.Select(m => m.speed).ToArray();
                foreach (var m in movers) m.speed = 0f;
                yield return new WaitForSeconds(6f);
                for (int i = 0; i < movers.Length; i++) if (movers[i] != null) movers[i].speed = speeds[i];
            }
        }

        protected override void OnEvent(string e)
        {
            if (Is(e, "bought:", out _) || Is(e, "inventory:", out _))
            {
                CheckListProgress();
                return;
            }

            switch (e)
            {
                case "interact:apt_door":
                    if (!_doorOpen) StartCoroutine(OpenDoor());
                    return;

                case "interact:elevator_top":
                    if (_elevatorBroken)
                    {
                        AudioManager.Play("clunk");
                        UIManager.ComicPop("النور قاطع! خد السلم!", Pal.H("#7C4DFF"));
                        return;
                    }
                    if (!_busyMove) StartCoroutine(RideElevator(toStreet: true));
                    return;

                case "interact:elevator_ground":
                    if (_elevatorBroken)
                    {
                        AudioManager.Play("clunk");
                        UIManager.ComicPop("الأسانسير فاصل! خد السبت!", Pal.H("#7C4DFF"));
                        return;
                    }
                    if (!_busyMove) StartCoroutine(RideElevator(toStreet: false));
                    return;

                case "interact:go_roof":
                    if (!_busyMove)
                    {
                        float roofY = ApartmentBuilder.TopFloor * ApartmentBuilder.H + ApartmentBuilder.H + 0.4f;
                        PlayerController.Instance.Teleport(new Vector3(-6.2f, roofY, -1.5f), 180f);
                        UIManager.ComicPop("السطح!", UIKit.Teal);
                    }
                    return;

                case "interact:leave_roof":
                    if (!_busyMove)
                        PlayerController.Instance.Teleport(new Vector3(-6.8f, ApartmentBuilder.TopY + 0.1f, -1.5f), 90f);
                    return;

                case "interact:use_zipline":
                    if (!_busyMove) StartCoroutine(RideZipline());
                    return;

                case "interact:use_balcony_basket":
                    if (!_busyMove) StartCoroutine(RideBalconyBasket());
                    return;

                case "enter:reached_street":
                    if (!_visitedStreet)
                    {
                        _visitedStreet = true;
                        Complete("go_down");
                        Reveal("buy_items");
                        AudioManager.PushMusic("music_street");
                        UIManager.ComicPop("شارع المحطة!", UIKit.Teal);
                        CheckListProgress();
                    }
                    return;

                case "coin_pickup":
                    _coinsPicked++;
                    if (_coinsPicked >= 5 && MoneyManager.HasUnbroken200)
                        MoneyManager.Break200("payday_coins");
                    return;

                case "interact:break_200_ahwa":
                    if (MoneyManager.HasUnbroken200)
                    {
                        MoneyManager.Break200("ahwa_favor");
                        Run.sideQuestsDone++;
                        MoneyManager.AddScore(350, "جدعنة القهوة!");
                        Achievements.Unlock("good_listener");
                    }
                    else
                    {
                        UIManager.Toast("صبي القهوة: إنت فكّيت الـ 200 خلاص يا نجم!", UIKit.Teal);
                    }
                    return;

                case "interact:ask_fridge_alex":
                    if (_alexDone)
                    {
                        UIManager.Toast("عم مجدي: خلاص جبت الكبدة يا بطل، روح لماما!", UIKit.Teal);
                        return;
                    }
                    if (!_busyMove && alexandriaRunner != null)
                        StartCoroutine(AlexandriaFridgeCutscene());
                    return;

                case "interact:challenge_houda":
                    if (_houdaDefeated)
                    {
                        UIManager.Toast("حودة: عدّي يا باشا صغير، الزقاق زقاقك!", UIKit.Green);
                        return;
                    }
                    HoudaFightMiniGame.Launch(() =>
                    {
                        _houdaDefeated = true;
                        MarkInterrupterDone("houda_sayes");
                        MoneyManager.Add(40, "houda_ko");
                        if (houdaNpc != null)
                        {
                            EdgarWrightDirector.SpawnCoinExplosion(houdaNpc.transform.position, 24, "K.O.!! +40 جنيه!");
                            houdaNpc.SetActive(false);
                        }
                        UIManager.MamaToast("الزقاق اتفتح!", null);
                    });
                    return;

                case "patience:yellow":
                    AddMamaExtraItem("salt", 1);
                    CheckListProgress();
                    if (!_mamaCheckFired && _visitedStreet)
                    {
                        _mamaCheckFired = true;
                        After(3.5f, () => MamaSkillChecks.TriggerRandomCheck("الشارع المولع!"));
                    }
                    return;

                case "patience:orange":
                    if (Run.HasFlag("cat_escort"))
                    {
                        UIManager.ComicPop("قطط عنتر طفّشت ميدو!!", UIKit.Green);
                        return;
                    }
                    if (mido != null && !mido.active)
                        mido.Activate(new Vector3(0f, 0.15f, -17f));
                    return;

                case "patience:red":
                    AudioManager.PushMusic("music_emergency");
                    return;

                case "enter:return_apartment":
                    if (_visitedStreet && !_finishing)
                        FinishRun();
                    return;
            }
        }

        /// <summary>Adds a mid-run Mama item and sends an InstaPay transfer if the player's wallet would fall short.</summary>
        void AddMamaExtraItem(string productId, int qty)
        {
            ShoppingListManager.Add(new ListEntry { id = productId, qty = qty });
            int remainingCost = 0;
            foreach (var e in ShoppingListManager.Entries)
            {
                int need = Mathf.Max(0, e.qty - InventoryManager.Count(e.id));
                remainingCost += PriceBook.Price(e.id) * need;
            }
            if (MoneyManager.Balance < remainingCost)
            {
                int transfer = (remainingCost - MoneyManager.Balance) + 10;
                MoneyManager.Add(transfer, "mama_instapay");
                UIManager.ComicPop($"إنستاباي من ماما! +{transfer} جنيه", UIKit.Green);
            }
        }

        void CheckListProgress()
        {
            if (!_visitedStreet) return;
            var missing = ShoppingListManager.Missing();
            if (missing.Count == 0)
            {
                Complete("buy_items");
                Reveal("return_home");
                Mark(homeTarget, 2.2f);
                UIManager.ComicPop("كله في الشنطة! اطلع لماما!", UIKit.Green);
            }
            else if (missing.Any(m => m.id == "bread_baladi") && bakeryTarget != null)
            {
                Mark(bakeryTarget, 2.5f);
            }
            else if (groceryTarget != null)
            {
                Mark(groceryTarget, 2.5f);
            }
        }

        IEnumerator OpenDoor()
        {
            _doorOpen = true;
            var ei = doorHinge.GetComponent<EventInteractable>();
            if (ei != null) ei.interactable = false;
            Quaternion from = doorHinge.localRotation, to = Quaternion.Euler(0, 100, 0);
            for (float t = 0; t < 1f; t += Time.deltaTime * 3f)
            {
                doorHinge.localRotation = Quaternion.Slerp(from, to, t);
                yield return null;
            }
            doorHinge.localRotation = to;
            Mark(_elevatorBroken ? "go_roof" : "elevator_top", 0.8f);
        }

        IEnumerator RideElevator(bool toStreet)
        {
            _busyMove = true;
            var gm = GameManager.Instance;
            gm.Lock(this);
            AudioManager.Play("ding");
            yield return UIManager.Instance.Fade(1f, 0.25f);
            AudioManager.Play("whoosh", 0.5f);
            if (toStreet) PlayerController.Instance.Teleport(new Vector3(0f, 0.1f, -12.5f), 180f);
            else PlayerController.Instance.Teleport(new Vector3(5.75f, ApartmentBuilder.TopY + 0.05f, -1.6f), 180f);
            AudioManager.Play("ding");
            yield return UIManager.Instance.Fade(0f, 0.25f);
            gm.Unlock(this);
            _busyMove = false;
        }

        IEnumerator RideZipline()
        {
            _busyMove = true;
            var gm = GameManager.Instance;
            gm.Lock(this);
            var p = PlayerController.Instance;
            var cc = p.GetComponent<CharacterController>();
            cc.enabled = false;
            AudioManager.Play("whoosh", 0.9f);
            GameInput.Rumble(0.25f, 0.45f, 0.3f);
            UIManager.ComicPop("اختصار حبل الغسيل!!", UIKit.Gold);
            for (float t = 0f; t < 1.35f; t += Time.deltaTime)
            {
                float k = t / 1.35f;
                p.transform.position = Vector3.Lerp(ziplineStart, ziplineEnd, k * k * (3f - 2f * k));
                yield return null;
            }
            cc.enabled = true;
            p.Teleport(ziplineEnd, 180f);
            if (!_visitedStreet)
            {
                _visitedStreet = true;
                Complete("go_down");
                Reveal("buy_items");
                CheckListProgress();
            }
            MoneyManager.AddScore(250, "زيبلاين!");
            gm.Unlock(this);
            _busyMove = false;
        }

        IEnumerator RideBalconyBasket()
        {
            _busyMove = true;
            var gm = GameManager.Instance;
            gm.Lock(this);
            var p = PlayerController.Instance;
            var cc = p.GetComponent<CharacterController>();
            cc.enabled = false;
            AudioManager.Play("whoosh", 0.8f);
            GameInput.Rumble(0.2f, 0.35f, 0.25f);
            UIManager.ComicPop("السبت السريع!!", UIKit.Gold);
            Vector3 from = new Vector3(-5f, 0.5f, -16.2f);
            Vector3 to = new Vector3(-5f, ApartmentBuilder.TopY + 0.2f, -15.4f);
            for (float t = 0f; t < 1.25f; t += Time.deltaTime)
            {
                float k = t / 1.25f;
                p.transform.position = Vector3.Lerp(from, to, k);
                yield return null;
            }
            cc.enabled = true;
            p.Teleport(new Vector3(-5f, ApartmentBuilder.TopY + 0.1f, -12.5f), 0f);
            gm.Unlock(this);
            _busyMove = false;
        }

        IEnumerator AlexandriaFridgeCutscene()
        {
            _busyMove = true;
            UIManager.Toast("عم مجدي: عايز كبدة إسكندراني بجد؟ خش من التلاجة اللي ورا!", UIKit.Gold, 2.2f);
            AudioManager.Play("door", 0.8f);
            yield return new WaitForSeconds(1.2f);
            _alexDone = true;
            _busyMove = false;
            ModeSwitchManager.Instance.EnterSetpiece3D(
                "إسكندرية — الكورنيش!",
                ModeSwitchStyle.SubspacePortal,
                alexandriaRunner.arenaRoot,
                alexandriaOrigin + new Vector3(0f, 0.2f, 0f),
                0f,
                () => alexandriaRunner.Launch(alexandriaOrigin));
        }

        public void DebugLaunchAlexandria()
        {
            if (alexandriaRunner == null)
            {
                UIManager.Toast("AlexandriaRunner غير مربوط في المشهد.", UIKit.Red);
                return;
            }
            if (ModeSwitchManager.Instance == null || ModeSwitchManager.Instance.Active) return;
            _alexDone = true;
            _busyMove = false;
            ModeSwitchManager.Instance.EnterSetpiece3D(
                "إسكندرية — الكورنيش!",
                ModeSwitchStyle.SubspacePortal,
                alexandriaRunner.arenaRoot,
                alexandriaOrigin + new Vector3(0f, 0.2f, 0f),
                0f,
                () => alexandriaRunner.Launch(alexandriaOrigin));
        }

        public void DebugFinishRun()
        {
            if (!_finishing) FinishRun();
        }

        void FinishRun()
        {
            _finishing = true;
            if (mido != null) mido.active = false;
            LM.Timer.Stop();
            Run.totalTime = LM.Timer.Elapsed;
            Complete("return_home");

            var ev = ScoreManager.Evaluate(Run);
            var before = new HashSet<string>(SaveManager.Data.achievements);
            if (ev.rank == ArcadeRank.SPlus) Achievements.Unlock("perfect_son");
            if (ev.rank == ArcadeRank.F) Achievements.Unlock("legendary_failure");
            if (ev.chicletsCount == 0 && !Run.hasUnbroken200) Achievements.Unlock("change_keeper");
            if (Run.totalTime < 180f && ev.errors == 0) Achievements.Unlock("speedy");
            if (Run.carHits == 0) Achievements.Unlock("untouchable");

            var d = SaveManager.Data;
            if (ev.arcadePoints > d.bestScore)
            {
                d.bestScore = ev.arcadePoints;
                d.bestEnding = ScoreManager.RankCode(ev.rank) + " " + ScoreManager.RankTitleAr(ev.rank);
            }
            SaveManager.Save();

            var fresh = SaveManager.Data.achievements.Where(a => !before.Contains(a)).ToList();
            UIManager.Instance.ShowBagInspection(ev, fresh);
        }
    }
}
