using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>Scrolling background. Faster, brighter stars look closer (parallax).</summary>
public class Starfield
{
    private readonly (Vector2 Position, float Speed)[] _stars = new (Vector2, float)[90];
    private readonly int _width;
    private readonly int _height;

    public Starfield(int width, int height)
    {
        _width = width;
        _height = height;
        for (var i = 0; i < _stars.Length; i++)
        {
            var position = new Vector2(Random.Shared.Next(width), Random.Shared.Next(height));
            var speed = 25f * (1 + i % 3); // three layers
            _stars[i] = (position, speed);
        }
    }

    public void Update(float seconds)
    {
        for (var i = 0; i < _stars.Length; i++)
        {
            _stars[i].Position.X -= _stars[i].Speed * seconds;
            if (_stars[i].Position.X < 0)
            {
                _stars[i].Position.X += _width;
                _stars[i].Position.Y = Random.Shared.Next(_height);
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (var (position, speed) in _stars)
        {
            var color = Color.White * (speed / 90f);
            spriteBatch.Draw(pixel, new Rectangle((int)position.X, (int)position.Y, 1, 1), color);
        }
    }
}
