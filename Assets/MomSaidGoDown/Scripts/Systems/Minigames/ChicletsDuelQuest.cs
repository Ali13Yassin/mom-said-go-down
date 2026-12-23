using System;
using System.Collections;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Quest 11 — «البقال وحرب اللبان» (INSIDE Hagg Marzouk's 3D Egyptian Baqala Store!)
    /// - Dedicated enclosed 3D Grocery Store interior (stocked shelves, wooden counter, Hagg Marzouk behind counter,
    ///   glowing hidden 1-EGP Coin Jar right beside his elbow, pile of Chiclets packs!)
    /// - Clear 2-second visual intro: Marzouk slides Chiclets toward you while hiding the glowing Coin Jar
    /// - 3 randomized counter clashes with zero-text WorldRingPrompt locked directly onto each sliding 3D Chiclets pack!
    /// </summary>
    public static class ChicletsDuelQuest
    {
        static readonly Vector3 InteriorOrigin = new Vector3(680f, 0f, -100f);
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

            Vector3 savedPos = player.transform.position;
            float savedYaw = player.transform.eulerAngles.y;
            if (camCtrl != null) camCtrl.enabled = false;

            // ---- 1. Build Enclosed 3D Egyptian Grocery (Baqala) Interior at (680, 0, -100)
            var roomRoot = new GameObject("Interior_Baqala").transform;
            roomRoot.position = InteriorOrigin;

            var wallMat = MaterialLibrary.Get(Pal.H("#FFF3E0"), 0.2f);
            var woodMat = MaterialLibrary.Get(Pal.H("#6D4C41"), 0.25f);
            var chicletsMat = MaterialLibrary.Emissive(UIKit.Gold, 1.15f);
            var chicletsRed = MaterialLibrary.Get(UIKit.Red, 0.3f);

            WorldKit.Box(roomRoot, "Floor", new Vector3(0, -0.1f, 0), new Vector3(8f, 0.2f, 8f), MaterialLibrary.Get(Pal.H("#D7CCC8")), false);
            WorldKit.Box(roomRoot, "WallBack", new Vector3(0, 2.2f, 2.6f), new Vector3(8f, 4.4f, 0.3f), wallMat, false);
            WorldKit.Sign(roomRoot, "سوبر ماركت الحاج مرزوق", new Vector3(0, 3.2f, 2.38f), Quaternion.Euler(0, 180, 0), 4.4f, 0.7f, UIKit.DeepTeal, UIKit.Gold, 0.05f);

            // Stocked grocery shelves behind Hagg Marzouk!
            Color[] shelfCols = { UIKit.Red, Pal.H("#1E88E5"), UIKit.Green, UIKit.Gold, Pal.H("#FB8C00") };
            for (int r = 0; r < 3; r++)
            {
                WorldKit.Box(roomRoot, "Shelf_" + r, new Vector3(0, 1.1f + r * 0.65f, 2.15f), new Vector3(5.6f, 0.08f, 0.5f), woodMat, false);
                for (int c = 0; c < 8; c++)
                    WorldKit.Box(roomRoot, $"Prod_{r}_{c}", new Vector3(-2.3f + c * 0.65f, 1.32f + r * 0.65f, 2.15f), new Vector3(0.32f, 0.36f, 0.28f), MaterialLibrary.Get(shelfCols[(r + c) % shelfCols.Length]), false);
            }

            // Hagg Marzouk standing behind his wooden counter
            var marzouk = CharacterBuilder.Build("MarzoukInterior", CharacterBuilder.ShopkeeperStyle());
            marzouk.transform.SetParent(roomRoot, false);
            marzouk.transform.localPosition = new Vector3(0f, 0.1f, 1.1f);
            marzouk.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var mRig = marzouk.GetComponent<CharacterRig>();
            if (mRig != null) mRig.Talk(6f);

            // Foreground grocery counter + glowing hidden 1-EGP Coin Jar tucked right beside Marzouk!
            WorldKit.Box(roomRoot, "Counter", new Vector3(0, 0.55f, 0.1f), new Vector3(3.8f, 1.1f, 1.15f), woodMat, false);
            Vector3 jarLocal = new Vector3(1.15f, 1.28f, 0.55f);
            var coinJar = WorldKit.Cyl(roomRoot, "HiddenCoinJar", jarLocal, 0.24f, 0.42f, MaterialLibrary.Emissive(UIKit.Gold, 1.7f), false);

            // ---- 2. Clear 2-Shot Visual Intro (Marzouk -> Glowing Hidden Coin Jar -> Counter Duel!)
            AudioManager.Play("whoosh", 0.85f, 0.9f);
            UIManager.ComicPop("الحاج مرزوق بيحاول يديك لبان!!", UIKit.Red);
            cam.transform.position = InteriorOrigin + new Vector3(0f, 1.95f, -2.35f);
            cam.transform.LookAt(InteriorOrigin + new Vector3(0f, 1.45f, 0.9f));
            yield return new WaitForSecondsRealtime(1.05f);

            // Hard cut to glowing hidden Coin Jar behind his elbow!
            AudioManager.Play("coin", 0.9f, 1.35f);
            UIManager.ComicPop("معاه برطمان فكة مخبّيه!!", UIKit.Gold);
            cam.transform.position = InteriorOrigin + jarLocal + new Vector3(0.45f, 0.35f, -1.25f);
            cam.transform.LookAt(InteriorOrigin + jarLocal);
            yield return new WaitForSecondsRealtime(0.9f);

            // Settle into clean over-the-counter duel camera
            cam.transform.position = InteriorOrigin + new Vector3(0f, 2.05f, -2.15f);
            cam.transform.LookAt(InteriorOrigin + new Vector3(0f, 1.18f, 0.25f));

            // ---- 3. 3 Clear Rounds: 3D Chiclets Packs slide across the counter with zero-text WorldRingPrompt!
            int wins = 0;
            for (int round = 0; round < 3; round++)
            {
                if (mRig != null) mRig.InteractPose();

                var pack = WorldKit.Group(roomRoot, "ChicletsPack_" + round);
                float xOff = UnityEngine.Random.Range(-0.75f, 0.75f);
                pack.localPosition = new Vector3(xOff, 1.18f, 0.55f);
                WorldKit.Box(pack, "YellowBox", Vector3.zero, new Vector3(0.42f, 0.16f, 0.52f), chicletsMat, false);
                WorldKit.Box(pack, "RedStripe", new Vector3(0, 0.09f, 0), new Vector3(0.43f, 0.04f, 0.18f), chicletsRed, false);

                AudioManager.Play("whoosh", 0.75f, 1.2f);
                Vector3 sA = pack.localPosition;
                Vector3 sB = new Vector3(xOff, 1.18f, -0.35f);
                for (float t = 0f; t < 0.42f; t += Time.deltaTime)
                {
                    pack.localPosition = Vector3.Lerp(sA, sB, t / 0.42f);
                    yield return null;
                }

                // Zero-text WorldRingPrompt locked right onto the sliding 3D Chiclets pack!
                string btn = RandomButtons[UnityEngine.Random.Range(0, RandomButtons.Length)];
                QteGrade grade = QteGrade.Miss;
                yield return qte.WorldRingPrompt(pack, Vector3.up * 0.15f, btn, 1.35f, g => grade = g, 0.22f);

                if (grade != QteGrade.Miss)
                {
                    wins++;
                    AudioManager.Play("hit", 0.9f, 1.35f);
                    UIManager.ComicPop("طاخ! مش عايز لبان!!", UIKit.Gold);
                    Vector3 flyVel = new Vector3(UnityEngine.Random.Range(-2.5f, 2.5f), 6.2f, 9.5f);
                    for (float t = 0f; t < 0.40f; t += Time.deltaTime)
                    {
                        flyVel.y -= 18f * Time.deltaTime;
                        pack.localPosition += flyVel * Time.deltaTime;
                        pack.Rotate(720f * Time.deltaTime, 540f * Time.deltaTime, 0);
                        yield return null;
                    }
                    UnityEngine.Object.Destroy(pack.gameObject);
                }
                else
                {
                    UIManager.ComicPop("حطلك لبانة!", UIKit.Red);
                    yield return new WaitForSeconds(0.25f);
                }
            }

            // Cleanup & restore back to street
            if (wins >= 2 && coinJar != null) UnityEngine.Object.Destroy(coinJar);
            UnityEngine.Object.Destroy(roomRoot.gameObject);
            player.Teleport(savedPos, savedYaw);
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
                UIManager.MamaToast("خدت كارت الفكة! مفيش لبان تاني النهارده!", null);
                EdgarWrightDirector.SpawnCoinExplosion(savedPos, 28, "فكة بالجنيه!! +35ج");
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
