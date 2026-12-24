using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Third-person CharacterController movement: camera-relative WASD, Shift run, Space jump,
    /// ground detection, smooth rotation, knockback, footsteps and procedural animation.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        public float walkSpeed = 5.5f;
        public float runSpeed = 9.4f;
        public float acceleration = 20f;
        public float jumpHeight = 1.45f;
        public float gravity = -26f;
        public float turnSpeed = 16f;
        public CharacterRig rig;
        public Transform cameraTransform;

        CharacterController _cc;
        Vector3 _planar;
        float _vy;
        Vector3 _knock;
        bool _grounded = true;
        float _stepDist;
        float _ungroundedTime;
        public bool Grounded => _grounded;
        public Vector3 Velocity => _planar + Vector3.up * _vy;
        public float SpeedMultiplier = 1f;
        public float Stamina { get; private set; } = 1f;
        public bool Exhausted => _exhausted;
        public float BagSlowdown { get; private set; } = 1f;
        bool _exhausted;
        float _regenDelay;

        void Awake()
        {
            Instance = this;
            _cc = GetComponent<CharacterController>();
            // Always ensure the player wears the updated HeroJacket look matching player.png (even on older baked prefabs)
            var oldBody = transform.Find("Body");
            if (oldBody != null && oldBody.Find("Hips/Torso/ScarabPendant") == null)
            {
                Destroy(oldBody.gameObject);
                var newBody = CharacterBuilder.Build("Body", CharacterBuilder.PlayerStyle());
                newBody.transform.SetParent(transform, false);
                WorldKit.SetLayerRecursive(newBody, gameObject.layer);
                rig = newBody.GetComponent<CharacterRig>();
                var cv = GetComponent<CarryVisual>();
                if (cv != null) cv.rig = rig;
            }
            if (rig == null) rig = GetComponentInChildren<CharacterRig>();
        }

        void Start()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            bool locked = GameManager.Instance != null && GameManager.Instance.InputLocked;
            Vector2 input = locked ? Vector2.zero : GameInput.Move;
            bool wantRun = !locked && GameInput.Run && input.sqrMagnitude > 0.01f;
            // sprint stamina: running drains it, it refills after a short pause; empty = wait until 30%
            if (_exhausted && Stamina >= 0.3f) _exhausted = false;
            bool run = wantRun && !_exhausted && Stamina > 0f;
            if (run) { Stamina -= Difficulty.StaminaDrain * dt; _regenDelay = 0.7f; if (Stamina <= 0f) { Stamina = 0f; _exhausted = true; AudioManager.Play("error", 0.3f, 0.7f); } }
            else if (_regenDelay > 0f) _regenDelay -= dt;
            else Stamina = Mathf.Min(1f, Stamina + Difficulty.StaminaRegen * dt);
            // Pure arcade feel: zero grocery bag slowdown
            BagSlowdown = 1f;
            float weight = 1f;

            Vector3 fwd = Vector3.forward, right = Vector3.right;
            if (cameraTransform != null)
            {
                fwd = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
                if (fwd.sqrMagnitude < 0.01f) fwd = transform.forward;
                right = Vector3.Cross(Vector3.up, fwd);
            }
            Vector3 wish = (fwd * input.y + right * input.x);
            if (wish.sqrMagnitude > 1f) wish.Normalize();
            float target = (run ? runSpeed : walkSpeed) * SpeedMultiplier * weight;
            _planar = Vector3.MoveTowards(_planar, wish * target, acceleration * dt * (wish.sqrMagnitude > 0.01f ? 1f : 1.4f));

            // ground check: CharacterController flag + short sphere cast for stairs/edges
            bool ccGround = _cc.isGrounded;
            bool cast = Physics.SphereCast(transform.position + Vector3.up * (_cc.radius + 0.05f), _cc.radius * 0.9f, Vector3.down,
                out _, 0.2f, ~(1 << 2), QueryTriggerInteraction.Ignore);
            bool wasGrounded = _grounded;
            _grounded = ccGround || (cast && _vy <= 0.5f);
            if (_grounded) _ungroundedTime = 0f; else _ungroundedTime += dt;

            if (_grounded && _vy < 0f) _vy = -3f;
            if (!locked && GameInput.JumpPressed && (_grounded || _ungroundedTime < 0.12f))
            {
                _vy = Mathf.Sqrt(2f * jumpHeight * -gravity);
                _grounded = false; _ungroundedTime = 1f;
                AudioManager.Play("jump", 0.5f);
            }
            _vy += gravity * dt;
            if (!wasGrounded && _grounded && _vy < -8f) AudioManager.Play("land", 0.5f);

            _knock = Vector3.MoveTowards(_knock, Vector3.zero, 18f * dt);
            Vector3 move = (_planar + _knock) * dt + Vector3.up * _vy * dt;
            _cc.Move(move);
            if ((_cc.collisionFlags & CollisionFlags.Above) != 0 && _vy > 0) _vy = 0f;

            if (wish.sqrMagnitude > 0.01f)
            {
                var rot = Quaternion.LookRotation(wish, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, rot, turnSpeed * dt);
            }

            float planarSpeed = new Vector3(_cc.velocity.x, 0, _cc.velocity.z).magnitude;
            if (rig != null)
            {
                rig.speed = planarSpeed;
                rig.grounded = _grounded;
                rig.carrying = InventoryManager.TotalItems > 0;
            }

            if (_grounded && planarSpeed > 0.5f)
            {
                _stepDist += planarSpeed * dt;
                float stride = run ? 1.1f : 0.8f;
                if (_stepDist > stride) { _stepDist = 0f; AudioManager.Play("step", 0.35f, Random.Range(0.9f, 1.15f)); }
            }

            // safety net: fell out of the world
            if (transform.position.y < -30f && LevelManager.Instance != null) LevelManager.Instance.RespawnPlayer();
        }

        public void Teleport(Vector3 pos, float yaw)
        {
            _cc.enabled = false;
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            _planar = Vector3.zero; _vy = 0f; _knock = Vector3.zero;
            _cc.enabled = true;
            if (CameraController.Instance != null) CameraController.Instance.SnapBehind();
        }

        public void Knockback(Vector3 dir, float force)
        {
            dir.y = 0;
            _knock = dir.normalized * force;
            _vy = 4f;
            _grounded = false;
        }
    }
}
