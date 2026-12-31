using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Weapons;

/// <summary>Weapon upgrades that destroyed enemies leave behind.</summary>
public class UpgradePickups
{
    private const int Size = 12;
    private const float Speed = 45f;       // drifts left, slower than enemies
    public const int KillsPerDrop = 24;

    private readonly List<Vector2> _pickups = new();
    private int _kills;

    public int Count => _pickups.Count;

    /// <summary>Call for each enemy shot down; every few kills drops a pickup.</summary>
    public void EnemyDestroyed(Vector2 position)
    {
        if (++_kills % KillsPerDrop == 0) _pickups.Add(position);
    }

    public void Reset()
    {
        _kills = 0;
        _pickups.Clear();
    }

    public void Update(float seconds)
    {
        for (var i = _pickups.Count - 1; i >= 0; i--)
        {
            var position = _pickups[i];
            position.X -= Speed * seconds;
            if (position.X < -Size) _pickups.RemoveAt(i);
            else _pickups[i] = position;
        }
    }

    /// <summary>Removes one pickup touching the area. Returns true if there was one.</summary>
    public bool TryCollect(Rectangle area)
    {
        for (var i = 0; i < _pickups.Count; i++)
        {
            if (!BoundsOf(_pickups[i]).Intersects(area)) continue;

            _pickups.RemoveAt(i);
            return true;
        }

        return false;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (var position in _pickups)
        {
            var b = BoundsOf(position);
            spriteBatch.Draw(pixel, b, Color.Gold);
            // A plus sign.
            spriteBatch.Draw(pixel, new Rectangle(b.X + 5, b.Y + 2, 2, 8), Color.Black);
            spriteBatch.Draw(pixel, new Rectangle(b.X + 2, b.Y + 5, 8, 2), Color.Black);
        }
    }

    private static Rectangle BoundsOf(Vector2 position) =>
        new((int)position.X, (int)position.Y, Size, Size);
}
