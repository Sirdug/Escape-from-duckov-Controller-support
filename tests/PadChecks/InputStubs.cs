// Minimal input-system doubles for exercising the real Pad binding logic outside Unity.
using System;
using System.Collections.Generic;
using UnityEngine.InputSystem.Controls;

namespace UnityEngine
{
    internal static class Time { public static float unscaledTime; }

    internal struct Vector2
    {
        public float x, y;
        public static Vector2 zero => new Vector2();
        public float sqrMagnitude => x * x + y * y;
        public float magnitude => (float)Math.Sqrt(sqrMagnitude);
        public static Vector2 operator /(Vector2 v, float n) => new Vector2 { x = v.x / n, y = v.y / n };
        public static Vector2 operator *(Vector2 v, float n) => new Vector2 { x = v.x * n, y = v.y * n };
    }
}

namespace UnityEngine.InputSystem.Controls
{
    internal class ButtonControl
    {
        public object device;
        public bool isPressed, wasPressedThisFrame, wasReleasedThisFrame;
        public float ReadValue() => isPressed ? 1f : 0f;
        public void Press() { if (!isPressed) wasPressedThisFrame = true; isPressed = true; }
        public void Release() { if (isPressed) wasReleasedThisFrame = true; isPressed = false; }
        public void NextFrame() { wasPressedThisFrame = false; wasReleasedThisFrame = false; }
    }

    internal sealed class StickControl
    {
        public UnityEngine.Vector2 ReadUnprocessedValue() => UnityEngine.Vector2.zero;
    }

    internal sealed class DpadControl
    {
        public ButtonControl up = new ButtonControl(), down = new ButtonControl();
        public ButtonControl left = new ButtonControl(), right = new ButtonControl();
    }
}

namespace UnityEngine.InputSystem
{
    internal sealed class Keyboard
    {
        public static Keyboard current;
        public ButtonControl f7Key = new ButtonControl(), f8Key = new ButtonControl();
        public ButtonControl f9Key = new ButtonControl(), f10Key = new ButtonControl();
        public ButtonControl homeKey = new ButtonControl(), endKey = new ButtonControl();
        public IEnumerable<ButtonControl> All => new[] { f7Key, f8Key, f9Key, f10Key, homeKey, endKey };
    }

    internal sealed class Gamepad
    {
        public static readonly List<Gamepad> all = new List<Gamepad>();
        public bool added = true, enabled = true, wasUpdatedThisFrame = false;
        public double lastUpdateTime = 1;
        public ButtonControl buttonSouth = new ButtonControl(), buttonEast = new ButtonControl();
        public ButtonControl buttonWest = new ButtonControl(), buttonNorth = new ButtonControl();
        public ButtonControl leftShoulder = new ButtonControl(), rightShoulder = new ButtonControl();
        public ButtonControl leftTrigger = new ButtonControl(), rightTrigger = new ButtonControl();
        public ButtonControl leftStickButton = new ButtonControl(), rightStickButton = new ButtonControl();
        public ButtonControl startButton = new ButtonControl(), selectButton = new ButtonControl();
        public StickControl leftStick = new StickControl(), rightStick = new StickControl();
        public DpadControl dpad = new DpadControl();
        private readonly Dictionary<string, ButtonControl> _controls;
        public IEnumerable<ButtonControl> allControls => _controls.Values;

        public Gamepad()
        {
            _controls = new Dictionary<string, ButtonControl>(StringComparer.OrdinalIgnoreCase)
            {
                ["buttonSouth"] = buttonSouth, ["buttonEast"] = buttonEast,
                ["buttonWest"] = buttonWest, ["buttonNorth"] = buttonNorth,
                ["leftShoulder"] = leftShoulder, ["rightShoulder"] = rightShoulder,
                ["leftTrigger"] = leftTrigger, ["rightTrigger"] = rightTrigger,
                ["leftStickPress"] = leftStickButton, ["rightStickPress"] = rightStickButton,
                ["start"] = startButton, ["select"] = selectButton,
                ["dpad/up"] = dpad.up, ["dpad/down"] = dpad.down,
                ["dpad/left"] = dpad.left, ["dpad/right"] = dpad.right,
            };
            foreach (var control in _controls.Values) control.device = this;
        }

        public T TryGetChildControl<T>(string name) where T : ButtonControl
            => _controls.TryGetValue(name, out var control) ? control as T : null;
        public void SetMotorSpeeds(float low, float high) { }
    }
}

namespace DuckovPad
{
    internal static class ControllerDevice
    {
        public static int PointerMode;
        public static void Invalidate() { }
        public static void Poll(UnityEngine.InputSystem.Gamepad gamepad) { }
    }

    internal static class Log { public static void Warn(string message) { } }

    internal sealed class PadConfig
    {
        public AimSettings Aim = new AimSettings();
        public Bindings Buttons = new Bindings();
        public sealed class AimSettings { public int MixedPointer = 0; }
        public sealed class Bindings
        {
            public string Modifier = "LB", Simple = "A", Chord = "PL+A";
            public string UiSimple = "PR", UiChord = "PL+PR";
        }
    }
}
