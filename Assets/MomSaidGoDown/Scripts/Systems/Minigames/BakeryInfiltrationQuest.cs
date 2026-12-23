using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Quest 3 — «طابور الفرن البلدي» (REAL 3D Bakery Queue + Robabekya Megaphone Scatter + 3D Flying Pita Catch!)
    /// - Teleports player right outside Osta Ragab's Bakery on حارة الياسمين
    /// - Spawns a real 10-NPC 3D queue blocking the bakery + a 3D Robabekya Cart with a giant megaphone
    /// - Stage 1: Custom camera dolly down the crowd -> megaphone HoldSteady blasting expanding 3D cyan soundwave rings ->
    ///   8 of the 10 3D aunties literally turn around and SPRINT away chasing the Robabekya cart!
    /// - Stage 2: Osta Ragab swings a real 3-meter 3D wooden baker's paddle launching 4 spinning 3D Baladi pita loaves
    ///   in RANDOMIZED trajectories (Left / Up / Right) toward the player in slow-mo!
    /// </summary>
    public static class BakeryInfiltrationQuest
    {
        public static void Launch(NPCController baker, Action onWin = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(qte => BakeryRoutine(qte, baker, onWin));
        }

        static IEnumerator BakeryRoutine(CinematicQTE qte, NPCController baker, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            // ---- 1. Stage the real 3D Bakery scene (works even when launched from Debug Menu!)
            Vector3 bakerPos = baker != null ? baker.transform.position : new Vector3(SandboxBuilder.WestStreetX - 7.0f, 0.15f, -48f);
            Vector3 playerSpot = bakerPos + new Vector3(5.6f, 0f, 0f);
            player.Teleport(playerSpot, -90f);
            if (camCtrl != null) camCtrl.enabled = false;

            var propRoot = new GameObject("BakeryQuest_Props").transform;
            var queueNpcs = new List<GameObject>();

            // Spawn 10 real 3D impatient Aunties & neighbors blocking the bakery window!
            for (int i = 0; i < 10; i++)
            {
                Vector3 qPos = bakerPos + new Vector3(2.2f + (i % 2) * 1.1f, 0f, -2.5f + i * 0.62f);
                var auntie = CharacterBuilder.Build("QueueAuntie_" + i, CharacterStyle.Random(new System.Random(700 + i), female: i % 3 != 0));
                auntie.transform.SetParent(propRoot, false);
                auntie.transform.position = qPos;
                auntie.transform.LookAt(new Vector3(bakerPos.x, qPos.y, bakerPos.z));
                var rig = auntie.GetComponent<CharacterRig>();
                if (rig != null) { rig.waving = true; rig.Talk(8f); }
                queueNpcs.Add(auntie);
            }

            // Spawn 3D Robabekya Cart + Giant Megaphone across the lane
            Vector3 cartPos = bakerPos + new Vector3(8.5f, 0.15f, -4.5f);
            var cart = WorldKit.Group(propRoot, "RobabekyaCart");
            cart.position = cartPos;
            WorldKit.Box(cart, "Deck", new Vector3(0, 0.65f, 0), new Vector3(1.6f, 0.3f, 2.2f), MaterialLibrary.Get(Pal.H("#6D4C41")), false);
            WorldKit.Cyl(cart, "Megaphone", new Vector3(-0.3f, 1.55f, 0.4f), 0.35f, 0.9f, MaterialLibrary.Emissive(Pal.H("#00E5FF"), 1.5f), false, Quaternion.Euler(0, 0, 75));

            // ---- 2. Custom Camera Shot 1: Dolly down the 10-person 3D queue!
            AudioManager.Play("whoosh", 0.85f);
            UIManager.ComicPop("طابور الفرن واقف!!", UIKit.Gold);
            Vector3 dA = bakerPos + new Vector3(6.5f, 2.2f, -5.0f);
            Vector3 dB = bakerPos + new Vector3(6.5f, 2.2f, 4.5f);
            for (float t = 0f; t < 1.15f; t += Time.unscaledDeltaTime)
            {
                cam.transform.position = Vector3.Lerp(dA, dB, t / 1.15f);
                cam.transform.LookAt(bakerPos + new Vector3(2.5f, 1.2f, 0f));
                yield return null;
            }

            // Whip-pan to Robabekya Megaphone!
            cam.transform.position = cartPos + new Vector3(-3.2f, 2.1f, 3.2f);
            cam.transform.LookAt(bakerPos + new Vector3(2.5f, 1.2f, 0f));

            // ---- 3. Stage 1: Megaphone Signal Lock (with real pulsing 3D cyan soundwave rings!)
            bool lured = false;
            var ringRoutine = qte.StartCoroutine(PulseMegaphoneWaves(propRoot, cartPos + new Vector3(-0.5f, 1.55f, 0.4f)));
            yield return qte.HoldSteady("اظبط ميكروفون الروبابيكيا عشان تشد الطابور!", 3.0f, 1.8f, ok => lured = ok);
            if (ringRoutine != null) qte.StopCoroutine(ringRoutine);

            // VISUALLY SCATTER 8 OF THE 10 3D AUNTIES SPRINTING DOWN THE STREET!
            AudioManager.Play(lured ? "ding" : "fail", 0.9f);
            UIManager.ComicPop(lured ? "«عندي خلاط قديم!!» الطابور فِضي!" : "نص الطابور مشي!", lured ? UIKit.Green : UIKit.Gold);
            Vector3 scatterGoal = bakerPos + new Vector3(7.5f, 0f, -20f);
            for (float t = 0f; t < 1.15f; t += Time.deltaTime)
            {
                float dt = Time.deltaTime;
                for (int i = 0; i < (lured ? 8 : 5); i++)
                {
                    var a = queueNpcs[i];
                    Vector3 dir = (scatterGoal - a.transform.position).normalized;
                    a.transform.position += dir * (6.2f * dt);
                    a.transform.rotation = Quaternion.Slerp(a.transform.rotation, Quaternion.LookRotation(dir), dt * 10f);
                    var r = a.GetComponent<CharacterRig>();
                    if (r != null) { r.speed = 6.2f; r.waving = true; }
                }
                yield return null;
            }

            // ---- 4. Stage 2: Osta Ragab's 3-Meter 3D Wooden Paddle + 4 RANDOMIZED 3D Flying Pita Loaves!
            cam.transform.position = playerSpot + new Vector3(3.4f, 1.95f, -1.6f);
            cam.transform.LookAt(bakerPos + Vector3.up * 1.4f);

            // Spawn real 3D 3-meter wooden baker's paddle (المطرحة)
            var paddle = WorldKit.Box(propRoot, "BakersPaddle", bakerPos + new Vector3(1.4f, 1.25f, 0f), new Vector3(2.8f, 0.08f, 0.45f), MaterialLibrary.Get(Pal.H("#8D5B34")), false);
            var breadMat = MaterialLibrary.Emissive(Pal.H("#E09F4B"), 0.8f);
            QteDirection[] dirs = { QteDirection.Left, QteDirection.Up, QteDirection.Right };

            int caught = 0;
            for (int round = 0; round < 4; round++)
            {
                // RANDOMIZED direction every throw!
                QteDirection dir = dirs[UnityEngine.Random.Range(0, dirs.Length)];
                Vector3 endOff =
                    dir == QteDirection.Left ? new Vector3(-0.3f, 1.25f, -1.6f) :
                    dir == QteDirection.Right ? new Vector3(-0.3f, 1.25f, 1.6f) :
                    new Vector3(-0.3f, 2.35f, 0f);
                Vector2 uiOff =
                    dir == QteDirection.Left ? new Vector2(-240, 20) :
                    dir == QteDirection.Right ? new Vector2(240, 20) :
                    new Vector2(0, 140);

                // Swing 3D paddle & launch spinning 3D Baladi pita loaf!
                AudioManager.Play("whoosh", 0.8f, 1.1f + round * 0.08f);
                paddle.transform.localRotation = Quaternion.Euler(0, 0, 28f);
                var loaf = WorldKit.Cyl(propRoot, "FlyingLoaf_" + round, bakerPos + new Vector3(2.2f, 1.4f, 0f), 0.36f, 0.08f, breadMat, false, Quaternion.Euler(15, 0, 0));
                Vector3 startP = loaf.transform.position;
                Vector3 targetP = playerSpot + endOff;

                // Fly first 60% of the arc at full speed so you SEE the 3D loaf hurtling at you!
                for (float t = 0f; t < 0.36f; t += Time.deltaTime)
                {
                    float k = (t / 0.36f) * 0.62f;
                    Vector3 p = Vector3.Lerp(startP, targetP, k);
                    p.y += Mathf.Sin(k * Mathf.PI) * 1.4f;
                    loaf.transform.position = p;
                    loaf.transform.Rotate(0, 520f * Time.deltaTime, 180f * Time.deltaTime);
                    yield return null;
                }
                paddle.transform.localRotation = Quaternion.identity;

                // Slow-mo directional catch matching the loaf's ACTUAL 3D trajectory!
                string label = dir == QteDirection.Left ? "رغيف طاير شمال! استلقى!" : dir == QteDirection.Right ? "رغيف طاير يمين! استلقى!" : "رغيف عالي فوق! نُط!";
                QteGrade grade = QteGrade.Miss;
                yield return qte.StickFlick(label, dir, 1.25f, uiOff, g => grade = g, 0.22f);

                if (grade != QteGrade.Miss)
                {
                    caught++;
                    // Snap loaf into player's hands!
                    loaf.transform.position = playerSpot + Vector3.up * 1.25f;
                    if (player.rig != null) player.rig.InteractPose();
                    UIManager.ComicPop("لقطتها!! سخن مولّع!", UIKit.Gold);
                }
                else
                {
                    // Loaf flops onto the asphalt!
                    loaf.transform.position = new Vector3(targetP.x, 0.08f, targetP.z);
                    UIManager.ComicPop("وقع على الأرض!", UIKit.Red);
                }
                yield return new WaitForSeconds(0.18f);
            }

            // Cleanup & restore camera
            UnityEngine.Object.Destroy(propRoot.gameObject);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            if (caught >= 2)
            {
                AudioManager.Play("success", 0.95f);
                GameManager.Instance.Run.sideQuestsDone++;
                InventoryManager.Add("bread_baladi", 5);
                MoneyManager.AddScore(lured ? 1200 : 900, "عيش سخن!");
                player.SpeedMultiplier = Mathf.Max(player.SpeedMultiplier, 1.22f);
                UIManager.MamaToast($"لقطت {caught}/4 أرغفة! ٥ عيش بلدي ببلاش + سرعة زيادة!", "bread_baladi");
                EdgarWrightDirector.SpawnCoinExplosion(bakerPos + Vector3.right * 2f, 18, "عيش بلدي سخن!!");
                GameEvents.Raise("bought:bread_baladi");
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                TimerManager.Instance?.Penalty(10f);
                UIManager.Toast("العيش وقع منك! حاول تاني مع الأسطى رجب!", UIKit.Red, 2.5f);
            }
        }

        static IEnumerator PulseMegaphoneWaves(Transform parent, Vector3 origin)
        {
            var mat = MaterialLibrary.Emissive(Pal.H("#00E5FF"), 1.8f);
            while (true)
            {
                var ring = WorldKit.Cyl(parent, "SoundRing", origin, 0.3f, 0.05f, mat, false, Quaternion.Euler(0, 0, 90));
                AudioManager.Play("honk", 0.35f, 1.5f);
                for (float t = 0f; t < 0.55f; t += Time.unscaledDeltaTime)
                {
                    if (ring == null) yield break;
                    float k = t / 0.55f;
                    ring.transform.position = origin + Vector3.left * (k * 6.5f);
                    ring.transform.localScale = Vector3.one * (1f + k * 5.5f);
                    yield return null;
                }
                if (ring != null) UnityEngine.Object.Destroy(ring);
            }
        }
    }
}
