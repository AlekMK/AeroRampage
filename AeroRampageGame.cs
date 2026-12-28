using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

public class AeroRampageGame : Game
{
    // The game always draws at this size; the result is scaled to the window.
    private const int VirtualWidth = 480;
    private const int VirtualHeight = 270;
    private const int ShipWidth = 24;
    private const int ShipHeight = 12;
    private const float ShipSpeed = 180f; // virtual pixels per second

    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private RenderTarget2D _screen = null!;
    private Texture2D _pixel = null!;
    private Vector2 _ship = new(40, (VirtualHeight - ShipHeight) / 2f);

    public AeroRampageGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = VirtualWidth * 3,
            PreferredBackBufferHeight = VirtualHeight * 3
        };
        Window.AllowUserResizing = true;
        Window.Title = "Aero Rampage";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screen = new RenderTarget2D(GraphicsDevice, VirtualWidth, VirtualHeight);
        // A single white pixel, stretched and tinted to draw placeholder shapes.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (PlayerInput.Quit()) Exit();

        var seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _ship += PlayerInput.Move() * ShipSpeed * seconds;
        _ship.X = MathHelper.Clamp(_ship.X, 0, VirtualWidth - ShipWidth);
        _ship.Y = MathHelper.Clamp(_ship.Y, 0, VirtualHeight - ShipHeight);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_screen);
        GraphicsDevice.Clear(new Color(12, 16, 40));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        var x = (int)_ship.X;
        var y = (int)_ship.Y;
        _spriteBatch.Draw(_pixel, new Rectangle(x, y + 3, ShipWidth - 6, 6), Color.LightGray);
        _spriteBatch.Draw(_pixel, new Rectangle(x + 4, y, 8, ShipHeight), Color.SteelBlue);
        _spriteBatch.Draw(_pixel, new Rectangle(x + ShipWidth - 6, y + 5, 6, 2), Color.Orange);
        _spriteBatch.End();

        // Scale to the window, keeping the aspect ratio (black bars if needed).
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        var view = GraphicsDevice.PresentationParameters;
        var scale = Math.Min(
            view.BackBufferWidth / (float)VirtualWidth,
            view.BackBufferHeight / (float)VirtualHeight);
        var width = (int)(VirtualWidth * scale);
        var height = (int)(VirtualHeight * scale);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_screen, new Rectangle(
            (view.BackBufferWidth - width) / 2,
            (view.BackBufferHeight - height) / 2,
            width, height), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
