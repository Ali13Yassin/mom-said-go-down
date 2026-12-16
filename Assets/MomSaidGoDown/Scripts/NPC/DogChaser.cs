using UnityEngine;

namespace MomGame
{
    /// <summary>Street dog: sleeps until activated by a random event, then chases the player for a while.</summary>
    public class DogChaser : MonoBehaviour
    {
        public DogRig rig;
        public float speed = 6.4f;
        public float chaseTime = 14f;
        public bool chasing;
        float _timer, _barkCd, _biteCd;
        Vector3 _home;

        void Awake() { _home = transform.position; if (rig == null) rig = GetComponent<DogRig>(); }

        public void StartChase()
        {
            chasing = true;
            _timer = chaseTime;
            AudioManager.PlayAt("bark", transform.position, 1f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            var p = PlayerController.Instance;
            float sp = 0f;
            if (chasing && p != null)
            {
                _timer -= dt;
                Vector3 d = p.transform.position - transform.position; d.y = 0;
                if (d.magnitude > 1.0f)
                {
                    transform.position += d.normalized * speed * dt;
                    sp = speed;
                }
                if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), dt * 8f);
                if (_barkCd <= 0f) { AudioManager.PlayAt("bark", transform.position, 1f); _barkCd = Random.Range(1f, 2f); }
                if (d.magnitude < 1.2f && _biteCd <= 0f)
                {
                    _biteCd = 3f;
                    p.Knockback(d.normalized, 7f);
                    AudioManager.Play("hit");
                    TimerManager.Instance?.Penalty(5f);
                    UIManager.Toast("الكلب لحقك! (-5 ثواني) ... اجري أسرع!", UIKit.Red);
                }
                if (_timer <= 0f || d.magnitude > 30f)
                {
                    chasing = false;
                    UIManager.Toast("الكلب زهق ورجع مكانه. الحمد لله!", UIKit.Teal);
                }
            }
            else
            {
                Vector3 d = _home - transform.position; d.y = 0;
                if (d.magnitude > 0.3f)
                {
                    transform.position += d.normalized * 2.5f * dt; sp = 2.5f;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), dt * 6f);
                }
            }
            if (_barkCd > 0) _barkCd -= dt;
            if (_biteCd > 0) _biteCd -= dt;
            if (rig != null) rig.speed = sp;
        }
    }
}
