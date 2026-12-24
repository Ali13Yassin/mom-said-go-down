using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Clearly named animation slots for the Alexandrian Shaabi Dance Duel.
    /// Drop real Unity AnimationClips / Animator states into these named fields anytime;
    /// when unassigned, drives swagger-filled procedural Alexandrian dance poses on CharacterRig!
    /// </summary>
    public class DanceAnimSlots : MonoBehaviour
    {
        [Header("Optional Animator & Named Replacement Clip Slots")]
        public Animator optionalAnimator;
        public AnimationClip idleBounce;
        public AnimationClip spin;
        public AnimationClip shoulderShake;
        public AnimationClip footwork;
        public AnimationClip sharpFreeze;
        public AnimationClip scarfFlourish;
        public AnimationClip answerPhone;
        public AnimationClip victoryPose;
        public AnimationClip failStumble;

        public CharacterRig rig;
        public float bpm = 124f;
        public bool active;

        DanceMoveType _curMove = DanceMoveType.None;
        float _moveTimer;
        float _moveDur = 0.65f;
        float _baseYaw;
        bool _hasBaseYaw;

        void Awake()
        {
            if (rig == null) rig = GetComponentInChildren<CharacterRig>();
        }

        public void SetBaseYaw(float yaw)
        {
            _baseYaw = yaw;
            _hasBaseYaw = true;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        /// <summary>Triggers a named dance move slot (plays Animator state if assigned, otherwise runs procedural swagger).</summary>
        public void PlayMove(DanceMoveType move, float duration = 0.68f)
        {
            _curMove = move;
            _moveTimer = duration;
            _moveDur = Mathf.Max(0.15f, duration);

            if (optionalAnimator != null)
            {
                string stateName = move switch
                {
                    DanceMoveType.Spin => "Spin",
                    DanceMoveType.ShoulderShake => "ShoulderShake",
                    DanceMoveType.Footwork => "Footwork",
                    DanceMoveType.SharpFreeze => "SharpFreeze",
                    _ => "IdleBounce"
                };
                optionalAnimator.CrossFadeInFixedTime(stateName, 0.08f);
            }
        }

        /// <summary>Attaches a festive Alexandrian scarf or swagger stick (no knives!) to the dancer's right hand.</summary>
        public void AttachFlourishProp(bool isStick, Color propColor)
        {
            if (rig == null) rig = GetComponentInChildren<CharacterRig>();
            if (rig == null || rig.handR == null) return;
            var mat = MaterialLibrary.Get(propColor, 0.35f);
            if (isStick)
            {
                // Classic Egyptian wooden swagger stick (عصاية صعيدي / إسكندراني)
                WorldKit.Cyl(rig.handR, "SwaggerStick", new Vector3(0f, 0.25f, 0.1f), 0.032f, 0.88f, mat, false, Quaternion.Euler(35f, 0f, 15f));
            }
            else
            {
                // Flowing Alexandrian patterned scarf (شال)
                var scarf = WorldKit.Group(rig.handR, "AlexScarf");
                WorldKit.Box(scarf, "ClothA", new Vector3(0f, -0.18f, 0.05f), new Vector3(0.12f, 0.48f, 0.03f), mat, false, Quaternion.Euler(12f, 0f, 18f));
                WorldKit.Box(scarf, "Trim", new Vector3(0f, -0.42f, 0.07f), new Vector3(0.14f, 0.06f, 0.035f), MaterialLibrary.Emissive(UIKit.Gold, 1.2f), false);
            }
        }

        void LateUpdate()
        {
            if (!active || rig == null || optionalAnimator != null) return;
            if (!_hasBaseYaw) SetBaseYaw(transform.eulerAngles.y);

            float beatPhase = Time.time * (bpm / 60f) * Mathf.PI * 2f;
            float bounce = Mathf.Abs(Mathf.Sin(beatPhase * 0.5f));

            if (_moveTimer > 0f)
            {
                _moveTimer -= Time.deltaTime;
                float k = 1f - Mathf.Clamp01(_moveTimer / _moveDur);

                switch (_curMove)
                {
                    case DanceMoveType.Spin:
                        // Full 360-degree Alexandrian swagger spin with raised scarf/stick!
                        transform.rotation = Quaternion.Euler(0f, _baseYaw + k * 360f, 0f);
                        if (rig.armR != null) rig.armR.localRotation = Quaternion.Euler(-150f, 0f, 35f);
                        if (rig.armL != null) rig.armL.localRotation = Quaternion.Euler(-60f, 0f, -45f);
                        if (rig.hips != null) rig.hips.localPosition = new Vector3(0f, 0.88f + Mathf.Sin(k * Mathf.PI) * 0.14f, 0f);
                        break;

                    case DanceMoveType.ShoulderShake:
                        // Rapid double Alexandrian shoulder pop + torso tilt!
                        transform.rotation = Quaternion.Euler(0f, _baseYaw, 0f);
                        float pop = Mathf.Sin(k * Mathf.PI * 6f);
                        if (rig.torso != null) rig.torso.localRotation = Quaternion.Euler(8f, pop * 18f, pop * 12f);
                        if (rig.armL != null) rig.armL.localRotation = Quaternion.Euler(-75f + pop * 28f, 0f, -35f);
                        if (rig.armR != null) rig.armR.localRotation = Quaternion.Euler(-75f - pop * 28f, 0f, 35f);
                        break;

                    case DanceMoveType.Footwork:
                        // Quick alternating heel-toe kicks & knee bounce!
                        transform.rotation = Quaternion.Euler(0f, _baseYaw, 0f);
                        float step = Mathf.Sin(k * Mathf.PI * 4f);
                        if (rig.legL != null) rig.legL.localRotation = Quaternion.Euler(step * 48f, 0f, -10f);
                        if (rig.legR != null) rig.legR.localRotation = Quaternion.Euler(-step * 48f, 0f, 10f);
                        if (rig.hips != null) rig.hips.localPosition = new Vector3(step * 0.12f, 0.88f + Mathf.Abs(step) * 0.12f, 0f);
                        if (rig.armR != null) rig.armR.localRotation = Quaternion.Euler(-110f, 0f, 25f + step * 15f);
                        break;

                    case DanceMoveType.SharpFreeze:
                        // Dramatic dead-stop freeze pose leaning back with arms locked!
                        transform.rotation = Quaternion.Euler(0f, _baseYaw + 22f, 0f);
                        if (rig.torso != null) rig.torso.localRotation = Quaternion.Euler(-14f, -18f, -10f);
                        if (rig.armL != null) rig.armL.localRotation = Quaternion.Euler(-85f, 45f, 15f);
                        if (rig.armR != null) rig.armR.localRotation = Quaternion.Euler(-140f, -15f, 28f);
                        if (rig.legL != null) rig.legL.localRotation = Quaternion.Euler(-18f, 0f, -12f);
                        if (rig.legR != null) rig.legR.localRotation = Quaternion.Euler(20f, 0f, 12f);
                        break;
                }
            }
            else
            {
                // Continuous on-beat Alexandrian idle swagger bounce!
                transform.rotation = Quaternion.Euler(0f, _baseYaw, 0f);
                float sway = Mathf.Sin(beatPhase * 0.5f);
                if (rig.hips != null) rig.hips.localPosition = new Vector3(0f, 0.88f + bounce * 0.06f, 0f);
                if (rig.torso != null) rig.torso.localRotation = Quaternion.Euler(4f, sway * 8f, sway * 4f);
                if (rig.armL != null) rig.armL.localRotation = Quaternion.Euler(-38f + bounce * 18f, 0f, -16f);
                if (rig.armR != null) rig.armR.localRotation = Quaternion.Euler(-52f - bounce * 22f, 0f, 18f);
            }
        }
    }
}
