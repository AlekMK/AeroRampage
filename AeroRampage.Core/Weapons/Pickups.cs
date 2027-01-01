using System;
using System.Collections.Generic;
using AeroRampage.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Weapons;

public enum PickupKind { Weapon, Health }

/// <summary>Weapon upgrades and repairs that destroyed enemies leave behind.</summary>
public class Pickups
{
    private const float Speed = 45f;   // drifts left, slower than enemies
    private const float SideBySide = 20f;

    private readonly List<(PickupKind Kind, Vector2 Position)> _pickups = new();
    private readonly int _weaponEvery;
    private readonly int _healthEvery;
    private int _kills;
    private float _age;

    /// <param name="weaponEvery">Kills for each weapon upgrade.</param>
    /// <param name="healthEvery">Kills for each repair.</param>
    public Pickups(int weaponEvery, int healthEvery)
    {
        _weaponEvery = weaponEvery;
        _healthEvery = healthEvery;
    }

    public int Count => _pickups.Count;

    public void Drop(PickupKind kind, Vector2 position) => _pickups.Add((kind, position));

    /// <summary>Call for each enemy shot down; the position is where its pickup appears.</summary>
    public void EnemyDestroyed(Vector2 position)
    {
        _kills++;
        if (_kills % _weaponEvery == 0) Drop(PickupKind.Weapon, position);
        if (_kills % _healthEvery == 0)
            Drop(PickupKind.Health, position + new Vector2(SideBySide, 0));
    }

    public void Update(float seconds)
    {
        _age += seconds;
        for (var i = _pickups.Count - 1; i >= 0; i--)
        {
            var (kind, position) = _pickups[i];
            position.X -= Speed * seconds;
            if (position.X < -SideBySide) _pickups.RemoveAt(i);
            else _pickups[i] = (kind, position);
        }
    }

    /// <summary>Removes one pickup touching the area and says what it was.</summary>
    public bool TryCollect(Rectangle area, out PickupKind kind)
    {
        for (var i = 0; i < _pickups.Count; i++)
        {
            if (!BoundsOf(_pickups[i]).Intersects(area)) continue;

            kind = _pickups[i].Kind;
            _pickups.RemoveAt(i);
            return true;
        }

        kind = default;
        return false;
    }

    /// <summary>Each pickup sits in a pulsing glow, so it stands out from the background.</summary>
    public void Draw(SpriteBatch spriteBatch, Texture2D weapon, Texture2D health, EffectArt art)
    {
        var pulse = 0.55f + 0.25f * MathF.Sin(_age * 6f);
        foreach (var pickup in _pickups)
        {
            var isWeapon = pickup.Kind == PickupKind.Weapon;
            var bounds = BoundsOf(pickup);
            Particles.Stamp(spriteBatch, art.Glow, bounds.Center.ToVector2(), new Vector2(34), 0,
                Particles.Add(isWeapon ? Color.OrangeRed : Color.LimeGreen, pulse));
            spriteBatch.Draw(isWeapon ? weapon : health, bounds, Color.White);
        }
    }

    // The sizes follow the shapes of the two pictures.
    private static Rectangle BoundsOf((PickupKind Kind, Vector2 Position) pickup)
    {
        var (width, height) = pickup.Kind == PickupKind.Weapon ? (19, 18) : (12, 21);
        return new Rectangle((int)pickup.Position.X, (int)pickup.Position.Y, width, height);
    }
}
