using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AeroRampage.Input;

/// <summary>Menu and game commands. Each is true only in the frame its button goes down.</summary>
public sealed class MenuInput
{
    // Left empty until the first Update: the mouse cannot be read before the window exists.
    private KeyboardState _keys, _oldKeys;
    private GamePadState _pad, _oldPad;
    private MouseState _mouse, _oldMouse;

    public void Update()
    {
        (_oldKeys, _oldPad, _oldMouse) = (_keys, _pad, _mouse);
        _keys = Keyboard.GetState();
        _pad = GamePad.GetState(PlayerIndex.One);
        _mouse = Mouse.GetState();
    }

    public bool Left => Key(Keys.Left) || Key(Keys.A) || Pad(Buttons.DPadLeft) || Pad(Buttons.LeftThumbstickLeft);
    public bool Right => Key(Keys.Right) || Key(Keys.D) || Pad(Buttons.DPadRight) || Pad(Buttons.LeftThumbstickRight);
    public bool Up => Key(Keys.Up) || Key(Keys.W) || Pad(Buttons.DPadUp) || Pad(Buttons.LeftThumbstickUp);
    public bool Down => Key(Keys.Down) || Key(Keys.S) || Pad(Buttons.DPadDown) || Pad(Buttons.LeftThumbstickDown);
    public bool Confirm => Key(Keys.Enter) || Key(Keys.Space) || Pad(Buttons.A) || Pad(Buttons.Start);
    public bool Back => Key(Keys.Escape) || Pad(Buttons.Back);
    public bool Pause => Back || Key(Keys.P) || Pad(Buttons.Start);

    /// <summary>Starts again after a run; not the fire button, which may still be held.</summary>
    public bool Restart => Key(Keys.Enter) || Pad(Buttons.Start);

    /// <summary>Where the mouse was just clicked, in window pixels.</summary>
    public Point? Click =>
        _mouse.LeftButton == ButtonState.Pressed && _oldMouse.LeftButton == ButtonState.Released
            ? _mouse.Position
            : null;

    private bool Key(Keys key) => _keys.IsKeyDown(key) && _oldKeys.IsKeyUp(key);

    private bool Pad(Buttons button) => _pad.IsButtonDown(button) && _oldPad.IsButtonUp(button);
}
