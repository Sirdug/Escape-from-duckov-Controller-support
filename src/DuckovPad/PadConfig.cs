using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace DuckovPad
{
    /// <summary>
    /// User-editable configuration, loaded from Settings.json next to the mod DLL.
    /// Every field has a working default, so a missing or partial file is fine.
    /// </summary>
    public class PadConfig
    {
        public bool Enabled = true;

        /// <summary>Keyboard key that toggles gamepad control on/off at runtime.</summary>
        public string ToggleKey = "F5";

        public AimSettings Aim = new AimSettings();
        public AimAssistSettings AimAssist = new AimAssistSettings();
        public AimSnapSettings AimSnap = new AimSnapSettings();
        public MoveSettings Move = new MoveSettings();
        public CursorSettings Cursor = new CursorSettings();
        public UiSnapSettings UiSnap = new UiSnapSettings();
        public HintSettings Hints = new HintSettings();
        public RumbleSettings Rumble = new RumbleSettings();
        public DebugSettings Debug = new DebugSettings();
        public Bindings Buttons = new Bindings();

        public class AimSettings
        {
            /// <summary>"easy" (and legacy "absolute") = screen-aligned directional aim.
            /// "classic" = world-basis twin-stick; "relative" = free cursor.</summary>
            public string Mode = "easy";

            /// <summary>Stick values below this are ignored.</summary>
            public float Deadzone = 0.13f;

            /// <summary>Stick values above this count as full deflection.</summary>
            public float OuterDeadzone = 0.92f;

            /// <summary>Response curve exponent applied to stick magnitude. 1 = linear, higher = finer near centre.</summary>
            public float ResponseCurve = 1.35f;

            /// <summary>How quickly the crosshair settles onto the stick direction, in units/sec.</summary>
            public float TurnResponse = 26f;

            /// <summary>
            /// Ceiling on sweep speed, in degrees/sec. Caps the opening of every turn so a
            /// flick takes a predictable amount of time instead of arriving instantly.
            /// </summary>
            public float MaxTurnSpeed = 1000f;

            /// <summary>
            /// How much a partial stick deflection slows the turn, 0..1. 0 keeps every
            /// deflection at full speed; higher gives more fine control near the centre.
            /// </summary>
            public float PrecisionRange = 0.72f;

            /// <summary>Turn-rate multiplier while aiming down sights.</summary>
            public float AdsPrecision = 0.6f;

            /// <summary>
            /// Reticle distance from the duck, as a fraction of the largest circle that fits
            /// on screen. Constant in every direction — that is what keeps the crosshair
            /// moving at one speed no matter which way it is pointing.
            /// </summary>
            public float Reach = 0.82f;

            /// <summary>Reach multiplier while aiming down sights.</summary>
            public float AdsReachMultiplier = 1.15f;

            /// <summary>
            /// Let the weapon's recoil kick build up and recover. Off pins the crosshair
            /// exactly where the stick puts it, which is steadier but not how the game plays
            /// for a mouse.
            /// </summary>
            public bool PreserveRecoil = true;

            public float PointerSensitivity = 1f;

            /// <summary>0: automatic for Steam Deck / Steam Controller; 1: on; 2: off.</summary>
            public int MixedPointer = 0;

            /// <summary>Degrees/second for "relative" mode. Still scales with the game's
            /// own mouse sensitivity (we hand the delta to the vanilla mouse path),
            /// so this is a base that feels right at default mouse settings.</summary>
            public float RelativeSensitivity = 480f;

            /// <summary>Extra sensitivity multiplier while ADS in relative mode.</summary>
            public float RelativeAdsMultiplier = 0.55f;
        }

        public class AimAssistSettings
        {
            public bool Enabled = true;

            /// <summary>Master scale over both halves of assist. 0 = no help at all.</summary>
            public float Strength = 0.75f;

            /// <summary>
            /// How much the turn rate is damped while the crosshair is near a target, 0..1.
            /// This is the half that does not move the aim for you — it just makes an enemy
            /// easier to stop on — so it can be run high without feeling automatic.
            /// </summary>
            public float Friction = 0.6f;

            /// <summary>Peak pull toward the target at the centre of the wedge, in degrees/sec.
            /// Heavy enough to feel like the cursor floats onto an enemy, but a deliberate
            /// flick still overpowers it (see FlickDegreesPerSecond).</summary>
            public float MagnetDegreesPerSecond = 130f;

            /// <summary>
            /// Hard ceiling on how far the pull may ever bend aim away from the stick.
            /// Large enough to track a strafing enemy, small enough that the stick
            /// always wins when you deliberately push away.
            /// </summary>
            public float MaxPullDegrees = 24f;

            /// <summary>Only assist targets within this screen angle of the crosshair.</summary>
            public float MaxAngleDegrees = 20f;

            /// <summary>Only assist targets within this world distance of the duck.</summary>
            public float MaxDistance = 34f;

            /// <summary>Skip targets with a wall between them and the duck.</summary>
            public bool RequireLineOfSight = true;

            /// <summary>Extra degrees of tolerance for the target already being tracked,
            /// so aim doesn't flick between enemies standing near each other.</summary>
            public float StickinessDegrees = 8f;

            /// <summary>Only assist while the trigger or ADS is held.</summary>
            public bool OnlyWhileFiringOrAds = false;

            /// <summary>Sweep faster than this, in degrees/sec, and the pull steps aside so a
            /// deliberate flick past an enemy never drags.</summary>
            public float FlickDegreesPerSecond = 420f;

            /// <summary>How fast the accumulated pull unwinds once no target is in the wedge.</summary>
            public float ReleaseDegreesPerSecond = 110f;

            /// <summary>How strongly the crosshair settles onto the target's own screen
            /// distance, 0..1, so the help is visible. 0 keeps the reach perfectly constant.</summary>
            public float DepthPull = 0.55f;
        }

        public class AimSnapSettings
        {
            /// <summary>Hard lock-on: aim tracks a chosen enemy until you break it.</summary>
            public bool Enabled = true;

            /// <summary>How hard the lock pins the cursor/aim marker to the target, 0..1.
            /// 1 is a full pin (stick only leads slightly); lower loosens toward assist-like help.</summary>
            public float Strength = 1f;

            /// <summary>"toggle" = press to lock, press again to release. "hold" = hold the button.</summary>
            public string Mode = "toggle";

            /// <summary>Wider than aim assist — this is a deliberate action.</summary>
            public float MaxAngleDegrees = 70f;
            public float MaxDistance = 40f;
            public bool RequireLineOfSight = true;

            /// <summary>Instantly snap onto the best target the moment you pull the trigger.</summary>
            public bool SnapOnFire = false;

            /// <summary>Snap onto the best target the moment you aim (ADS), and release
            /// when you stop aiming. Same convenience as snap-on-fire, for the aim button.</summary>
            public bool SnapOnAim = true;

            /// <summary>Break the lock by pushing the right stick hard away from the target.</summary>
            public bool BreakOnStickInput = true;

            /// <summary>Angle between stick direction and the locked target that breaks the lock.</summary>
            public float BreakAngleDegrees = 75f;

            /// <summary>Flicking past the break angle picks the next enemy that way instead of
            /// simply dropping the lock.</summary>
            public bool SwitchTargetOnFlick = true;

            /// <summary>Seconds for the crosshair to travel onto a freshly locked target.
            /// 0 snaps, which is what made lock-on feel cheap.</summary>
            public float EngageTime = 0.1f;

            /// <summary>Seconds for the crosshair to hand control back when the lock ends.</summary>
            public float ReleaseTime = 0.2f;

            /// <summary>How far the stick may slide the crosshair around a locked target, in
            /// degrees, so moving enemies can still be led. Kept small so the lock still
            /// reads as pinned while allowing deliberate lead.</summary>
            public float LeadDegrees = 8f;

            /// <summary>Draw a marker over the locked target.</summary>
            public bool ShowMarker = true;

            /// <summary>Outline the locked enemy, using the outline pipeline the game already
            /// runs for the cover you are standing behind.</summary>
            public bool ShowOutline = true;

            /// <summary>Outline colour, as an HTML string. Anything unparseable falls back to white.</summary>
            public string OutlineColor = "#FFFFFF";

            /// <summary>Outline thickness, 0..1, relative to the game's own outline width.</summary>
            public float OutlineWidth = 1f;
        }

        public class UiSnapSettings
        {
            public bool StickNavigation = true;
            public bool HideCursor = true;

            /// <summary>Stick deflection below this is treated as drift in menus and ignored.
            /// Higher = more drift protection, but tiny intentional pushes are ignored too.</summary>
            public float MenuDeadzone = 0.28f;

            /// <summary>When true, the sticks never move the menu cursor or selection;
            /// D-pad only. Hard fallback for badly drifting sticks.</summary>
            public bool DpadOnly = false;

            /// <summary>D-pad jumps the cursor between buttons, slots and inventory items.</summary>
            public bool DirectionalSnap = true;

            /// <summary>The free cursor is gently pulled toward the nearest interactive element.</summary>
            public bool Magnetism = true;

            /// <summary>0 = no pull, 1 = the cursor sticks hard to element centres.</summary>
            public float MagnetStrength = 0.35f;

            /// <summary>Only elements whose centre is within this many pixels attract the cursor (1080p reference).</summary>
            public float MagnetRadius = 46f;

            /// <summary>Highlight the element the cursor is currently over.</summary>
            public bool HighlightTarget = true;

            /// <summary>Widen the directional search cone; higher accepts more off-axis targets.</summary>
            public float SnapConeDegrees = 65f;

            /// <summary>How often the list of on-screen elements is rebuilt, in seconds.</summary>
            public float RescanInterval = 0.25f;

            /// <summary>When a loot/inventory view opens, automatically focus its first
            /// item (loot side for crates/bodies, player side for stash and solo inventory).</summary>
            public bool AutoSelectFirst = true;
        }

        public class HintSettings
        {
            /// <summary>Show a contextual button-prompt bar along the bottom of the screen.</summary>
            public bool Enabled = true;

            /// <summary>Scale of the hint bar and its glyphs.</summary>
            public float Scale = 1f;

            /// <summary>Distance from the bottom of the screen, in pixels.</summary>
            public float BottomMargin = 28f;

            /// <summary>Use PlayStation letters (Cross/Circle) instead of Xbox (A/B) on the glyphs.</summary>
            public bool PlayStationLabels = false;
        }

        public class DebugSettings
        {
            /// <summary>On-screen readout of gamepad state, aim assist targets and lock-on.</summary>
            public bool ShowOverlay = false;
        }

        public class MoveSettings
        {
            public float Deadzone = 0.18f;
            public float OuterDeadzone = 0.95f;
            public float ResponseCurve = 1.0f;

            /// <summary>Push the stick past this to sprint without holding the sprint button.</summary>
            public bool AutoRunAtFullStick = true;
            public float AutoRunThreshold = 0.92f;
        }

        public class CursorSettings
        {
            /// <summary>Virtual cursor speed in pixels/sec at full deflection (1080p reference).</summary>
            public float Speed = 1500f;

            /// <summary>Exponent on stick magnitude; higher = more precision near centre.</summary>
            public float ResponseCurve = 2.0f;

            public float Deadzone = 0.18f;

            /// <summary>Multiplier while the precision modifier button is held.</summary>
            public float PrecisionMultiplier = 0.35f;

            /// <summary>Scroll wheel notches per second at full right-stick deflection.</summary>
            public float ScrollSpeed = 12f;

            /// <summary>Raw scroll units the Input System reports per wheel notch.
            /// 120 matches Windows/Linux desktop builds; lower this if menus scroll too fast.</summary>
            public float ScrollUnitsPerNotch = 120f;

            /// <summary>Scale cursor speed with screen height so it feels the same at any resolution.</summary>
            public bool ScaleWithResolution = true;
        }

        public class RumbleSettings
        {
            public bool Enabled = true;

            /// <summary>Global multiplier for all rumble. 0 disables.</summary>
            public float Scale = 1.0f;

            public float ShootLow = 0.16f;
            public float ShootHigh = 0.32f;
            public float ShootDuration = 0.07f;

            public float HurtLow = 0.55f;
            public float HurtHigh = 0.45f;
            public float HurtDuration = 0.22f;
        }

        /// <summary>
        /// Button names use Unity Input System gamepad control names, with friendly aliases:
        /// A/B/X/Y, LB/RB, LT/RT, L3/R3, Start/Select, DpadUp/DpadDown/DpadLeft/DpadRight,
        /// Steam Deck L4/R4/L5/R5, and 8BitDo Ultimate 2 PL/PR through Steam Input.
        /// Prefix with "Mod+" (e.g. "LB+DpadUp") to require the modifier button.
        /// Leave empty to unbind.
        /// </summary>
        public class Bindings
        {
            public string DeckSprint = "L4";
            public string DeckReload = "R4";
            public string DeckInteract = "L5";
            public string DeckLockOn = "R5";
            /// <summary>Held to reach the alternate layer (quick items, page nav, pause).</summary>
            public string Modifier = "LB";

            // --- Gameplay ---
            public string Fire = "RT";
            public string Ads = "LT";
            public string Sprint = "L3";
            public string Dash = "B";
            public string Reload = "X";
            public string Interact = "A";
            public string PutAway = "LB+A";
            /// <summary>Walks the three weapon slots: primary, secondary, melee.</summary>
            public string SwitchWeapon = "Y";
            /// <summary>Jumps straight to melee without walking through the other two.</summary>
            public string MeleeWeapon = "LB+Y";
            public string CharacterSkill = "RB";
            /// <summary>Lock aim onto an enemy.</summary>
            public string LockOn = "R3";
            public string NightVision = "LB+L3";
            public string ToggleView = "LB+R3";
            public string Quack = "LB+B";
            public string StopAction = "LB+X";

            /// <summary>Opens DuckovPad's own settings overlay. Works anywhere, including menus.</summary>
            public string PadMenu = "LB+RB+Start";

            public string Inventory = "Start";
            public string Map = "Select";
            public string PauseMenu = "LB+Start";
            public string QuestLog = "LB+Select";

            // Scroll-equivalent: cycles weapons, or ammo/interaction target
            // depending on the game's own scroll-wheel behaviour setting.
            public string CycleNext = "DpadUp";
            public string CyclePrevious = "DpadDown";
            // Walks the quick-use bar, slots 3..8, firing each slot it lands on.
            public string ShortcutPrevious = "DpadLeft";
            public string ShortcutNext = "DpadRight";

            // Direct quick-use item slots 3..6, reached with the modifier held.
            // Slots 7 and 8 have no direct chord: the D-pad walk reaches them.
            public string QuickItem3 = "LB+DpadUp";
            public string QuickItem4 = "LB+DpadRight";
            public string QuickItem5 = "LB+DpadDown";
            public string QuickItem6 = "LB+DpadLeft";

            // --- Menus / inventory ---
            public string UiClick = "A";
            public string UiContext = "X";
            public string UiBack = "B";
            public string UiQuickMove = "Y";
            public string UiLockSort = "L3";
            public string UiDrop = "";
            /// <summary>Direct use on the focused item. Same rules as the keyboard use key.</summary>
            public string UiUse = "";
            /// <summary>Wishlist mark/unmark on the focused item. Same toggle as the N key.</summary>
            public string UiMark = "";
            public string UiDragModifier = "";
            public string UiPrecision = "L3";
            public string UiStashPrevious = "LT";
            public string UiStashNext = "RT";
            public string UiPageNext = "RB";
            public string UiPagePrevious = "LB";
            public string UiRotate = "LB";
            public string UiClose = "Start";

            // D-pad jumps the cursor between buttons and inventory slots.
            public string UiNavUp = "DpadUp";
            public string UiNavDown = "DpadDown";
            public string UiNavLeft = "DpadLeft";
            public string UiNavRight = "DpadRight";
        }

        // ---------------------------------------------------------------

        public static PadConfig Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    var fresh = new PadConfig();
                    fresh.Save(path);
                    Log.Info("No Settings.json found; wrote defaults to " + path);
                    return fresh;
                }

                var json = File.ReadAllText(path);
                var cfg = JsonConvert.DeserializeObject<PadConfig>(json);
                if (cfg == null)
                {
                    Log.Warn("Settings.json was empty; using defaults.");
                    return new PadConfig();
                }

                cfg.Aim ??= new AimSettings();
                cfg.AimAssist ??= new AimAssistSettings();
                cfg.Move ??= new MoveSettings();
                cfg.Cursor ??= new CursorSettings();
                cfg.Rumble ??= new RumbleSettings();
                cfg.AimSnap ??= new AimSnapSettings();
                cfg.UiSnap ??= new UiSnapSettings();
                cfg.Hints ??= new HintSettings();
                cfg.Debug ??= new DebugSettings();
                cfg.Buttons ??= new Bindings();
                // Upgrade only the old conflicting defaults; retain custom bindings.
                bool upgraded = false;
                if (cfg.Buttons.UiDrop == "Y" && cfg.Buttons.UiQuickMove == "Y")
                {
                    cfg.Buttons.UiDrop = "";
                    upgraded = true;
                }
                if (cfg.Buttons.UiDragModifier == "RB" && cfg.Buttons.UiPageNext == "RB")
                {
                    cfg.Buttons.UiDragModifier = "";
                    upgraded = true;
                }
                // Bring forward old feel defaults without clobbering deliberate user tweaks.
                // Only exact old defaults are moved; anything else is left alone.
                if (Math.Abs(cfg.Aim.RelativeSensitivity - 260f) < 0.01f) { cfg.Aim.RelativeSensitivity = 480f; upgraded = true; }
                if (Math.Abs(cfg.AimAssist.MagnetDegreesPerSecond - 60f) < 0.01f) { cfg.AimAssist.MagnetDegreesPerSecond = 130f; upgraded = true; }
                if (Math.Abs(cfg.AimAssist.MaxPullDegrees - 11f) < 0.01f) { cfg.AimAssist.MaxPullDegrees = 24f; upgraded = true; }
                if (Math.Abs(cfg.AimAssist.DepthPull - 0.4f) < 0.01f) { cfg.AimAssist.DepthPull = 0.55f; upgraded = true; }
                if (Math.Abs(cfg.AimSnap.EngageTime - 0.13f) < 0.001f) { cfg.AimSnap.EngageTime = 0.1f; upgraded = true; }
                if (Math.Abs(cfg.AimSnap.LeadDegrees - 12f) < 0.01f) { cfg.AimSnap.LeadDegrees = 8f; upgraded = true; }
                cfg.Validate();
                if (upgraded) cfg.Save(path);
                return cfg;
            }
            catch (Exception e)
            {
                Log.Error("Failed to read Settings.json, falling back to defaults: " + e.Message);
                return new PadConfig();
            }
        }

        public void Save(string path)
        {
            try
            {
                File.WriteAllText(path, JsonConvert.SerializeObject(this, Formatting.Indented));
            }
            catch (Exception e)
            {
                Log.Error("Failed to write Settings.json: " + e.Message);
            }
        }

        private void Validate()
        {
            Aim.Deadzone = Mathf.Clamp(Aim.Deadzone, 0f, 0.9f);
            Aim.OuterDeadzone = Mathf.Clamp(Aim.OuterDeadzone, Aim.Deadzone + 0.01f, 1f);
            Aim.ResponseCurve = Mathf.Clamp(Aim.ResponseCurve, 0.2f, 5f);
            Aim.TurnResponse = Mathf.Clamp(Aim.TurnResponse, 4f, 90f);
            Aim.MaxTurnSpeed = Mathf.Clamp(Aim.MaxTurnSpeed, 120f, 5000f);
            Aim.PrecisionRange = Mathf.Clamp01(Aim.PrecisionRange);
            Aim.AdsPrecision = Mathf.Clamp(Aim.AdsPrecision, 0.2f, 1f);
            Aim.Reach = Mathf.Clamp(Aim.Reach, 0.2f, 1f);
            Aim.AdsReachMultiplier = Mathf.Clamp(Aim.AdsReachMultiplier, 0.5f, 2f);
            Aim.PointerSensitivity = Mathf.Clamp(Aim.PointerSensitivity, 0.1f, 4f);
            Aim.MixedPointer = Mathf.Clamp(Aim.MixedPointer, 0, 2);
            Aim.RelativeSensitivity = Mathf.Clamp(Aim.RelativeSensitivity, 60f, 1500f);
            Aim.RelativeAdsMultiplier = Mathf.Clamp(Aim.RelativeAdsMultiplier, 0.1f, 1f);

            AimAssist.Strength = Mathf.Clamp01(AimAssist.Strength);
            AimAssist.Friction = Mathf.Clamp01(AimAssist.Friction);
            AimAssist.MagnetDegreesPerSecond = Mathf.Clamp(AimAssist.MagnetDegreesPerSecond, 0f, 360f);
            AimAssist.MaxPullDegrees = Mathf.Clamp(AimAssist.MaxPullDegrees, 0f, 45f);
            AimAssist.StickinessDegrees = Mathf.Clamp(AimAssist.StickinessDegrees, 0f, 45f);
            AimAssist.MaxAngleDegrees = Mathf.Clamp(AimAssist.MaxAngleDegrees, 1f, 90f);
            AimAssist.MaxDistance = Mathf.Max(1f, AimAssist.MaxDistance);
            AimAssist.FlickDegreesPerSecond = Mathf.Max(0f, AimAssist.FlickDegreesPerSecond);
            AimAssist.ReleaseDegreesPerSecond = Mathf.Clamp(AimAssist.ReleaseDegreesPerSecond, 10f, 1000f);
            AimAssist.DepthPull = Mathf.Clamp01(AimAssist.DepthPull);

            AimSnap.Strength = Mathf.Clamp01(AimSnap.Strength);
            AimSnap.MaxAngleDegrees = Mathf.Clamp(AimSnap.MaxAngleDegrees, 5f, 180f);
            AimSnap.MaxDistance = Mathf.Max(1f, AimSnap.MaxDistance);
            AimSnap.BreakAngleDegrees = Mathf.Clamp(AimSnap.BreakAngleDegrees, 15f, 180f);
            AimSnap.EngageTime = Mathf.Clamp(AimSnap.EngageTime, 0f, 1f);
            AimSnap.ReleaseTime = Mathf.Clamp(AimSnap.ReleaseTime, 0f, 1f);
            AimSnap.LeadDegrees = Mathf.Clamp(AimSnap.LeadDegrees, 0f, 60f);
            AimSnap.OutlineWidth = Mathf.Clamp01(AimSnap.OutlineWidth);
            if (string.IsNullOrWhiteSpace(AimSnap.OutlineColor)) AimSnap.OutlineColor = "#FFFFFF";

            UiSnap.MenuDeadzone = Mathf.Clamp(UiSnap.MenuDeadzone, 0.05f, 0.6f);
            UiSnap.MagnetStrength = Mathf.Clamp01(UiSnap.MagnetStrength);
            UiSnap.MagnetRadius = Mathf.Max(0f, UiSnap.MagnetRadius);
            UiSnap.SnapConeDegrees = Mathf.Clamp(UiSnap.SnapConeDegrees, 15f, 89f);
            UiSnap.RescanInterval = Mathf.Clamp(UiSnap.RescanInterval, 0.05f, 2f);

            Hints.Scale = Mathf.Clamp(Hints.Scale, 0.5f, 3f);

            Move.Deadzone = Mathf.Clamp(Move.Deadzone, 0f, 0.9f);
            Move.OuterDeadzone = Mathf.Clamp(Move.OuterDeadzone, Move.Deadzone + 0.01f, 1f);
            Move.ResponseCurve = Mathf.Clamp(Move.ResponseCurve, 0.2f, 5f);

            Cursor.Deadzone = Mathf.Clamp(Cursor.Deadzone, 0f, 0.9f);
            Cursor.ResponseCurve = Mathf.Clamp(Cursor.ResponseCurve, 0.2f, 5f);
            Cursor.Speed = Mathf.Max(50f, Cursor.Speed);

            Rumble.Scale = Mathf.Clamp(Rumble.Scale, 0f, 2f);
        }
    }
}
