using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MomGame
{
    /// <summary>
    /// Thin input wrapper so gameplay code never talks to an input backend directly.
    /// Supports the Input System package (project default) and the legacy Input Manager.
    /// AutoPilot can inject virtual input for automated play tests.
    /// </summary>
    public static class GameInput
    {
        // Virtual input used by the automated play test.
        public static Vector2 VirtualMove;
        public static bool VirtualRun;
        public static bool VirtualJump;
        public static Vector2 VirtualLook;

        public static Vector2 Move
        {
            get
            {
                Vector2 v = VirtualMove;
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                if (k != null)
                {
                    if (k.wKey.isPressed || k.upArrowKey.isPressed) v.y += 1;
                    if (k.sKey.isPressed || k.downArrowKey.isPressed) v.y -= 1;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) v.x += 1;
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) v.x -= 1;
                }
                var g = Gamepad.current;
                if (g != null) v += g.leftStick.ReadValue();
#else
                v += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
                return Vector2.ClampMagnitude(v, 1f);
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
                if (g != null) v += g.rightStick.ReadValue() * 6f;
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
#if ENABLE_INPUT_SYSTEM
                var m = Mouse.current;
                return m != null ? m.scroll.ReadValue().y / 120f : 0f;
#else
                return Input.mouseScrollDelta.y;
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
                       (g != null && g.leftStickButton.isPressed);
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

        enum KeyId { Interact, Answer, Pause, Inventory, Advance }

        static bool Pressed(KeyId id)
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current; var g = Gamepad.current;
            if (k == null) return false;
            switch (id)
            {
                case KeyId.Interact: return k.eKey.wasPressedThisFrame || (g != null && g.buttonWest.wasPressedThisFrame);
                case KeyId.Answer: return k.qKey.wasPressedThisFrame || (g != null && g.buttonNorth.wasPressedThisFrame);
                case KeyId.Pause: return k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame || (g != null && g.startButton.wasPressedThisFrame);
                case KeyId.Inventory: return k.tabKey.wasPressedThisFrame || k.iKey.wasPressedThisFrame || (g != null && g.selectButton.wasPressedThisFrame);
                case KeyId.Advance: return k.spaceKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || (g != null && g.buttonSouth.wasPressedThisFrame);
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
            }
            return false;
#endif
        }

        public static void ClearVirtual()
        {
            VirtualMove = Vector2.zero; VirtualLook = Vector2.zero; VirtualRun = false; VirtualJump = false;
        }
    }
}
