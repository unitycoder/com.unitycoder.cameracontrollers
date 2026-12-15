using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UnityCoder.CameraControllers
{
    public struct ControllerFrame
    {
        public Vector2 Move, Look, Pointer, Aim;
        public float Zoom, Lift, Roll;
        public bool Jump, JumpHeld, Sprint, Crouch, Brake, Rotate, Pan, Click, ToggleCursor;
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("Camera Controllers/Shared Input")]
    public sealed class ControllerInput : MonoBehaviour
    {
        public bool keyboardMouse = true, gamepad = true, touch = true;
        public bool drawTouchControls = true;
        public bool forceTouchOverlay;
        public bool touchTapOnly, touchPanOnly;
        private float lastPinch;
        [Min(1)] public float touchStickRadius = 85;
        public float mouseSensitivity = 0.12f, stickLookSpeed = 150, touchSensitivity = 0.18f;
        public bool useExternalInput;
        public ControllerFrame ExternalFrame { get; set; }
        private ControllerFrame cached;
        private int frame = -1;
        private int moveFinger = -1, lookFinger = -1;
        private Vector2 moveStart;
        public ControllerFrame Read()
        {
            if (frame == Time.frameCount) return cached;
            frame = Time.frameCount;
            if (useExternalInput) return cached = ExternalFrame;
            var f = new ControllerFrame();
#if ENABLE_INPUT_SYSTEM
            if (keyboardMouse)
            {
                var k = Keyboard.current; var m = Mouse.current;
                if (k != null)
                {
                    f.Move = new Vector2((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0), (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0));
                    f.Jump = k.spaceKey.wasPressedThisFrame; f.JumpHeld = k.spaceKey.isPressed;
                    f.Sprint = k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
                    f.Crouch = k.leftCtrlKey.isPressed || k.cKey.isPressed;
                    f.Brake = k.spaceKey.isPressed; f.Lift = (k.eKey.isPressed ? 1 : 0) - (k.qKey.isPressed ? 1 : 0);
                    f.Roll = f.Lift; f.ToggleCursor = k.escapeKey.wasPressedThisFrame;
                }
                if (m != null)
                {
                    f.Look = m.delta.ReadValue() * mouseSensitivity; f.Pointer = m.position.ReadValue();
                    f.Zoom = Mathf.Clamp(m.scroll.ReadValue().y / 120f, -5, 5);
                    f.Rotate = m.rightButton.isPressed; f.Pan = m.middleButton.isPressed;
                    f.Click = m.leftButton.wasPressedThisFrame;
                }
            }
            if (gamepad && Gamepad.current != null)
            {
                var g = Gamepad.current;
                if (g.leftStick.ReadValue().sqrMagnitude > 0.01f) f.Move = g.leftStick.ReadValue();
                else if (g.dpad.ReadValue().sqrMagnitude > 0.01f) f.Move = g.dpad.ReadValue();
                f.Aim = g.rightStick.ReadValue(); f.Look += f.Aim * stickLookSpeed * Time.unscaledDeltaTime;
                f.Jump |= g.buttonSouth.wasPressedThisFrame; f.JumpHeld |= g.buttonSouth.isPressed;
                f.Sprint |= g.leftStickButton.isPressed; f.Crouch |= g.buttonEast.isPressed;
                f.Brake |= g.buttonWest.isPressed; f.Rotate |= f.Aim.sqrMagnitude > 0.02f;
                f.Lift += g.rightTrigger.ReadValue() - g.leftTrigger.ReadValue();
                f.Roll += (g.rightShoulder.isPressed ? 1 : 0) - (g.leftShoulder.isPressed ? 1 : 0);
                f.ToggleCursor |= g.startButton.wasPressedThisFrame;
            }
            if (touch && Touchscreen.current != null)
            {
                bool moveAlive = false, lookAlive = false;
                int touchCount = 0; Vector2 first = Vector2.zero, second = Vector2.zero;
                foreach (var t in Touchscreen.current.touches)
                {
                    if (!t.press.isPressed) continue;
                    int id = t.touchId.ReadValue(); Vector2 p = t.position.ReadValue();
                    bool fresh = t.press.wasPressedThisFrame;
                    if (touchCount == 0) first = p; else if (touchCount == 1) second = p;
                    touchCount++;
                    if (touchPanOnly) { if (touchCount == 1) { f.Look = t.delta.ReadValue() * touchSensitivity; f.Pan = true; } continue; }
                    if (fresh)
                    {
                        f.Pointer = p; f.Click = true;
                        if (p.y > Screen.height * .77f && p.x > Screen.width * .72f) { f.Jump = true; }
                        else if (!touchTapOnly && p.x < Screen.width * .5f && moveFinger == -1) { moveFinger = id; moveStart = p; }
                        else if (!touchTapOnly && lookFinger == -1) lookFinger = id;
                    }
                    if (p.y > Screen.height * .77f && p.x > Screen.width * .72f && id != moveFinger && id != lookFinger) { f.JumpHeld = true; f.Brake = true; }
                    if (id == moveFinger) { moveAlive = true; f.Move = Vector2.ClampMagnitude((p - moveStart) / Mathf.Max(1, touchStickRadius * Screen.height / 720f), 1); }
                    if (id == lookFinger) { lookAlive = true; f.Look += t.delta.ReadValue() * touchSensitivity; f.Rotate = true; f.Pan = true; }
                }
                if (touchPanOnly && touchCount == 2) { float pinch = Vector2.Distance(first, second); if (lastPinch > 0) f.Zoom += (pinch - lastPinch) / 80f; lastPinch = pinch; f.Pan = false; } else lastPinch = 0;
                if (!moveAlive) moveFinger = -1;
                if (!lookAlive) lookFinger = -1;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (keyboardMouse)
            {
                f.Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                f.Look = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * mouseSensitivity * 10;
                f.Pointer = Input.mousePosition; f.Zoom = Input.mouseScrollDelta.y; f.Rotate = Input.GetMouseButton(1); f.Pan = Input.GetMouseButton(2); f.Click = Input.GetMouseButtonDown(0);
                f.Jump = Input.GetKeyDown(KeyCode.Space); f.JumpHeld = Input.GetKey(KeyCode.Space); f.Brake = f.JumpHeld;
                f.Sprint = Input.GetKey(KeyCode.LeftShift); f.Crouch = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
                f.Lift = (Input.GetKey(KeyCode.E) ? 1 : 0) - (Input.GetKey(KeyCode.Q) ? 1 : 0); f.Roll = f.Lift; f.ToggleCursor = Input.GetKeyDown(KeyCode.Escape);
            }
#endif
            f.Move = Vector2.ClampMagnitude(f.Move, 1); return cached = f;
        }
        private void OnDisable() { frame = -1; moveFinger = lookFinger = -1; }
        private void OnGUI()
        {
            if (touchTapOnly || touchPanOnly || !touch || !drawTouchControls || (!Application.isMobilePlatform && !forceTouchOverlay)) return;
            float w = Screen.width, h = Screen.height;
            GUI.Box(new Rect(w * .03f, h * .65f, w * .28f, h * .27f), "Move / steer");
            GUI.Box(new Rect(w * .69f, h * .65f, w * .28f, h * .27f), "Drag to look");
            GUI.Box(new Rect(w * .76f, h * .04f, w * .21f, h * .16f), "Jump / brake");
        }
    }
}
