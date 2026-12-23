using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Makes Cairo feel alive! Attached to the 4 rolled active street-quest NPCs each run:
    /// - Floats a pulsing comic "!" beacon above the NPC's head
    /// - When the player enters detectRadius, the NPC waves, shouts, and physically jogs to intercept them
    /// - On intercept, triggers EdgarWrightDirector's Freeze-Frame Title Card with an explicit Reward Preview!
    /// </summary>
    public class StreetInterrupter : MonoBehaviour
    {
        public NPCController npc;
        public QuestOffer offer;
        public float detectRadius = 9.0f;
        public float interceptRadius = 2.6f;
        public float jogSpeed = 3.6f;
        public string shoutText = "يا كابتن! ثانية واحدة!";
        public bool completed;

        float _cooldown;
        bool _chasing;
        bool _shouted;
        Vector3 _homePos;
        Transform _beacon;

        void Start()
        {
            if (npc == null) npc = GetComponent<NPCController>();
            _homePos = transform.position;
            BuildBeacon();
        }

        void BuildBeacon()
        {
            // Floating golden "!" comic diamond above the NPC's head
            var mat = MaterialLibrary.Emissive(offer != null ? offer.accent : UIKit.Gold, 1.9f);
            var go = WorldKit.Box(transform, "QuestBeacon", new Vector3(0f, 2.55f, 0f), new Vector3(0.32f, 0.55f, 0.32f), mat, false);
            _beacon = go.transform;
        }

        public void MarkCompleted()
        {
            completed = true;
            _chasing = false;
            if (_beacon != null) _beacon.gameObject.SetActive(false);
            if (npc != null && npc.rig != null) npc.rig.waving = false;
        }

        void Update()
        {
            if (completed || offer == null) return;

            if (_beacon != null)
            {
                _beacon.localPosition = new Vector3(0f, 2.55f + Mathf.Sin(Time.time * 5.5f) * 0.18f, 0f);
                _beacon.Rotate(0f, 130f * Time.deltaTime, 0f, Space.World);
            }

            if (_cooldown > 0f) { _cooldown -= Time.deltaTime; return; }
            if (GameManager.Instance == null || GameManager.Instance.InputLocked) return;
            if (ModeSwitchManager.Instance != null && ModeSwitchManager.Instance.Active) return;
            if (EdgarWrightDirector.Instance != null && EdgarWrightDirector.Instance.Active) return;

            var player = PlayerController.Instance;
            if (player == null) return;

            // Ignore vertical mismatches (e.g. player on 6th floor vs NPC on street)
            float dy = Mathf.Abs(player.transform.position.y - transform.position.y);
            if (dy > 2.2f) { _chasing = false; return; }

            Vector3 toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;

            if (dist < detectRadius)
            {
                if (!_chasing)
                {
                    _chasing = true;
                    if (!_shouted)
                    {
                        _shouted = true;
                        UIManager.Toast(offer.npcNameAr + ": " + shoutText, offer.accent, 2.4f);
                        AudioManager.Voice(false);
                    }
                }

                // Physically jog to intercept the player (staying within 9m of home spot so they don't wander across Cairo)
                Vector3 fromHome = transform.position - _homePos;
                fromHome.y = 0f;
                if (dist > interceptRadius && fromHome.magnitude < 9.5f)
                {
                    Vector3 step = toPlayer.normalized * jogSpeed * Time.deltaTime;
                    transform.position += step;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toPlayer), Time.deltaTime * 10f);
                    if (npc != null && npc.rig != null) { npc.rig.speed = jogSpeed; npc.rig.waving = true; }
                }
                else if (dist <= interceptRadius)
                {
                    _chasing = false;
                    if (npc != null && npc.rig != null) { npc.rig.speed = 0f; npc.rig.waving = false; }
                    TriggerOffer();
                }
            }
            else if (_chasing)
            {
                _chasing = false;
                if (npc != null && npc.rig != null) { npc.rig.speed = 0f; npc.rig.waving = false; }
            }
        }

        public void TriggerOffer()
        {
            if (completed || offer == null || EdgarWrightDirector.Instance == null) return;
            EdgarWrightDirector.Instance.PlayInterceptionCard(
                npc,
                offer,
                onAccept: () =>
                {
                    _cooldown = 12f;
                    offer.onAccept?.Invoke();
                },
                onDecline: () =>
                {
                    _cooldown = 38f;
                    UIManager.Toast(offer.npcNameAr + ": ماشي يا عم المستعجل!", UIKit.Brown, 2.0f);
                });
        }
    }

    /// <summary>
    /// Lightweight ambient Cairo street life: nearby pedestrians & shopkeepers pop occasional
    /// non-blocking barks as you sprint past so the neighborhood feels loud and alive.
    /// </summary>
    public class AmbientStreetBarks : MonoBehaviour
    {
        static readonly string[] Barks =
        {
            "وسّع يا كابتن!",
            "حاسب التوك توك!",
            "العيش سخن مولّع!",
            "يا ساتر على الزحمة!",
            "صباح الفل يا نجم!",
            "حد معاه فكة مية؟",
            "الماتش هيبدأ يا جدعان!",
            "يا عم امشي على الرصيف!"
        };

        float _nextBark = 9f;

        void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.InputLocked) return;
            if (ModeSwitchManager.Instance != null && ModeSwitchManager.Instance.Active) return;
            var p = PlayerController.Instance;
            if (p == null || p.transform.position.y > 4f) return; // only on the street

            _nextBark -= Time.deltaTime;
            if (_nextBark > 0f) return;
            _nextBark = Random.Range(11f, 18f);

            string line = Barks[Random.Range(0, Barks.Length)];
            UIManager.Toast("الشارع: «" + line + "»", Pal.H("#37474F"), 2.2f);
        }
    }
}
