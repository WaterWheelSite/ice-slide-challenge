using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace IceSlide.Presentation
{
    /// <summary>Thin pointer/key bridge so the greybox prototype works with either the legacy Input Manager or the Input System package.</summary>
    public static class GreyboxInput
    {
        public static bool Down(out Vector2 pos)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame) { pos = Pointer.current.position.ReadValue(); return true; }
            pos = Vector2.zero; return false;
#else
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) { pos = Input.GetTouch(0).position; return true; }
            if (Input.GetMouseButtonDown(0)) { pos = Input.mousePosition; return true; }
            pos = Vector2.zero; return false;
#endif
        }

        public static bool Held(out Vector2 pos)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Pointer.current != null && Pointer.current.press.isPressed) { pos = Pointer.current.position.ReadValue(); return true; }
            pos = Vector2.zero; return false;
#else
            if (Input.touchCount > 0 && Input.GetTouch(0).phase != TouchPhase.Ended && Input.GetTouch(0).phase != TouchPhase.Canceled) { pos = Input.GetTouch(0).position; return true; }
            if (Input.GetMouseButton(0)) { pos = Input.mousePosition; return true; }
            pos = Vector2.zero; return false;
#endif
        }

        public static bool Up(out Vector2 pos)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Pointer.current != null && Pointer.current.press.wasReleasedThisFrame) { pos = Pointer.current.position.ReadValue(); return true; }
            pos = Vector2.zero; return false;
#else
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended) { pos = Input.GetTouch(0).position; return true; }
            if (Input.GetMouseButtonUp(0)) { pos = Input.mousePosition; return true; }
            pos = Vector2.zero; return false;
#endif
        }

        public static bool KeyDown(string key)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard kb = Keyboard.current;
            if (kb == null) return false;
            if (key == "Z") return kb.zKey.wasPressedThisFrame;
            if (key == "R") return kb.rKey.wasPressedThisFrame;
            if (key == "H") return kb.hKey.wasPressedThisFrame;
            return false;
#else
            if (key == "Z") return Input.GetKeyDown(KeyCode.Z);
            if (key == "R") return Input.GetKeyDown(KeyCode.R);
            if (key == "H") return Input.GetKeyDown(KeyCode.H);
            return false;
#endif
        }
    }
}
