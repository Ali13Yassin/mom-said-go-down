using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    public enum NPCMode { Idle, Wander, Patrol, Scripted }

    /// <summary>
    /// Lightweight NPC movement: idle (looks at the player), wander in a radius, patrol waypoints,
    /// or scripted MoveTo. Drives the CharacterRig animation.
    /// </summary>
    public class NPCController : MonoBehaviour
    {
        public NPCMode mode = NPCMode.Idle;
        public CharacterRig rig;
        public float walkSpeed = 1.4f;
        public float wanderRadius = 4f;
        public List<Vector3> waypoints = new List<Vector3>();
        public float waitAtPoint = 1.5f;
        public bool lookAtPlayer = true;
        public float lookRadius = 5f;
        public bool waveAtPlayer;
        public bool pauseNearPlayer = true;

        Vector3 _home, _target;
        int _wp;
        float _wait, _faceTimer;
        Transform _faceTarget;
        System.Action _onArrive;

        void Awake()
        {
            if (rig == null) rig = GetComponentInChildren<CharacterRig>();
            _home = transform.position;
            _target = transform.position;
        }

        public void FaceTarget(Transform t, float seconds) { _faceTarget = t; _faceTimer = seconds; }

        public void MoveTo(Vector3 pos, System.Action onArrive = null)
        {
            mode = NPCMode.Scripted;
            _target = pos;
            _onArrive = onArrive;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float speed = 0f;
            var player = PlayerController.Instance;
            bool playerNear = player != null && (player.transform.position - transform.position).sqrMagnitude < lookRadius * lookRadius;
            bool talking = DialogueManager.Instance != null && DialogueManager.Instance.ActiveRig == rig && rig != null;

            if (_faceTimer > 0f || talking)
            {
                _faceTimer -= dt;
                Transform ft = _faceTarget != null ? _faceTarget : player != null ? player.transform : null;
                if (ft != null) Face(ft.position, dt * 8f);
            }
            else
            {
                switch (mode)
                {
                    case NPCMode.Idle:
                        if (lookAtPlayer && playerNear && player != null) Face(player.transform.position, dt * 3f);
                        break;
                    case NPCMode.Wander:
                        if (pauseNearPlayer && playerNear && (player.transform.position - transform.position).sqrMagnitude < 2.5f) { Face(player.transform.position, dt * 4f); break; }
                        if (_wait > 0f) { _wait -= dt; break; }
                        if (MoveTowards(_target, dt, ref speed))
                        {
                            _wait = Random.Range(1f, 3.5f);
                            Vector2 r = Random.insideUnitCircle * wanderRadius;
                            _target = _home + new Vector3(r.x, 0, r.y);
                        }
                        break;
                    case NPCMode.Patrol:
                        if (waypoints.Count == 0) break;
                        if (_wait > 0f) { _wait -= dt; break; }
                        if (MoveTowards(waypoints[_wp], dt, ref speed))
                        {
                            _wp = (_wp + 1) % waypoints.Count;
                            _wait = waitAtPoint;
                        }
                        break;
                    case NPCMode.Scripted:
                        if (MoveTowards(_target, dt, ref speed))
                        {
                            mode = NPCMode.Idle;
                            var cb = _onArrive; _onArrive = null; cb?.Invoke();
                        }
                        break;
                }
            }
            if (rig != null)
            {
                rig.speed = speed;
                rig.waving = waveAtPlayer && (playerNear || player == null) && speed < 0.1f;
            }
        }

        bool MoveTowards(Vector3 target, float dt, ref float speed)
        {
            Vector3 d = target - transform.position; d.y = 0;
            if (d.magnitude < 0.15f) return true;
            Vector3 step = d.normalized * walkSpeed * dt;
            if (step.magnitude > d.magnitude) step = d;
            transform.position += step;
            Face(transform.position + d, dt * 8f);
            speed = walkSpeed;
            return false;
        }

        void Face(Vector3 p, float t)
        {
            Vector3 d = p - transform.position; d.y = 0;
            if (d.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Mathf.Clamp01(t));
        }
    }
}
