using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Vehicle driving a straight lane from A to B, then looping. Slows and honks when the player
    /// is in front, knocks the player aside on contact (costs time and counts as a mistake).
    /// </summary>
    public class TrafficMover : MonoBehaviour
    {
        public Vector3 from, to;
        public float speed = 7f;
        public string horn = "honk";
        public float hitRadius = 1.6f;
        public float length = 2.2f;
        public float startOffset;
        public static int HitsThisLevel;

        float _t, _honkCd, _hitCd, _cur;
        DogRig _animal;
        Vector3 Dir => (to - from).normalized;

        void Start()
        {
            float len = Vector3.Distance(from, to);
            _t = Mathf.Repeat(startOffset, 1f) * len;
            speed *= Difficulty.TrafficSpeed;
            _animal = GetComponentInChildren<DogRig>();
            _cur = speed;
            transform.rotation = Quaternion.LookRotation(Dir);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float len = Vector3.Distance(from, to);
            var p = PlayerController.Instance;
            float target = speed;
            if (p != null)
            {
                Vector3 rel = p.transform.position - transform.position;
                float ahead = Vector3.Dot(rel, Dir);
                float side = Vector3.Cross(Dir, rel).y;
                if (ahead > 0 && ahead < 9f && Mathf.Abs(side) < 1.6f)
                {
                    target = speed * Difficulty.TrafficBrake;
                    if (_honkCd <= 0f) { AudioManager.PlayAt(horn, transform.position, 0.9f); _honkCd = 2.5f; }
                }
                // collision check against a capsule along the vehicle's length
                if (_hitCd <= 0f && Mathf.Abs(ahead) < length && Mathf.Abs(side) < hitRadius * 0.75f && Mathf.Abs(rel.y) < 1.5f)
                {
                    _hitCd = 2.5f;
                    Hit(p, side);
                }
            }
            _cur = Mathf.MoveTowards(_cur, target, dt * 10f);
            _t += _cur * dt;
            if (_t > len) _t -= len;
            transform.position = from + Dir * _t;
            if (_animal != null) _animal.speed = _cur * 1.6f;
            if (_honkCd > 0) _honkCd -= dt;
            if (_hitCd > 0) _hitCd -= dt;
        }

        void Hit(PlayerController p, float side)
        {
            Vector3 push = Vector3.Cross(Vector3.up, Dir) * (side >= 0 ? -1f : 1f);
            push = -push; // away from the lane centre toward the side the player is on
            p.Knockback(push + Dir * 0.5f, 9f);
            AudioManager.Play("hit");
            AudioManager.PlayAt(horn, transform.position);
            HitsThisLevel++;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Run.carHits++;
                GameManager.Instance.AddMistake("car_hit");
            }
            if (TimerManager.Instance != null) TimerManager.Instance.Penalty(Difficulty.HitPenalty);
            string[] shouts = { "حاسب يا كابتن!", "يا أسطى وسع شوية!", "إنت أعمى يا جدع؟!", "بص قدامك يا باشا!" };
            UIManager.Toast(shouts[Random.Range(0, shouts.Length)] + "  (-" + Difficulty.HitPenalty + " ثواني)", UIKit.Red);
            GameEvents.Raise("car_hit");
        }
    }
}
