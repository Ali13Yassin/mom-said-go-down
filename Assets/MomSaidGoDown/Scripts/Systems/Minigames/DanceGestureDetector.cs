using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Zero-button-mashing controller gesture detector for the Alexandrian Dance Duel:
    /// - Left Stick 360° Circle (↻ LS)     -> Spin            (Keyboard: E)
    /// - Right Stick Flick (←/→ RS)        -> ShoulderShake   (Keyboard: J / L)
    /// - Alternating Triggers (LT <-> RT)  -> Footwork        (Keyboard: Q <-> Shift)
    /// - Hold Both Triggers (LT + RT)      -> SharpFreeze     (Keyboard: Space)
    /// </summary>
    public class DanceGestureDetector
    {
        // Spin tracking (cumulative angular sweep on Left Stick)
        bool _hasPrevAngle;
        float _prevAngle;
        float _sweptDeg;
        float _spinResetT;

        // Shoulder shake tracking (Right Stick flick edge)
        bool _rsWasNeutral = true;

        // Footwork tracking (alternating LT / RT taps)
        int _lastTriggerSide; // -1 = LT, +1 = RT
        float _altWindow;
        bool _ltWasDown, _rtWasDown;

        // Sharp freeze tracking (holding both triggers simultaneously)
        float _bothHeldT;
        bool _freezeConsumed;

        float _globalCooldown;

        public void Reset()
        {
            _hasPrevAngle = false;
            _sweptDeg = 0f;
            _rsWasNeutral = true;
            _lastTriggerSide = 0;
            _altWindow = 0f;
            _bothHeldT = 0f;
            _freezeConsumed = false;
            _globalCooldown = 0.15f;
        }

        /// <summary>Call once per frame during Response / Freestyle phases. Returns detected DanceMoveType or None.</summary>
        public DanceMoveType Poll(float dt)
        {
            if (_globalCooldown > 0f) { _globalCooldown -= dt; return DanceMoveType.None; }

            // ---- 1. SHARP FREEZE: Hold Both Triggers (LT + RT >= 0.22s) OR Keyboard [Space]
            float lt = GameInput.LeftTrigger;
            float rt = GameInput.RightTrigger;
            bool ltDown = lt > 0.45f;
            bool rtDown = rt > 0.45f;

            if (ltDown && rtDown)
            {
                _bothHeldT += dt;
                if (!_freezeConsumed && _bothHeldT >= 0.20f)
                {
                    _freezeConsumed = true;
                    _globalCooldown = 0.35f;
                    return DanceMoveType.SharpFreeze;
                }
            }
            else
            {
                _bothHeldT = 0f;
                _freezeConsumed = false;
            }
            if (!GameInput.UsingGamepad && GameInput.JumpPressed)
            {
                _globalCooldown = 0.32f;
                return DanceMoveType.SharpFreeze;
            }

            // ---- 2. QUICK FOOTWORK: Alternating LT <-> RT taps within 0.70s (Keyboard: Q <-> Shift)
            if (_altWindow > 0f) _altWindow -= dt; else _lastTriggerSide = 0;
            bool ltEdge = ltDown && !_ltWasDown && !rtDown;
            bool rtEdge = rtDown && !_rtWasDown && !ltDown;
            _ltWasDown = ltDown;
            _rtWasDown = rtDown;

            if (ltEdge)
            {
                if (_lastTriggerSide == 1 && _altWindow > 0f)
                {
                    _lastTriggerSide = 0; _altWindow = 0f; _globalCooldown = 0.30f;
                    return DanceMoveType.Footwork;
                }
                _lastTriggerSide = -1; _altWindow = 0.72f;
            }
            else if (rtEdge)
            {
                if (_lastTriggerSide == -1 && _altWindow > 0f)
                {
                    _lastTriggerSide = 0; _altWindow = 0f; _globalCooldown = 0.30f;
                    return DanceMoveType.Footwork;
                }
                _lastTriggerSide = 1; _altWindow = 0.72f;
            }

            // ---- 3. SHOULDER SHAKE: Right Stick Left/Right Flick (Keyboard: J / K)
            Vector2 rs = GameInput.RightStick;
            if (rs.magnitude < 0.25f) _rsWasNeutral = true;
            else if (_rsWasNeutral && rs.magnitude > 0.62f)
            {
                _rsWasNeutral = false;
                _globalCooldown = 0.28f;
                return DanceMoveType.ShoulderShake;
            }
            if (!GameInput.UsingGamepad && (GameInput.LightAttackPressed || GameInput.HeavyAttackPressed))
            {
                _globalCooldown = 0.28f;
                return DanceMoveType.ShoulderShake;
            }

            // ---- 4. SPIN: Left Stick 360° Circle Sweep (>= 210° within 0.85s) OR Keyboard [E]
            Vector2 ls = GameInput.Move;
            if (ls.magnitude > 0.52f)
            {
                float ang = Mathf.Atan2(ls.y, ls.x) * Mathf.Rad2Deg;
                if (_hasPrevAngle)
                {
                    float delta = Mathf.Abs(Mathf.DeltaAngle(_prevAngle, ang));
                    if (delta < 120f) _sweptDeg += delta;
                }
                _prevAngle = ang;
                _hasPrevAngle = true;
                _spinResetT = 0.55f;

                if (_sweptDeg >= 200f)
                {
                    _sweptDeg = 0f; _hasPrevAngle = false; _globalCooldown = 0.36f;
                    return DanceMoveType.Spin;
                }
            }
            else
            {
                _spinResetT -= dt;
                if (_spinResetT <= 0f) { _sweptDeg = 0f; _hasPrevAngle = false; }
            }
            if (!GameInput.UsingGamepad && GameInput.InteractPressed)
            {
                _globalCooldown = 0.32f;
                return DanceMoveType.Spin;
            }

            return DanceMoveType.None;
        }
    }
}
