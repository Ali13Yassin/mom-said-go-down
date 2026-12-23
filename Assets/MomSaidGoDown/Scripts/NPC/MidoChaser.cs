using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Little brother Mido (ميدو) on rollerblades! Spawns during Mama's Orange Patience stage
    /// to chase you around the street block as an active arcade hazard.
    /// </summary>
    public class MidoChaser : MonoBehaviour
    {
        public CharacterRig rig;
        public float speed = 7.2f;
        public bool active;
        float _tauntCd, _hitCd;

        static readonly string[] Taunts =
        {
            "ماما بتقولك فين العيش!!",
            "هقول لماما إنك بتتفسح!",
            "قفشتك يا فالح!",
            "استنى رايح فين؟!"
        };

        void Awake()
        {
            if (rig == null) rig = GetComponentInChildren<CharacterRig>();
        }

        public void Activate(Vector3 startPos)
        {
            transform.position = startPos;
            gameObject.SetActive(true);
            active = true;
            _tauntCd = 1f;
        }

        void Update()
        {
            if (!active) return;
            if (GameManager.Instance != null && GameManager.Instance.InputLocked) return;
            var p = PlayerController.Instance;
            if (p == null) return;

            float dt = Time.deltaTime;
            bool red = TimerManager.Instance != null && TimerManager.Instance.Stage == PatienceStage.Red;
            float curSpeed = red ? speed * 1.2f : speed;

            Vector3 d = p.transform.position - transform.position;
            d.y = 0f;
            float dist = d.magnitude;

            if (dist > 1.1f)
            {
                transform.position += d.normalized * curSpeed * dt;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), dt * 9f);
                if (rig != null) rig.speed = curSpeed;
            }
            else if (rig != null) rig.speed = 0f;

            if (_tauntCd <= 0f && dist < 14f)
            {
                _tauntCd = 7f;
                AudioManager.PlayAt("npcvoice", transform.position, 0.8f);
                UIManager.Toast("ميدو: " + Taunts[Random.Range(0, Taunts.Length)], UIKit.Gold, 2.2f);
            }

            if (dist < 1.25f && _hitCd <= 0f)
            {
                _hitCd = 4f;
                p.Knockback(d.normalized, 8f);
                AudioManager.Play("hit");
                GameInput.Rumble(0.45f, 0.35f, 0.2f);
                if (GameManager.Instance != null) GameManager.Instance.Run.carHits++;
                UIManager.ComicPop("طاخ! ميدو!", UIKit.Red);
            }

            if (_tauntCd > 0f) _tauntCd -= dt;
            if (_hitCd > 0f) _hitCd -= dt;
        }
    }
}
