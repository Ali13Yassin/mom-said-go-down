using System;
using System.Collections;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Quest 11 — «البقال وحرب اللبان» (REAL 3D Counter Showdown with Edgar Wright Quick-Cuts & 3D Sliding Chiclets!)
    /// - Teleports player directly across the counter from Hagg Marzouk
    /// - Spawns a real 3D glowing Coin Jar tucked behind his elbow + real 3D yellow Chiclets packs on the counter
    /// - Edgar Wright 3-shot quick-cut intro: Close-up on Marzouk -> HARD CUT to hidden 3D Coin Jar -> Over-the-counter duel camera
    /// - 3 RANDOMIZED rounds (random button or flick each round!) where real 3D Chiclets packs physically zoom across the counter
    ///   and get batted spinning wildly over Marzouk's head on a hit!
    /// </summary>
    public static class ChicletsDuelQuest
    {
        static readonly string[] RandomButtons = { "special", "jump", "interact", "guard" };

        public static void Launch(NPCController grocer, Action onWin = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(qte => DuelRoutine(qte, grocer, onWin));
        }

        static IEnumerator DuelRoutine(CinematicQTE qte, NPCController grocer, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            // ---- 1. Stage the real 3D Counter Showdown (works even from Debug Menu!)
            Vector3 grocerPos = grocer != null ? grocer.transform.position : new Vector3(0f, 0.15f, -31.0f);
            Vector3 playerSpot = grocerPos + new Vector3(0f, 0f, 3.2f);
            player.Teleport(playerSpot, 180f);
            if (grocer != null) { grocer.FaceTarget(player.transform, 15f); grocer.rig?.Talk(2.5f); }
            if (camCtrl != null) camCtrl.enabled = false;

            var propRoot = new GameObject("ChicletsDuel_Props").transform;
            Vector3 counterTop = grocerPos + new Vector3(0f, 1.05f, 1.35f);

            // Spawn 3D counter surface + hidden glowing 3D Coin Jar behind Marzouk's elbow!
            WorldKit.Box(propRoot, "DuelCounter", grocerPos + new Vector3(0f, 0.52f, 1.35f), new Vector3(2.8f, 1.04f, 0.9f), MaterialLibrary.Get(Pal.H("#8D5B34")), false);
            Vector3 jarPos = grocerPos + new Vector3(-0.85f, 1.25f, 0.55f);
            var coinJar = WorldKit.Cyl(propRoot, "HiddenCoinJar", jarPos, 0.24f, 0.42f, MaterialLibrary.Emissive(UIKit.Gold, 1.6f), false);
            var chicletsMat = MaterialLibrary.Emissive(UIKit.Gold, 1.1f);
            var chicletsRed = MaterialLibrary.Get(UIKit.Red, 0.3f);

            // ---- 2. Edgar Wright 3-Shot Quick-Cut Intro!
            // Cut 1: Extreme close-up on Marzouk's face
            AudioManager.Play("whoosh", 0.9f, 0.85f);
            UIManager.ComicPop("حرب اللبان!!", UIKit.Red);
            cam.transform.position = grocerPos + new Vector3(0.4f, 1.62f, 1.6f);
            cam.transform.LookAt(grocerPos + Vector3.up * 1.48f);
            yield return new WaitForSecondsRealtime(0.7f);

            // HARD CUT 2: Extreme close-up on the glowing hidden 3D Coin Jar!
            AudioManager.Play("coin", 0.9f, 1.35f);
            UIManager.ComicPop("رنة الجنيهات!!", UIKit.Gold);
            cam.transform.position = jarPos + new Vector3(-0.35f, 0.35f, 1.15f);
            cam.transform.LookAt(jarPos);
            yield return new WaitForSecondsRealtime(0.65f);

            // HARD CUT 3: Over-the-counter standoff framing
            cam.transform.position = playerSpot + new Vector3(0.95f, 1.85f, 0.9f);
            cam.transform.LookAt(counterTop + Vector3.up * 0.15f);

            // ---- 3. 3 RANDOMIZED Counter Rounds with real 3D sliding Chiclets packs!
            int wins = 0;
            for (int round = 0; round < 3; round++)
            {
                if (grocer != null) grocer.rig?.InteractPose();

                // Spawn a real 3D yellow & red Chiclets pack sliding across the counter toward the player!
                var pack = WorldKit.Group(propRoot, "ChicletsPack_" + round);
                pack.position = grocerPos + new Vector3(UnityEngine.Random.Range(-0.55f, 0.55f), 1.14f, 0.95f);
                WorldKit.Box(pack, "YellowBox", Vector3.zero, new Vector3(0.32f, 0.14f, 0.42f), chicletsMat, false);
                WorldKit.Box(pack, "RedStripe", new Vector3(0, 0.08f, 0), new Vector3(0.33f, 0.03f, 0.16f), chicletsRed, false);

                AudioManager.Play("whoosh", 0.75f, 1.2f);
                Vector3 slideStart = pack.position;
                Vector3 slideEnd = counterTop + new Vector3(pack.position.x - grocerPos.x, 0.1f, 0.48f);
                for (float t = 0f; t < 0.32f; t += Time.deltaTime)
                {
                    pack.position = Vector3.Lerp(slideStart, slideEnd, t / 0.32f);
                    yield return null;
                }

                // Pick a RANDOM button or RANDOM flick direction!
                QteGrade grade = QteGrade.Miss;
                if (round == 1)
                {
                    QteDirection dir = UnityEngine.Random.value < 0.5f ? QteDirection.Left : QteDirection.Right;
                    string lbl = dir == QteDirection.Left ? "زُق اللبان شمال!" : "زُق اللبان يمين!";
                    yield return qte.StickFlick(lbl, dir, 1.25f, new Vector2(UnityEngine.Random.Range(-140f, 140f), 20f), g => grade = g, 0.22f);
                }
                else
                {
                    string btn = RandomButtons[UnityEngine.Random.Range(0, RandomButtons.Length)];
                    string lbl = round == 2 ? "اكشف برطمان الجنيهات اللي وراه!!" : "لأ يا حاج! طيّر اللبان!";
                    yield return qte.TimingRing(lbl, btn, 1.25f, new Vector2(UnityEngine.Random.Range(-160f, 160f), 30f), g => grade = g, 0.22f);
                }

                if (grade != QteGrade.Miss)
                {
                    wins++;
                    // PHYSICALLY BAT THE 3D CHICLETS PACK SPINNING BACKWARDS OVER MARZOUK'S HEAD!
                    if (player.rig != null) player.rig.InteractPose();
                    AudioManager.Play("hit", 0.9f, 1.35f);
                    UIManager.ComicPop("طاخ! مش عايز لبان!!", UIKit.Gold);
                    Vector3 flyVel = new Vector3(UnityEngine.Random.Range(-2.5f, 2.5f), 6.5f, -9.5f);
                    for (float t = 0f; t < 0.38f; t += Time.deltaTime)
                    {
                        flyVel.y -= 18f * Time.deltaTime;
                        pack.position += flyVel * Time.deltaTime;
                        pack.Rotate(720f * Time.deltaTime, 540f * Time.deltaTime, 0);
                        yield return null;
                    }
                    UnityEngine.Object.Destroy(pack.gameObject);
                }
                else
                {
                    UIManager.ComicPop("حطلك لبانة!", UIKit.Red);
                    yield return new WaitForSeconds(0.2f);
                }
            }

            // Cleanup & restore camera
            if (wins >= 2 && coinJar != null) UnityEngine.Object.Destroy(coinJar);
            UnityEngine.Object.Destroy(propRoot.gameObject);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            if (wins >= 2)
            {
                AudioManager.Play("success", 0.95f);
                var run = GameManager.Instance.Run;
                run.hasFakkaCard = true;
                run.sideQuestsDone++;
                if (MoneyManager.HasUnbroken200) MoneyManager.Break200("chiclets_duel");
                MoneyManager.Add(35, "marzouk_jar");
                MoneyManager.AddScore(1200, "كارت الفكة!!");
                UIManager.MamaToast("كسرت برطمان الفكة! مفيش لبان تاني النهارده!", null);
                EdgarWrightDirector.SpawnCoinExplosion(counterTop, 28, "فكة بالجنيه!! +35ج");
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                MoneyManager.GiveChiclets(1, "lost_duel");
                UIManager.Toast("الحاج مرزوق ضحك عليك واداك لبان! حاول تاني!", UIKit.Red, 2.5f);
            }
        }
    }
}
