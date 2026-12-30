using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Effects;

/// <summary>Short bursts of fire drawn with code. A fixed pool, so nothing is allocated in play.</summary>
public class Explosions
{
    private const int Capacity = 48;
    private const float Seconds = 0.45f;

    private readonly (Vector2 Position, float Size, float Age)[] _bursts =
        new (Vector2, float, float)[Capacity];
    private int _count;

    public void Add(Vector2 position, float size)
    {
        if (_count < Capacity) _bursts[_count++] = (position, size, 0);
    }

    public void Update(float seconds)
    {
        for (var i = _count - 1; i >= 0; i--)
        {
            _bursts[i].Age += seconds;
            if (_bursts[i].Age >= Seconds) _bursts[i] = _bursts[--_count];
        }
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        for (var i = 0; i < _count; i++)
        {
            var (position, size, age) = _bursts[i];
            var t = age / Seconds;
            var grown = size * (0.4f + 0.6f * t);
            Square(spriteBatch, pixel, position, grown, t * 2f, Color.OrangeRed * (1 - t));
            Square(spriteBatch, pixel, position, grown * 0.55f, -t * 3f, Color.Yellow * (1 - t));
        }
    }

    private static void Square(
        SpriteBatch spriteBatch, Texture2D pixel, Vector2 center, float size, float angle, Color color) =>
        spriteBatch.Draw(pixel, center, null, color, angle, new Vector2(0.5f), size,
            SpriteEffects.None, 0f);
}
