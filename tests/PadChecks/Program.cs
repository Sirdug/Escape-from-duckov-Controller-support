using System;
using DuckovPad;
using UnityEngine;
using UnityEngine.InputSystem;

internal static class Program
{
    private static int _checks;
    private static Keyboard _keyboard;
    private static Gamepad _gamepad;

    private static void Check(bool result, string name)
    {
        if (!result) throw new Exception(name);
        _checks++;
    }

    private static void NextFrame()
    {
        foreach (var button in _keyboard.All) button.NextFrame();
        foreach (var button in _gamepad.allControls) button.NextFrame();
        Time.unscaledTime += 1f;
    }

    private static void Main()
    {
        _keyboard = Keyboard.current = new Keyboard();
        _gamepad = new Gamepad();
        Pad.Configure(new PadConfig());
        _keyboard.homeKey.Press();
        Check(!Pad.ExtraButtonDown() && Pad.CapturePress() == null, "No paddle input without a gamepad");
        _keyboard.homeKey.Release();
        NextFrame();
        Gamepad.all.Add(_gamepad);
        Pad.Poll();

        _keyboard.homeKey.Press();
        Pad.Poll();
        Check(Pad.CapturePress() == "PL", "Capture the left paddle");
        Check(Pad.Down("PL") && Pad.Held("PL") && !Pad.Held("PR"), "PL is independent of PR");
        Check(Pad.ExtraButtonDown() && Pad.AnyButtonDown(), "Paddles count as controller activity");
        Check(Pad.LastActivityTime == Time.unscaledTime, "Paddle input keeps controller focus");
        Check(Pad.FriendlyName(Pad.CanonicalName("pl")) == "PL", "PL alias is case insensitive");

        NextFrame();
        _keyboard.homeKey.Release();
        Check(Pad.Up("PL") && !Pad.Held("PL"), "PL release edge");
        _keyboard.endKey.Press();
        Check(Pad.CapturePress() == "PR" && Pad.Down("PR"), "Capture the right paddle");
        Check(!Pad.Down("L4") && !Pad.Down("R4"), "8BitDo paddles do not trigger Deck bindings");

        NextFrame();
        _keyboard.endKey.Release();
        _keyboard.homeKey.Press();
        NextFrame();
        _gamepad.buttonSouth.Press();
        Check(Pad.CapturePress() == "PL+A", "A held paddle is captured as a chord modifier");
        Check(Pad.Down("PL+A") && !Pad.Down("A"), "More specific paddle chord wins");

        NextFrame();
        _keyboard.homeKey.Release();
        _gamepad.buttonSouth.Release();
        _gamepad.leftShoulder.Press();
        NextFrame();
        _keyboard.homeKey.Press();
        Check(Pad.CapturePress() == "LB+PL" && Pad.Down("LB+PL"), "Paddle can trigger a chord");

        Pad.SetMenuContext(true);
        Check(!Pad.Held("PL"), "A held paddle is suppressed on menu transition");
        NextFrame();
        _keyboard.homeKey.Release();
        _gamepad.leftShoulder.Release();
        Pad.Poll();
        NextFrame();
        _keyboard.homeKey.Press();
        Check(Pad.Held("PL"), "A released paddle works after a menu transition");

        NextFrame();
        _keyboard.endKey.Press();
        Check(Pad.CapturePress() == "PL+PR", "Paddles can form a chord together");
        Check(Pad.Down("PL+PR") && !Pad.Down("PR"), "Paddle chord wins in menu context");

        NextFrame();
        _keyboard.homeKey.Release();
        _keyboard.endKey.Release();
        _keyboard.f7Key.Press();
        NextFrame();
        _keyboard.endKey.Press();
        Check(Pad.CapturePress() == "L4+PR", "Deck inputs still work and can modify chords");
        Check(Pad.Held("L4") && Pad.Down("PR"), "Deck and 8BitDo channels remain separate");

        Gamepad.all.Clear();
        _gamepad.added = false;
        Pad.Poll();
        Check(!Pad.Held("PL") && !Pad.ExtraButtonDown(), "Disconnected gamepad disables paddle input");
        Console.WriteLine("Passed " + _checks + " paddle and binding checks.");
    }
}
