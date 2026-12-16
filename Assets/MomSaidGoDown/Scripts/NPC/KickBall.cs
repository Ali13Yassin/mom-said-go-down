using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// The kid's football: bounces between the kid and the wall across the landing. Bumps the
    /// player if it hits them. Interacting kicks it back to the kid (optional objective).
    /// </summary>
    public class KickBall : Interactable
    {
        public Vector3 a, b;         // world points of the bounce path
        public float speed = 6f;
        public NPCController kid;
        float _t;
        int _dir = 1;
        float _hitCd, _rest;
        public bool returned;

        public override string Prompt => "شوط الكورة لكريم";

        void Start() { transform.position = a; }

        void Update()
        {
            float dt = Time.deltaTime;
            if (_rest > 0f) { _rest -= dt; return; }
            float len = Vector3.Distance(a, b);
            _t += _dir * speed * dt / len;
            if (_t >= 1f) { _t = 1f; _dir = -1; AudioManager.PlayAt("kick", transform.position, 0.5f); }
            if (_t <= 0f)
            {
                _t = 0f; _dir = 1; _rest = Random.Range(0.6f, 1.6f);
                if (kid != null && kid.rig != null) kid.rig.InteractPose();
                AudioManager.PlayAt("kick", transform.position, 0.7f);
            }
            Vector3 pos = Vector3.Lerp(a, b, _t);
            pos.y += Mathf.Abs(Mathf.Sin(_t * Mathf.PI * 3f)) * 0.35f;
            transform.position = pos;
            transform.Rotate(Vector3.right, speed * 120f * dt * _dir, Space.World);

            var p = PlayerController.Instance;
            if (p != null && _hitCd <= 0f)
            {
                Vector3 d = p.transform.position + Vector3.up * 0.4f - transform.position;
                if (d.magnitude < 0.75f)
                {
                    _hitCd = 2f;
                    p.Knockback(d.normalized, 5f);
                    AudioManager.Play("hit", 0.6f);
                    UIManager.Toast("آه! الكورة جت في وشك!", UIKit.Red);
                    _dir = -_dir;
                }
            }
            if (_hitCd > 0) _hitCd -= dt;
        }

        public override void Interact(PlayerInteraction player)
        {
            _dir = -1;
            _rest = 0f;
            speed = 9f;
            AudioManager.Play("kick");
            if (!returned)
            {
                returned = true;
                GameEvents.Raise("ball_returned");
            }
            if (kid != null) kid.rig?.SetExpression("happy", 3f);
        }
    }
}
