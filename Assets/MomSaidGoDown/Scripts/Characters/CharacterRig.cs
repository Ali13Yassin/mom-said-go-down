using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Procedural animation for the cartoon characters built by CharacterBuilder:
    /// idle breathing, walk/run cycle, jump pose, talking gestures, waving, carrying bags,
    /// blinking and simple facial expressions.
    /// </summary>
    public class CharacterRig : MonoBehaviour
    {
        public Transform hips, torso, head, armL, armR, legL, legR, browL, browR, mouth, eyeL, eyeR, handR, handL;
        public float speed;          // m/s, set by controller
        public bool grounded = true;
        public bool carrying;
        public bool waving;
        public float talkTimer;
        public float interactTimer;
        public string expression = "neutral";
        public float walkScale = 1f;

        float _phase, _blinkT, _nextBlink = 3f, _exprT;
        Vector3 _hipsBase, _torsoScale, _mouthScale, _browLPos, _browRPos;
        bool _init;

        void Init()
        {
            if (_init || hips == null) return;
            _init = true;
            _hipsBase = hips.localPosition;
            _torsoScale = torso.localScale;
            if (mouth) _mouthScale = mouth.localScale;
            if (browL) _browLPos = browL.localPosition;
            if (browR) _browRPos = browR.localPosition;
            _phase = Random.value * 10f;
        }

        public void Talk(float seconds = 1.5f) { talkTimer = seconds; }
        public void InteractPose() { interactTimer = 0.6f; }
        public void SetExpression(string e, float seconds = 3f) { expression = string.IsNullOrEmpty(e) ? "neutral" : e; _exprT = seconds; }

        void LateUpdate()
        {
            Init();
            if (!_init) return;
            float dt = Time.deltaTime;
            float t = Time.time + _phase;
            float sp = Mathf.Clamp01(speed / 7.5f);
            _phase += dt * speed * 1.9f * walkScale;
            float cyc = _phase;
            float swing = Mathf.Sin(cyc) * Mathf.Lerp(0f, 55f, Mathf.Clamp01(speed / 5f));

            // legs
            if (grounded)
            {
                legL.localRotation = Quaternion.Euler(swing, 0, 0);
                legR.localRotation = Quaternion.Euler(-swing, 0, 0);
            }
            else
            {
                legL.localRotation = Quaternion.Slerp(legL.localRotation, Quaternion.Euler(-35, 0, 0), dt * 12f);
                legR.localRotation = Quaternion.Slerp(legR.localRotation, Quaternion.Euler(20, 0, 0), dt * 12f);
            }

            // arms
            Quaternion aL, aR;
            if (!grounded)
            {
                aL = Quaternion.Euler(-150, 0, -20); aR = Quaternion.Euler(-150, 0, 20);
            }
            else if (carrying)
            {
                aL = Quaternion.Euler(-8 + swing * 0.15f, 0, -12); aR = Quaternion.Euler(-8 - swing * 0.15f, 0, 12);
            }
            else
            {
                aL = Quaternion.Euler(-swing * 0.8f, 0, -6 - sp * 4); aR = Quaternion.Euler(swing * 0.8f, 0, 6 + sp * 4);
            }
            if (talkTimer > 0f && grounded && speed < 0.5f)
            {
                aR = Quaternion.Euler(-45 + Mathf.Sin(t * 7f) * 20f, 0, 25 + Mathf.Sin(t * 5f) * 10f);
                if (!carrying) aL = Quaternion.Euler(-20 + Mathf.Sin(t * 6f + 1f) * 12f, 0, -15);
            }
            if (interactTimer > 0f) aR = Quaternion.Euler(-80, 0, 5);
            if (waving) aR = Quaternion.Euler(-165, 0, 25 + Mathf.Sin(t * 10f) * 25f);
            armL.localRotation = Quaternion.Slerp(armL.localRotation, aL, dt * 14f);
            armR.localRotation = Quaternion.Slerp(armR.localRotation, aR, dt * 14f);

            // body bob / breathing / lean
            float bob = grounded ? Mathf.Abs(Mathf.Sin(cyc)) * 0.06f * Mathf.Clamp01(speed / 3f) : 0f;
            hips.localPosition = _hipsBase + Vector3.up * bob;
            float breath = 1f + Mathf.Sin(t * 2.2f) * 0.015f;
            torso.localScale = new Vector3(_torsoScale.x, _torsoScale.y * breath, _torsoScale.z);
            torso.localRotation = Quaternion.Euler(sp * 10f, Mathf.Sin(cyc) * 4f * sp, 0);

            // head
            float nod = talkTimer > 0f ? Mathf.Sin(t * 9f) * 6f : Mathf.Sin(t * 0.8f) * 2f;
            head.localRotation = Quaternion.Euler(nod - sp * 6f, Mathf.Sin(t * 0.5f) * 6f, 0);

            // mouth
            if (mouth)
            {
                Vector3 ms = _mouthScale;
                switch (expression)
                {
                    case "happy": ms = new Vector3(_mouthScale.x * 1.5f, _mouthScale.y * 1.6f, _mouthScale.z); break;
                    case "surprised": ms = new Vector3(_mouthScale.x * 0.6f, _mouthScale.y * 3.2f, _mouthScale.z); break;
                    case "angry": ms = new Vector3(_mouthScale.x * 1.2f, _mouthScale.y * 0.7f, _mouthScale.z); break;
                    case "sad": ms = new Vector3(_mouthScale.x * 0.8f, _mouthScale.y * 0.8f, _mouthScale.z); break;
                }
                if (talkTimer > 0f) ms.y *= 1f + Mathf.Abs(Mathf.Sin(t * 16f)) * 1.8f;
                mouth.localScale = Vector3.Lerp(mouth.localScale, ms, dt * 18f);
            }
            if (browL && browR)
            {
                float rz = 0f, up = 0f;
                switch (expression)
                {
                    case "angry": rz = 22f; up = -0.015f; break;
                    case "surprised": up = 0.04f; break;
                    case "sad": rz = -18f; break;
                    case "happy": up = 0.015f; break;
                }
                browL.localRotation = Quaternion.Euler(0, 0, -rz);
                browR.localRotation = Quaternion.Euler(0, 0, rz);
                browL.localPosition = _browLPos + Vector3.up * up;
                browR.localPosition = _browRPos + Vector3.up * up;
            }

            // blink
            _blinkT += dt;
            if (eyeL && eyeR)
            {
                float s = 1f;
                if (_blinkT > _nextBlink) { s = 0.1f; if (_blinkT > _nextBlink + 0.12f) { _blinkT = 0; _nextBlink = Random.Range(2.5f, 5f); } }
                var e = eyeL.localScale; e.y = Mathf.Lerp(e.y, e.x * s, dt * 40f); eyeL.localScale = e;
                e = eyeR.localScale; e.y = Mathf.Lerp(e.y, e.x * s, dt * 40f); eyeR.localScale = e;
            }

            if (talkTimer > 0f) talkTimer -= dt;
            if (interactTimer > 0f) interactTimer -= dt;
            if (_exprT > 0f) { _exprT -= dt; if (_exprT <= 0f) expression = "neutral"; }
        }
    }
}
