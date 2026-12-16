using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Automated play-through used for QA (run the built game with -autotest). It plays every
    /// level through the real gameplay systems (interactions, dialogue, calls, shops, checkout,
    /// triggers, level transitions), drives the CharacterController with virtual input to check
    /// movement / jumping / stairs, checks endings, save/load and UI buttons, captures screenshots
    /// and writes a PASS/FAIL report.
    /// </summary>
    public class AutoPilot : MonoBehaviour
    {
        public static bool Requested => Environment.GetCommandLineArgs().Contains("-autotest");
        public static bool Active { get; private set; }

        readonly List<string> _log = new List<string>();
        int _fails, _passes;
        string _shotDir, _logPath;

        static string Arg(string name, string def)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return def;
        }

        IEnumerator Start()
        {
            Active = true;
            _logPath = Arg("-autotestlog", Path.Combine(Application.persistentDataPath, "autotest_results.txt"));
            _shotDir = Arg("-autotestshots", Path.Combine(Application.persistentDataPath, "autotest_shots"));
            Directory.CreateDirectory(_shotDir);
            SaveManager.OverridePath = Path.Combine(Application.persistentDataPath, "autotest_save.json");
            SaveManager.ResetProgress();
            Application.logMessageReceived += OnLog;
            Log("AutoPilot started " + DateTime.Now);

            yield return Run();

            Log($"RESULT: {_passes} passed, {_fails} failed, {_errors} runtime errors");
            File.WriteAllLines(_logPath, _log);
            yield return new WaitForSecondsRealtime(0.5f);
            Application.Quit(_fails > 0 || _errors > 0 ? 1 : 0);
        }

        int _errors;
        void OnLog(string msg, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error)
            {
                _errors++;
                _log.Add("RUNTIME " + type + ": " + msg + "\n" + stack);
            }
        }

        void Log(string s) { _log.Add(s); Debug.Log("[AutoPilot] " + s); }

        void Check(bool cond, string what)
        {
            if (cond) { _passes++; Log("PASS  " + what); }
            else { _fails++; Log("FAIL  " + what); }
        }

        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(_shotDir, name + ".png"));
            yield return null;
        }

        IEnumerator WaitFor(Func<bool> cond, float timeout, string what)
        {
            float t = 0;
            while (!cond() && t < timeout) { t += Time.unscaledDeltaTime; yield return null; }
            if (!cond()) Log("WARN  timeout waiting for " + what);
        }

        IEnumerator WaitScene(string name)
        {
            yield return WaitFor(() => SceneManager.GetActiveScene().name == name && !SceneLoader.IsLoading, 60f, "scene " + name);
            yield return new WaitForSeconds(1.0f);
        }

        IEnumerator Idle()
        {
            yield return WaitFor(() => !DialogueManager.Instance.IsActive && !PhoneCallManager.Instance.Busy, 40f, "dialogue/call idle");
            yield return new WaitForSeconds(0.3f);
        }

        const float TopY = ApartmentBuilder.TopY;
        static RunState Run_ => GameManager.Instance.Run;
        static bool Done(string id) => QuestManager.Instance != null && QuestManager.Instance.IsDone(id);

        IEnumerator Go(Vector3 pos, float yaw = 0f)
        {
            PlayerController.Instance.Teleport(pos, yaw);
            yield return new WaitForSeconds(0.35f);
        }

        IEnumerator Use(string id, bool checkReach = true)
        {
            var i = Interactable.Find(id);
            if (i == null) { Check(false, "interactable exists: " + id); yield break; }
            yield return null;
            if (checkReach)
            {
                yield return null;
                var cur = PlayerInteraction.Instance.Current;
                if (cur != i) Log("WARN  interactable '" + id + "' not the prompt target at this spot (target: " + (cur != null ? cur.id : "none") + ")");
            }
            PlayerInteraction.Instance.Use(i);
            yield return new WaitForSeconds(0.25f);
        }

        IEnumerator Buy(string shopId, string productId, int qty)
        {
            yield return Use(shopId, false);
            yield return WaitFor(() => UIManager.Instance.ModalOpen, 3f, "shop open");
            bool ok = UIManager.Instance.ShopBuy(productId, qty);
            Check(ok, $"bought {qty}x {productId} at {shopId}");
            UIManager.Instance.CloseShop();
            yield return new WaitForSeconds(0.2f);
        }

        IEnumerator ClickModalButton(string name)
        {
            yield return WaitFor(() => GameObject.Find(name) != null, 8f, "button " + name);
            var go = GameObject.Find(name);
            var b = go != null ? go.GetComponent<Button>() : null;
            Check(b != null, "UI button '" + name + "' present");
            if (b != null) b.onClick.Invoke();
            yield return null;
        }

        // ------------------------------------------------------------------ the run
        IEnumerator Run()
        {
            DialogueManager.AutoAdvance = true;
            DialogueManager.AutoChoice = 0;
            PhoneCallManager.AutoAnswer = true;

            yield return WaitScene("MainMenu");
            yield return new WaitForSeconds(1.5f);
            yield return Shot("00_main_menu");
            UnitTests();
            Check(GameObject.Find("Play") != null && GameObject.Find("LevelSelect") != null && GameObject.Find("Settings") != null && GameObject.Find("Exit") != null, "main menu buttons exist");
            UIManager.Instance.ShowLevelSelect();
            yield return new WaitForSeconds(0.5f);
            yield return Shot("01_level_select");
            UIManager.Instance.ShowAchievements();
            yield return new WaitForSeconds(0.3f);
            yield return Shot("02_achievements");
            UIManager.Instance.ShowMainMenu();
            UIManager.Instance.OpenSettings();
            yield return new WaitForSeconds(0.3f);
            yield return Shot("03_settings");
            SaveManager.Settings.sensitivity = 1.37f;
            UIManager.Instance.CloseSettings();
            Check(PlayerPrefs.GetString("msgd_settings").Contains("1.37"), "settings persisted to PlayerPrefs");
            SaveManager.Settings.sensitivity = 1f; SaveManager.SaveSettings();

            yield return ClickModalButton("Play");
            yield return Level1();
            yield return Level2();
            yield return Level3();
            yield return Level4();
            yield return Level5();
            yield return EdgeCases();
        }

        void UnitTests()
        {
            string shaped = ArabicText.Shape("سكر");
            Check(shaped.Length == 3 && shaped[0] == 'ﺳ' && shaped[1] == 'ﻜ' && shaped[2] == 'ﺮ', "Arabic shaping: initial/medial/final forms");
            Check(ArabicText.Shape("لا")[0] == 'ﻻ', "Arabic shaping: lam-alef ligature");
            string vis = ArabicText.VisualLine("معاك 300 جنيه");
            Check(vis.Contains("300") && vis.IndexOf("300", StringComparison.Ordinal) > 0, "RTL reorder keeps numbers LTR");
            var perfect = GameContent.DefaultRunForLevel(5);
            var ev = ScoreManager.Evaluate(perfect);
            Check(ev.ending == Ending.Perfect, "score: default complete run -> Perfect (" + ev.score + ")");
            var noBread = GameContent.DefaultRunForLevel(5); noBread.inventory.RemoveAll(s => s.id == "bread_baladi"); noBread.money += 10;
            Check(ScoreManager.Evaluate(noBread).ending == Ending.LegendaryFailure, "score: no bread -> Legendary Failure");
            var oneWrong = GameContent.DefaultRunForLevel(5); oneWrong.inventory.First(s => s.id == "sugar").id = "salt"; oneWrong.money += 28;
            var e1 = ScoreManager.Evaluate(oneWrong);
            Check(e1.ending == Ending.Disaster || e1.ending == Ending.AlmostPerfect, "score: salt instead of sugar is penalised (" + e1.ending + ", errors " + e1.errors + ")");
            var oneMissing = GameContent.DefaultRunForLevel(5); oneMissing.inventory.RemoveAll(s => s.id == "shirt"); oneMissing.money += 15;
            Check(ScoreManager.Evaluate(oneMissing).ending == Ending.AlmostPerfect, "score: one missing item -> Almost Perfect");
            var shortChange = GameContent.DefaultRunForLevel(5); shortChange.money -= 10;
            Check(ScoreManager.Evaluate(shortChange).changeShort, "score: short change detected");
        }

        IEnumerator Level1()
        {
            yield return WaitScene("Level01_Home");
            yield return Shot("10_level1_start");
            yield return WaitFor(() => DialogueManager.Instance.IsActive, 6f, "intro dialogue start");
            yield return Idle();
            Check(QuestManager.Instance.Visible.Any(o => o.def.id == "talk_mom"), "L1 objective 'talk to mom' visible");

            // --- movement / camera tests (real CharacterController + virtual input)
            var p = PlayerController.Instance;
            CameraController.Instance.yaw = 90f;
            Vector3 start = p.transform.position;
            GameInput.VirtualMove = new Vector2(0, 1);
            yield return new WaitForSeconds(0.9f);
            GameInput.ClearVirtual();
            float walked = Vector3.Distance(start, p.transform.position);
            Check(walked > 1.5f, $"player walks with WASD input ({walked:0.00} m)");
            Check(Vector3.Angle(p.transform.forward, Vector3.right) < 30f, "player rotates toward movement direction");
            yield return Go(new Vector3(-4.5f, TopY + 0.05f, -8.5f), 90);
            start = p.transform.position;
            GameInput.VirtualMove = new Vector2(0, 1); GameInput.VirtualRun = true;
            yield return new WaitForSeconds(0.9f);
            GameInput.ClearVirtual();
            float ran = Vector3.Distance(start, p.transform.position);
            Check(ran > walked * 1.3f, $"running with Shift is faster ({ran:0.00} m vs {walked:0.00} m)");
            yield return new WaitForSeconds(0.4f);
            float y0 = p.transform.position.y, ymax = y0;
            GameInput.VirtualJump = true;
            for (float t = 0; t < 0.8f; t += Time.deltaTime) { ymax = Mathf.Max(ymax, p.transform.position.y); yield return null; }
            Check(ymax - y0 > 0.8f, $"jump with Space ({ymax - y0:0.00} m)");
            yield return new WaitForSeconds(0.6f);
            Check(Mathf.Abs(p.transform.position.y - y0) < 0.1f && p.Grounded, "player lands back on the ground");
            float yawBefore = CameraController.Instance.yaw;
            GameInput.VirtualLook = new Vector2(0.5f, 0);
            yield return new WaitForSeconds(0.3f);
            GameInput.ClearVirtual();
            float turned = CameraController.Instance.yaw - yawBefore;
            Check(turned > 5f, $"mouse look rotates the camera ({turned:0} deg)");

            // --- story
            yield return Go(new Vector3(6.0f, TopY + 0.05f, -11.4f), 90);
            yield return Use("mom");
            yield return Idle();
            Check(Done("talk_mom"), "L1 talked to mom");
            Check(Run_.money == 300, "mom gave 300 EGP (" + Run_.money + ")");
            Check(ShoppingListManager.Entries.Any(e => e.id == "bread_baladi" && e.qty == 5) && ShoppingListManager.Contains("sugar"), "shopping list has 5 bread + sugar");
            yield return Shot("11_level1_mom");

            yield return Go(new Vector3(-6.0f, TopY + 0.05f, -4.4f), 0);
            yield return Use("apt_door");
            yield return Idle();
            Check(Run_.HasFlag("has_keys") == false && !Done("leave_apt"), "door stays locked without keys");
            yield return Go(new Vector3(-4.5f, TopY + 0.05f, -12.1f), 180);
            yield return Use("keys");
            Check(Run_.HasFlag("has_keys") && Done("find_keys"), "found the keys");
            yield return Go(new Vector3(-6.0f, TopY + 0.05f, -4.4f), 0);
            yield return Use("apt_door");
            yield return new WaitForSeconds(1.0f);
            yield return Go(new Vector3(-4f, TopY + 0.05f, -1.5f), 90);
            Check(Done("leave_apt"), "left the apartment");
            yield return Go(new Vector3(6.5f, TopY + 0.05f, -1.2f), 0);
            yield return Use("elevator");
            yield return WaitFor(() => Done("call_elevator"), 10f, "elevator");
            Check(Done("call_elevator"), "elevator breaks down (random/scripted event)");
            yield return Shot("12_level1_hallway");

            // stairs: walk down a real flight from floor 3 to the mid landing
            yield return Go(new Vector3(-1.6f, TopY + 0.05f, 1.2f), 0);
            CameraController.Instance.yaw = 0f;
            GameInput.VirtualMove = new Vector2(0, 1);
            yield return new WaitForSeconds(2.2f);
            GameInput.ClearVirtual();
            float yStair = PlayerController.Instance.transform.position.y;
            Check(yStair < TopY - 1.0f && yStair > TopY - 2.0f, $"walked down the staircase flight (y={yStair:0.00})");
            yield return Shot("13_level1_stairs");

            // floor 4: the movers' barricade blocks the landing; walking alone must fail, jumping must work
            float y4 = 4 * ApartmentBuilder.H + 0.05f;
            yield return Go(new Vector3(1.6f, y4, 0.5f), -90);
            yield return Idle();
            CameraController.Instance.yaw = -90f;
            GameInput.VirtualMove = new Vector2(0, 1);
            yield return new WaitForSeconds(1.2f);
            Check(PlayerController.Instance.transform.position.x > 0.3f, "furniture barricade blocks walking (" + PlayerController.Instance.transform.position.x.ToString("0.00") + ")");
            yield return Go(new Vector3(2.4f, y4, 0.5f), -90);
            GameInput.VirtualMove = new Vector2(0, 1);
            yield return new WaitForSeconds(0.35f);
            GameInput.VirtualJump = true;
            yield return new WaitForSeconds(1.0f);
            GameInput.ClearVirtual();
            Check(PlayerController.Instance.transform.position.x < -0.6f, "jumped over the barricade (x=" + PlayerController.Instance.transform.position.x.ToString("0.00") + ")");
            yield return Shot("13b_level1_barricade");
            yield return Idle();

            yield return Go(new Vector3(1.5f, 6.05f, 1.0f), 180);
            yield return Idle();
            yield return WaitFor(() => ShoppingListManager.Contains("milk_blue"), 15f, "milk call");
            Check(ShoppingListManager.Contains("milk_blue"), "mom's phone call added milk");
            Check(Run_.answeredCalls >= 1, "phone call answered");
            yield return Use("ball", false);
            Check(Done("opt_ball"), "kicked the ball back to the kid");
            yield return Idle();

            yield return Go(new Vector3(-1.5f, 4.95f, 4.6f), 0);
            yield return WaitFor(() => DialogueManager.Instance.IsActive, 3f, "neighbour dialogue");
            yield return Idle();
            Check(Done("pass_neighbor") && Done("opt_listen"), "listened to Um Sayed and got past her");
            yield return Go(new Vector3(1.6f, 4.55f, 6.6f), 180);
            CameraController.Instance.yaw = 180f;
            GameInput.VirtualMove = new Vector2(0, 1);
            yield return new WaitForSeconds(1.6f);
            GameInput.ClearVirtual();
            Check(PlayerController.Instance.transform.position.y < 4.0f, "walked past the neighbour down the next flight");

            yield return Go(new Vector3(0.5f, 0.05f, 0.5f), 180);
            Check(Done("go_down"), "reached the ground floor");
            yield return Go(new Vector3(-3.9f, 0.05f, -12.0f), 240);
            yield return Use("bawab");
            yield return Idle();
            Check(Done("opt_bawab"), "greeted the bawab");
            yield return Shot("14_level1_lobby");
            yield return Go(new Vector3(0f, 0.05f, -15.8f), 180);
            yield return WaitFor(() => LevelManager.Instance.Completed, 5f, "L1 complete");
            Check(LevelManager.Instance.Completed, "LEVEL 1 complete");
            yield return new WaitForSeconds(1.2f);
            yield return Shot("15_level1_complete");
            Check(SaveManager.Data.unlockedLevel >= 2, "level 2 unlocked + saved");
            yield return ClickModalButton("Next");
        }

        IEnumerator Level2()
        {
            yield return WaitScene("Level02_Hara");
            yield return Idle();
            yield return Shot("20_level2_start");
            var cars = FindObjectsByType<TrafficMover>();
            var p0 = cars[0].transform.position;
            yield return new WaitForSeconds(0.6f);
            Check(cars.Length >= 4 && Vector3.Distance(p0, cars[0].transform.position) > 1f, "traffic is moving (" + cars.Length + " vehicles)");
            yield return Go(new Vector3(5.6f, 0.2f, 12.6f), 200);
            yield return Use("wrong_dir");
            yield return Idle();
            yield return Go(new Vector3(5.6f, 0.2f, 61.6f), 200);
            yield return Use("right_dir");
            yield return Idle();
            Check(Done("opt_directions"), "asked for correct directions");
            yield return Go(new Vector3(-5.2f, 0.2f, Level02Builder.BakeryZ - 0.5f), -90);
            yield return Idle();
            Check(Done("find_bakery"), "found the bakery");
            yield return Shot("21_level2_bakery");
            yield return Buy("bakery", "bread_baladi", 5);
            Check(InventoryManager.Count("bread_baladi") == 5 && Run_.money == 290, "5 baladi loaves bought, money 290 (" + Run_.money + ")");
            Check(Done("buy_bread"), "bread objective complete");
            yield return Go(new Vector3(5.0f, 0.2f, 170f), 0);
            yield return Shot("22_level2_street");
            yield return Go(new Vector3(6.9f, 0.2f, Level02Builder.MarketZ), 90);
            yield return WaitFor(() => LevelManager.Instance.Completed, 5f, "L2 complete");
            Check(LevelManager.Instance.Completed, "LEVEL 2 complete");
            yield return new WaitForSeconds(1.2f);
            yield return ClickModalButton("Next");
        }

        IEnumerator AddToBasket(string id)
        {
            var slot = Interactable.Find("slot_" + id);
            if (slot != null) PlayerController.Instance.Teleport(slot.FocusPoint + slot.transform.forward * 1.2f + Vector3.down * slot.FocusPoint.y + Vector3.up * 0.05f, slot.transform.eulerAngles.y + 180f);
            yield return new WaitForSeconds(0.3f);
            yield return Use("slot_" + id);
            yield return new WaitForSeconds(0.2f);
            GameEvents.Raise("basket_add:" + id);
            UIManager.Instance.CloseInspect();
            yield return new WaitForSeconds(0.2f);
        }

        IEnumerator Level3()
        {
            yield return WaitScene("Level03_Supermarket");
            yield return WaitFor(() => ShoppingListManager.Contains("tea_falaha"), 15f, "l3 call");
            yield return Idle();
            Check(ShoppingListManager.Contains("butter") && ShoppingListManager.Contains("tea_falaha"), "mom called: butter + tea added");
            yield return Shot("30_level3_start");
            yield return Go(new Vector3(3.6f, 0.05f, 3.6f), 180);
            yield return Use("baskets");
            Check(Done("take_basket"), "took a basket");
            yield return AddToBasket("sugar");
            yield return Shot("31_level3_aisle");
            yield return AddToBasket("tea_falaha");
            yield return AddToBasket("milk_blue");
            var butter = Interactable.Find("slot_butter");
            PlayerController.Instance.Teleport(butter.FocusPoint + Vector3.back * 1.4f - Vector3.up * (butter.FocusPoint.y - 0.05f), 0);
            yield return new WaitForSeconds(0.3f);
            yield return Use("slot_butter");
            yield return WaitFor(() => ShoppingListManager.Contains("ghee"), 15f, "butter swap call");
            yield return Idle();
            Check(ShoppingListManager.Contains("ghee") && !ShoppingListManager.Contains("butter"), "butter out of stock -> mom swapped to ghee");
            yield return AddToBasket("ghee");
            yield return Idle();
            Check(Done("find_items"), "all list items in the basket");
            int before = Run_.money;
            int total = SupermarketBasket.Total;
            yield return Go(new Vector3(-7.5f, 0.05f, 4.8f), 180);
            yield return Use("cashier");
            yield return WaitFor(() => UIManager.Instance.ModalOpen, 3f, "checkout");
            yield return Shot("32_level3_checkout");
            UIManager.Instance.AutoPayCheckout(true);
            yield return new WaitForSeconds(0.3f);
            Check(Run_.money == before - total, $"checkout money correct after complaining about change ({before} - {total} = {Run_.money})");
            Check(Done("pay") && Done("opt_change"), "paid and caught the short change");
            Check(InventoryManager.Count("sugar") == 1 && InventoryManager.Count("milk_blue") == 1 && InventoryManager.Count("tea_falaha") == 1 && InventoryManager.Count("ghee") == 1, "inventory has the 4 supermarket items");
            yield return Go(new Vector3(0, 0.05f, -0.6f), 180);
            yield return WaitFor(() => LevelManager.Instance.Completed, 5f, "L3 complete");
            Check(LevelManager.Instance.Completed, "LEVEL 3 complete");
            yield return new WaitForSeconds(1.2f);
            yield return ClickModalButton("Next");
        }

        IEnumerator Level4()
        {
            yield return WaitScene("Level04_Errand");
            yield return WaitFor(() => ShoppingListManager.Contains("medicine"), 20f, "l4 call");
            yield return Idle();
            Check(InventoryManager.Count("nadia_bag") == 1, "got the parcel for Auntie Nadia");
            Check(ShoppingListManager.Contains("medicine") && ShoppingListManager.Contains("shirt"), "mom added the errand list");
            yield return Shot("40_level4_start");

            yield return Go(new Vector3(Level04Builder.PharmacyX, 0.2f, Level04Builder.S1 + 5.0f), 0);
            yield return WaitFor(() => !RandomEventManager.Instance.PowerOut, 15f, "power");
            yield return Idle();
            yield return Buy("pharmacy", "medicine", 1);
            yield return Idle();

            yield return Go(new Vector3(-4.9f, 0.2f, Level04Builder.KioskZ), -90);
            yield return Idle();
            if (Interactable.Find("kiosk") is ShopCounter k && k.outOfStock.Contains("card_10")) yield return Buy("kiosk", "card_5", 2);
            else yield return Buy("kiosk", "card_10", 1);
            yield return Idle();

            yield return Go(new Vector3(Level04Builder.VegX, 0.2f, Level04Builder.S2 - 4.4f), 180);
            yield return Idle();
            string vegId = ShoppingListManager.Contains("cucumbers") ? "cucumbers" : "tomatoes";
            yield return Buy("veg", vegId, 1);
            yield return Idle();
            yield return Shot("41_level4_veg");

            yield return Go(new Vector3(Level04Builder.NadiaX, 0.2f, Level04Builder.S1 + 5.5f), 0);
            yield return Use("nadia");
            yield return Idle();
            Check(Done("deliver") && InventoryManager.Count("nadia_bag") == 0, "delivered the parcel to Auntie Nadia");

            yield return Go(new Vector3(-5.6f, 0.2f, Level04Builder.IroningZ), -90);
            yield return WaitFor(() => !RandomEventManager.Instance.PowerOut, 15f, "power");
            yield return Idle();
            yield return Buy("ironing", "shirt", 1);
            yield return Idle();

            if (!RandomEventManager.Instance.FiredLog.Contains("ev_neighbor_help")) RandomEventManager.Instance.Trigger("ev_neighbor_help");
            yield return Go(new Vector3(Level04Builder.HassanX - 0.5f, 0.2f, Level04Builder.S2 + 4.8f), 0);
            yield return Idle();
            yield return Use("hassan");
            yield return Idle();
            yield return Use("gas", false);
            yield return Go(new Vector3(Level04Builder.HassanX + 12f, 0.2f, Level04Builder.S2 + 6.0f), 0);
            yield return Use("hassan_door", false);
            yield return Idle();
            Check(Done("opt_help"), "helped Am Hassan with the gas cylinder");

            Check(Done("buy_medicine") && Done("buy_veg") && Done("buy_card") && Done("get_shirt"), "all errand purchases done");
            Log("L4 random events fired: " + string.Join(", ", RandomEventManager.Instance.FiredLog));
            yield return Go(new Vector3(6.8f, 0.2f, Level04Builder.HomeZ), 90);
            yield return WaitFor(() => LevelManager.Instance.Completed || DialogueManager.Instance.IsActive, 5f, "L4 complete");
            yield return Idle();
            Check(LevelManager.Instance.Completed, "LEVEL 4 complete");
            yield return new WaitForSeconds(1.2f);
            yield return ClickModalButton("Next");
        }

        IEnumerator Level5()
        {
            yield return WaitScene("Level05_Inspection");
            yield return Idle();
            yield return Shot("50_level5_start");
            int m = Run_.money;
            yield return Go(new Vector3(-3.9f, 0.05f, -11.8f), 240);
            yield return Use("bawab");
            yield return Idle();
            Check(Done("opt_tip") && Run_.money == m - 5, "tipped the bawab 5 EGP");
            yield return Go(new Vector3(6.6f, 0.05f, -1.4f), 0);
            yield return Use("elevator0");
            yield return WaitFor(() => Done("go_up"), 12f, "elevator ride");
            Check(Done("go_up") && PlayerController.Instance.transform.position.y > 8.5f, "elevator ride to the top floor");
            yield return Go(new Vector3(-6.0f, TopY + 0.05f, -2.2f), 180);
            yield return Use("apt_door");
            yield return new WaitForSeconds(1.0f);
            yield return Go(new Vector3(-2f, TopY + 0.05f, -7f), 90);
            Check(Done("enter_home"), "entered the apartment");
            yield return Go(new Vector3(6.0f, TopY + 0.05f, -11.4f), 90);
            yield return Use("mom");
            yield return WaitFor(() => GameObject.Find("Modal_final") != null, 60f, "final screen");
            var ev = Level05Director.LastEvaluation;
            Check(ev != null, "final evaluation produced");
            if (ev != null)
            {
                Log($"FINAL: ending={ev.ending} score={ev.score} items={ev.itemsScore:0} money={ev.moneyScore:0} time={ev.timeScore:0} mistakes={ev.mistakesScore:0} optional={ev.optionalScore:0} change {ev.actualChange}/{ev.expectedChange}");
                Check(ev.ending == Ending.Perfect, "full correct playthrough -> PERFECT SON ending");
                Check(ev.score >= 80, "score >= 80 for a perfect run (" + ev.score + ")");
            }
            yield return new WaitForSeconds(1.0f);
            yield return Shot("51_final_screen");
            Check(SaveManager.Data.achievements.Contains("perfect_son") && SaveManager.Data.achievements.Contains("change_keeper") && SaveManager.Data.achievements.Contains("kid_friend"), "achievements unlocked + saved");
        }

        IEnumerator EdgeCases()
        {
            // Legendary failure: come home without bread
            var gm = GameManager.Instance;
            var run = GameContent.DefaultRunForLevel(5);
            run.inventory.RemoveAll(s => s.id == "bread_baladi");
            run.money += 10;
            gm.Run = run;
            gm.LoadLevel(5);
            yield return WaitScene("Level05_Inspection");
            yield return Idle();
            PhoneCallManager.AutoAnswer = false; PhoneCallManager.AutoIgnore = true;
            PhoneCallManager.Instance.Call("nag");
            yield return WaitFor(() => Run_.missedCalls > 0, 15f, "missed call");
            yield return new WaitForSeconds(1.5f);
            Check(Run_.missedCalls == 1, "ignored call counted as missed");
            PhoneCallManager.AutoIgnore = false; PhoneCallManager.AutoAnswer = true;
            yield return Shot("60_missed_call_sms");
            yield return Go(new Vector3(6.0f, TopY + 0.05f, -11.4f), 90);
            yield return Use("mom", false);
            yield return WaitFor(() => GameObject.Find("Modal_final") != null, 60f, "final screen 2");
            Check(Level05Director.LastEvaluation != null && Level05Director.LastEvaluation.ending == Ending.LegendaryFailure, "no bread -> LEGENDARY FAILURE ending");
            yield return Shot("61_legendary_failure");

            // timer runs out -> game over -> retry
            gm.Run = GameContent.DefaultRunForLevel(2);
            gm.LoadLevel(2);
            yield return WaitScene("Level02_Hara");
            yield return Idle();
            TimerManager.Instance.Penalty(10000f);
            yield return WaitFor(() => GameObject.Find("Retry") != null, 5f, "game over");
            yield return Shot("62_game_over");
            yield return ClickModalButton("Retry");
            yield return WaitScene("Level02_Hara");
            Check(LevelManager.Instance != null && !LevelManager.Instance.Finished, "retry reloads the level");

            // pause menu
            UIManager.Instance.OpenPause();
            yield return null;
            Check(Time.timeScale == 0f && GameObject.Find("Resume") != null, "pause menu pauses the game");
            yield return Shot("63_pause");
            UIManager.Instance.ClosePause();
            Check(Time.timeScale == 1f, "resume unpauses");
            UIManager.Instance.OpenInventory();
            yield return new WaitForSecondsRealtime(0.3f);
            yield return Shot("64_inventory");
            UIManager.Instance.CloseInventory();

            // save / load from disk
            SaveManager.Load();
            Check(SaveManager.Data.unlockedLevel == 5, "save file: all 5 levels unlocked after reload (" + SaveManager.Data.unlockedLevel + ")");
            Check(SaveManager.Data.bestScore > 0, "save file: best score persisted (" + SaveManager.Data.bestScore + ")");

            gm.GoToMenu();
            yield return WaitScene("MainMenu");
            Check(GameObject.Find("Play") != null, "back to the main menu");
        }
    }
}
