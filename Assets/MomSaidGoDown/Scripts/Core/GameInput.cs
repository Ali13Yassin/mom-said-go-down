using System;
using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MomGame
{
    public enum InputDeviceKind { KeyboardMouse, Gamepad }

    /// <summary>
    /// Controller-first input wrapper with radial deadzones, analog triggers, rumble,
    /// active-device tracking for dynamic button prompts, and virtual input for AutoPilot.
    /// Zero button-mashing design: timing, directional parries, lane flicks, and analog dials.
    /// </summary>
    public static class GameInput
    {
        public static Vector2 VirtualMove;
        public static bool VirtualRun;
        public static bool VirtualJump;
        public static Vector2 VirtualLook;

        public static InputDeviceKind ActiveDevice { get; private set; } = InputDeviceKind.KeyboardMouse;
        public static event Action<InputDeviceKind> OnDeviceChanged;

        const float StickDeadzone = 0.16f;
        static Coroutine _rumbleRoutine;

        static Vector2 ApplyDeadzone(Vector2 v)
        {
            float m = v.magnitude;
            if (m < StickDeadzone) return Vector2.zero;
            float scaled = (m - StickDeadzone) / (1f - StickDeadzone);
            return (v / m) * Mathf.Clamp01(scaled);
        }

        /// <summary>Detects whether the player last used Keyboard/Mouse or Gamepad to swap UI prompts live.</summary>
        public static void PollDevice()
        {
#if ENABLE_INPUT_SYSTEM
            var g = Gamepad.current;
            if (g != null)
            {
                bool padActive =
                    g.leftStick.ReadValue().sqrMagnitude > 0.09f ||
                    g.rightStick.ReadValue().sqrMagnitude > 0.09f ||
                    g.dpad.ReadValue().sqrMagnitude > 0.09f ||
                    g.buttonSouth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame ||
                    g.buttonWest.wasPressedThisFrame || g.buttonNorth.wasPressedThisFrame ||
                    g.leftShoulder.wasPressedThisFrame || g.rightShoulder.wasPressedThisFrame ||
                    g.startButton.wasPressedThisFrame || g.selectButton.wasPressedThisFrame ||
                    g.leftTrigger.ReadValue() > 0.25f || g.rightTrigger.ReadValue() > 0.25f;
                if (padActive && ActiveDevice != InputDeviceKind.Gamepad)
                {
                    ActiveDevice = InputDeviceKind.Gamepad;
                    OnDeviceChanged?.Invoke(ActiveDevice);
                    return;
                }
            }
            var k = Keyboard.current;
            var m = Mouse.current;
            bool kbActive =
                (k != null && k.anyKey.wasPressedThisFrame) ||
                (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame || m.delta.ReadValue().sqrMagnitude > 25f));
            if (kbActive && ActiveDevice != InputDeviceKind.KeyboardMouse)
            {
                ActiveDevice = InputDeviceKind.KeyboardMouse;
                OnDeviceChanged?.Invoke(ActiveDevice);
            }
#endif
        }

        public static bool UsingGamepad => ActiveDevice == InputDeviceKind.Gamepad;

        public static string Glyph(string action)
        {
            bool pad = UsingGamepad;
            switch (action)
            {
                case "move": return pad ? "[LS]" : "[WASD]";
                case "interact": return pad ? "[X]" : "[E]";
                case "jump": return pad ? "[A]" : "[Space]";
                case "run": return pad ? "[RT]" : "[Shift]";
                case "cancel": return pad ? "[B]" : "[P/Esc]";
                case "confirm": return pad ? "[A]" : "[Enter]";
                case "special": return pad ? "[RB]" : "[F]";
                case "guard": return pad ? "[LB]" : "[Q]";
                case "bag": return pad ? "[Select]" : "[Tab]";
                case "pause": return pad ? "[Start]" : "[P/Esc]";
                case "answer": return pad ? "[Y]" : "[Q]";
                default: return pad ? "[A]" : "[E]";
            }
        }

        public static Vector2 Move
        {
            get
            {
                Vector2 v = VirtualMove;
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                if (k != null)
                {
                    if (k.wKey.isPressed || k.upArrowKey.isPressed) v.y += 1f;
                    if (k.sKey.isPressed || k.downArrowKey.isPressed) v.y -= 1f;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) v.x += 1f;
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) v.x -= 1f;
                }
                var g = Gamepad.current;
                if (g != null)
                {
                    Vector2 stick = ApplyDeadzone(g.leftStick.ReadValue());
                    if (stick.sqrMagnitude > 0f) v += stick;
                }
#else
                v += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        public static Vector2 RightStick
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var g = Gamepad.current;
                if (g != null) return ApplyDeadzone(g.rightStick.ReadValue());
#endif
                return Vector2.zero;
            }
        }

        public static Vector2 Look
        {
            get
            {
                Vector2 v = VirtualLook;
#if ENABLE_INPUT_SYSTEM
                var m = Mouse.current;
                if (m != null) v += m.delta.ReadValue() * 0.1f;
                var g = Gamepad.current;
                if (g != null)
                {
                    Vector2 rs = ApplyDeadzone(g.rightStick.ReadValue());
                    v += rs * (Time.unscaledDeltaTime * 95f);
                }
#else
                v += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 2f;
#endif
                return v;
            }
        }

        public static float Zoom
        {
            get
            {
                float z = 0f;
#if ENABLE_INPUT_SYSTEM
                var m = Mouse.current;
                if (m != null) z += m.scroll.ReadValue().y / 120f;
                var g = Gamepad.current;
                if (g != null)
                {
                    if (g.dpad.up.isPressed) z += Time.unscaledDeltaTime * 4f;
                    if (g.dpad.down.isPressed) z -= Time.unscaledDeltaTime * 4f;
                }
#else
                z += Input.mouseScrollDelta.y;
#endif
                return z;
            }
        }

        public static float LeftTrigger
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var g = Gamepad.current;
                float v = g != null ? g.leftTrigger.ReadValue() : 0f;
                var k = Keyboard.current;
                if (k != null && k.qKey.isPressed) v = Mathf.Max(v, 1f);
                return v;
#else
                return Input.GetKey(KeyCode.Q) ? 1f : 0f;
#endif
            }
        }

        public static float RightTrigger
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var g = Gamepad.current;
                float v = g != null ? g.rightTrigger.ReadValue() : 0f;
                var k = Keyboard.current;
                if (k != null && (k.leftShiftKey.isPressed || k.eKey.isPressed)) v = Mathf.Max(v, 1f);
                return v;
#else
                return Input.GetKey(KeyCode.LeftShift) ? 1f : 0f;
#endif
            }
        }

        public static bool Run
        {
            get
            {
                if (VirtualRun) return true;
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                var g = Gamepad.current;
                return (k != null && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed)) ||
                       (g != null && (g.leftStickButton.isPressed || g.rightTrigger.ReadValue() > 0.35f || g.rightShoulder.isPressed));
#else
                return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
            }
        }

        public static bool JumpPressed
        {
            get
            {
                if (VirtualJump) { VirtualJump = false; return true; }
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current; var g = Gamepad.current;
                return (k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Space);
#endif
            }
        }

        public static bool InteractPressed => Pressed(KeyId.Interact);
        public static bool AnswerPressed => Pressed(KeyId.Answer);
        public static bool PausePressed => Pressed(KeyId.Pause);
        public static bool InventoryPressed => Pressed(KeyId.Inventory);
        public static bool AdvancePressed => Pressed(KeyId.Advance);
        public static bool CancelPressed => Pressed(KeyId.Cancel);
        public static bool LeftBumperPressed => Pressed(KeyId.LeftBumper);
        public static bool RightBumperPressed => Pressed(KeyId.RightBumper);
        public static bool LightAttackPressed => Pressed(KeyId.LightAttack);
        public static bool HeavyAttackPressed => Pressed(KeyId.HeavyAttack);

        public static Vector2 MousePosition
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var m = Mouse.current;
                return m != null ? m.position.ReadValue() : Vector2.zero;
#else
                return Input.mousePosition;
#endif
            }
        }

        public static bool MouseLeftDown
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var m = Mouse.current;
                return m != null && m.leftButton.wasPressedThisFrame;
#else
                return Input.GetMouseButtonDown(0);
#endif
            }
        }

        public static bool MouseRightDown
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var m = Mouse.current;
                return m != null && m.rightButton.wasPressedThisFrame;
#else
                return Input.GetMouseButtonDown(1);
#endif
            }
        }

        enum KeyId { Interact, Answer, Pause, Inventory, Advance, Cancel, LeftBumper, RightBumper, LightAttack, HeavyAttack }

        static bool Pressed(KeyId id)
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            var g = Gamepad.current;
            switch (id)
            {
                case KeyId.Interact:
                    return (k != null && k.eKey.wasPressedThisFrame) || (g != null && g.buttonWest.wasPressedThisFrame);
                case KeyId.Answer:
                    return (k != null && k.qKey.wasPressedThisFrame) || (g != null && g.buttonNorth.wasPressedThisFrame);
                case KeyId.Pause:
                    return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame)) || (g != null && g.startButton.wasPressedThisFrame);
                case KeyId.Inventory:
                    return (k != null && (k.tabKey.wasPressedThisFrame || k.iKey.wasPressedThisFrame)) || (g != null && g.selectButton.wasPressedThisFrame);
                case KeyId.Advance:
                    return (k != null && (k.spaceKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)) || (g != null && g.buttonSouth.wasPressedThisFrame);
                case KeyId.Cancel:
                    return (k != null && (k.escapeKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame)) || (g != null && g.buttonEast.wasPressedThisFrame);
                case KeyId.LeftBumper:
                    return (k != null && k.qKey.wasPressedThisFrame) || (g != null && g.leftShoulder.wasPressedThisFrame);
                case KeyId.RightBumper:
                    return (k != null && k.fKey.wasPressedThisFrame) || (g != null && g.rightShoulder.wasPressedThisFrame);
                case KeyId.LightAttack:
                    return (k != null && k.jKey.wasPressedThisFrame) || (g != null && g.buttonWest.wasPressedThisFrame);
                case KeyId.HeavyAttack:
                    return (k != null && k.kKey.wasPressedThisFrame) || (g != null && g.buttonNorth.wasPressedThisFrame);
            }
            return false;
#else
            switch (id)
            {
                case KeyId.Interact: return Input.GetKeyDown(KeyCode.E);
                case KeyId.Answer: return Input.GetKeyDown(KeyCode.Q);
                case KeyId.Pause: return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
                case KeyId.Inventory: return Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.I);
                case KeyId.Advance: return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return);
                case KeyId.Cancel: return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.P);
                case KeyId.LeftBumper: return Input.GetKeyDown(KeyCode.Q);
                case KeyId.RightBumper: return Input.GetKeyDown(KeyCode.F);
                case KeyId.LightAttack: return Input.GetKeyDown(KeyCode.J);
                case KeyId.HeavyAttack: return Input.GetKeyDown(KeyCode.K);
            }
            return false;
#endif
        }

        /// <summary>Short controller haptic burst (safe no-op if no gamepad or rumble disabled).</summary>
        public static void Rumble(float low, float high, float duration = 0.14f)
        {
#if ENABLE_INPUT_SYSTEM
            if (!SaveManager.Settings.rumble) return;
            var g = Gamepad.current;
            if (g == null || GameManager.Instance == null) return;
            if (_rumbleRoutine != null) GameManager.Instance.StopCoroutine(_rumbleRoutine);
            _rumbleRoutine = GameManager.Instance.StartCoroutine(RumbleRoutine(g, Mathf.Clamp01(low), Mathf.Clamp01(high), duration));
#endif
        }

        public static void StopRumble()
        {
#if ENABLE_INPUT_SYSTEM
            var g = Gamepad.current;
            if (g != null) g.SetMotorSpeeds(0f, 0f);
#endif
        }

#if ENABLE_INPUT_SYSTEM
        static IEnumerator RumbleRoutine(Gamepad g, float low, float high, float dur)
        {
            g.SetMotorSpeeds(low, high);
            yield return new WaitForSecondsRealtime(dur);
            if (g != null) g.SetMotorSpeeds(0f, 0f);
            _rumbleRoutine = null;
        }
#endif

        public static void ClearVirtual()
        {
            VirtualMove = Vector2.zero; VirtualLook = Vector2.zero; VirtualRun = false; VirtualJump = false;
        }
    }
}
