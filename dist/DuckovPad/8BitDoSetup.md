# 8BitDo Ultimate 2 Wireless rear paddles

DuckovPad can bind the left and right rear paddles independently as **PL** and
**PR**. This uses Steam Input to pass the paddles to the mod; it does not read
the controller's proprietary buttons directly.

## Connect the controller

1. Update the controller firmware with 8BitDo Ultimate Software V2. 8BitDo lists
   firmware v1.05 for Steam Input support on the Ultimate 2 Wireless.
2. Connect the controller to the computer using Bluetooth (BT mode), and check
   that Steam recognizes it as an 8BitDo Ultimate 2 Wireless. 8BitDo recommends
   D-input/Bluetooth for Steam's full button support. The usual XInput mode may
   expose the paddles only as copies of other buttons.
3. In Steam, open **Escape from Duckov → Properties → Controller** and enable
   Steam Input. Open the game's **Controller Layout → Edit Layout**. Start with
   a gamepad layout so the sticks, triggers, and ordinary buttons remain gamepad
   inputs.

If the extra buttons do not appear in Steam, check the firmware and connection
mode first. This guide is for the **Ultimate 2 Wireless**; other Ultimate 2
models and connection modes may expose different buttons.

You can also try D-input over the 2.4 GHz receiver. With updated controller and
receiver firmware, set the switch to 2.4G, turn the controller off outside the
dock, then hold **B** while pressing **Home** to turn it on. Check in Steam that
the rear buttons appear separately. Some firmware or Steam versions may behave
differently; use Bluetooth if the receiver does not expose the buttons. The
controller may return to XInput after a power cycle.

## Assign the paddles

In Steam's layout editor, find the two rear paddles under **Buttons** or
**Back Grips** and set their keyboard outputs as follows:

| Rear paddle | Steam Input keyboard output | DuckovPad binding |
| --- | --- | --- |
| Left (PL) | Home | PL |
| Right (PR) | End | PR |

Remove any other commands on each paddle, and use a normal press rather than a
toggle or turbo. The assignments apply to this game's Steam layout. Save the
layout, launch the game through Steam, and enable DuckovPad in **Options → Mods**.

In **Options → Controller**, open a button-mapping section, select an action,
and press PL or PR. You can also hold a paddle and press another button to bind a
chord, for example `PL+A`. The **Extra button actions** section can add a second
Sprint, Reload, Interact, or Lock-on binding while keeping the normal button.
For other actions, rebinding the action replaces its previous button. Menu and
gameplay mappings can be configured separately.

Home and End are reserved for these paddle inputs while a gamepad is connected,
so pressing those keys on a physical keyboard can also trigger paddle bindings.
The four Steam Deck inputs still use F7–F10. The Steam Input keyboard outputs
are shared with the keyboard, so they cannot distinguish multiple controllers.

If pressing a paddle is captured as a face button instead of PL/PR, check that
Steam sees the paddles separately, that the layout sends only Home/End, and that
the controller is not applying a duplicate onboard button mapping. Steam may
present its virtual controller to DuckovPad as an Xbox controller; that name
alone does not prevent the paddle mappings from working.

Physical controller and in-game verification are still needed. Test each paddle
alone and in a chord, including in menus, after connecting and reconnecting.

References: [8BitDo Steam compatibility](https://www.8bitdo.com/steam/),
[8BitDo Ultimate 2 Wireless manual](https://download.8bitdo.com/Manual/Controller/Ultimate/Ultimate-2-Wireless-Controller.pdf),
[Steam Input legacy bindings](https://partner.steamgames.com/doc/features/steam_controller/legacy_mode),
[Steam controller discussion](https://steamcommunity.com/groups/SteamClientBeta/discussions/3/591764731433410123/?ctp=22).
