using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Mouse-orbit third-person camera with smoothing, scroll zoom and sphere-cast collision so
    /// it does not clip through walls (important in the narrow Egyptian staircase).
    /// A custom controller is used instead of Cinemachine so the whole rig can be generated
    /// from code with no package dependency.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        public Transform target;
        public float distance = 4.2f;
        public float minDistance = 1.6f, maxDistance = 7f;
        public float height = 1.55f;
        public float sensitivity = 2.2f;
        public float minPitch = -35f, maxPitch = 70f;
        public float collisionRadius = 0.25f;
        public LayerMask collisionMask = ~(1 << 2);
        public float yaw, pitch = 15f;

        float _curDist;
        Vector3 _pivotVel;
        Vector3 _pivot;
        public Transform focusOverride; // used for dialogue close-ups

        void Awake()
        {
            Instance = this;
            _curDist = distance;
        }

        void Start()
        {
            if (target != null) { _pivot = target.position + Vector3.up * height; yaw = target.eulerAngles.y; }
        }

        public void SnapBehind()
        {
            if (target == null) return;
            yaw = target.eulerAngles.y;
            pitch = 15f;
            _pivot = target.position + Vector3.up * height;
            LateUpdate();
        }

        void LateUpdate()
        {
            if (target == null) return;
            bool locked = GameManager.Instance != null && GameManager.Instance.InputLocked;
            var settings = SaveManager.Settings;
            if (!locked)
            {
                Vector2 look = GameInput.Look * sensitivity * settings.sensitivity;
                yaw += look.x;
                pitch += (settings.invertY ? 1f : -1f) * look.y;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
                distance = Mathf.Clamp(distance - GameInput.Zoom * 0.6f, minDistance, maxDistance);
            }

            Vector3 desiredPivot = (focusOverride != null ? Vector3.Lerp(target.position, focusOverride.position, 0.5f) : target.position) + Vector3.up * height;
            _pivot = Vector3.SmoothDamp(_pivot, desiredPivot, ref _pivotVel, 0.06f);
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
            float wanted = focusOverride != null ? Mathf.Min(distance, 3f) : distance;
            Vector3 dir = rot * Vector3.back;

            float allowed = wanted;
            if (Physics.SphereCast(_pivot, collisionRadius, dir, out RaycastHit hit, wanted, collisionMask, QueryTriggerInteraction.Ignore))
                allowed = Mathf.Max(0.4f, hit.distance - 0.05f);
            _curDist = allowed < _curDist ? allowed : Mathf.Lerp(_curDist, allowed, Time.deltaTime * 4f);

            transform.position = _pivot + dir * _curDist;
            transform.rotation = rot;

            // hide the character's head when the camera is pushed into it
            if (PlayerController.Instance != null && PlayerController.Instance.rig != null)
            {
                bool close = _curDist < 0.9f;
                var h = PlayerController.Instance.rig.head;
                if (h != null && h.gameObject.activeSelf == close) h.gameObject.SetActive(!close);
            }
        }
    }
}
