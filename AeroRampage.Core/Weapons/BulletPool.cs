using System;
using Microsoft.Xna.Framework;

namespace AeroRampage.Weapons;

public struct Bullet
{
    public Vector2 Position;
    public Vector2 Velocity;
    public int Damage;
    public float TurnRate; // radians per second towards a target
    public bool Pierce;    // flies on through whatever it destroys
}

/// <summary>A fixed set of bullet slots, so firing never allocates during play.</summary>
public class BulletPool
{
    private readonly Bullet[] _bullets;
    private readonly int _width;
    private readonly int _height;

    public BulletPool(int capacity, int width, int height)
    {
        _bullets = new Bullet[capacity];
        _width = width;
        _height = height;
    }

    public int Count { get; private set; }

    /// <summary>Does nothing when every slot is in use.</summary>
    public void Add(
        Vector2 position, Vector2 velocity, int damage, float turnRate = 0, bool pierce = false)
    {
        if (Count == _bullets.Length) return;
        _bullets[Count++] = new Bullet
        {
            Position = position, Velocity = velocity, Damage = damage, TurnRate = turnRate, Pierce = pierce
        };
    }

    public void Clear() => Count = 0;

    /// <param name="findTarget">Gives homing bullets the point to follow from where they are.</param>
    public void Update(
        float seconds, int screenWidth, int screenHeight, Func<Vector2, Vector2?>? findTarget = null)
    {
        // Walk backwards: removing moves the last bullet into the freed slot.
        for (var i = Count - 1; i >= 0; i--)
        {
            ref var bullet = ref _bullets[i];
            if (bullet.TurnRate > 0 && findTarget?.Invoke(bullet.Position) is { } target)
                Steer(ref bullet, target, bullet.TurnRate * seconds);
            bullet.Position += bullet.Velocity * seconds;
            if (bullet.Position.X < -_width || bullet.Position.X > screenWidth ||
                bullet.Position.Y < -_height || bullet.Position.Y > screenHeight)
                RemoveAt(i);
        }
    }

    /// <summary>Removes every bullet the callback (area, damage) reports as a hit.</summary>
    /// <param name="passesThrough">
    /// Asked after a piercing bullet hits: true when the target is gone and it flies on.
    /// </param>
    public void ResolveHits(Func<Rectangle, int, bool> hits, Func<bool>? passesThrough = null)
    {
        for (var i = Count - 1; i >= 0; i--)
            if (hits(AreaOf(_bullets[i]), _bullets[i].Damage) &&
                !(_bullets[i].Pierce && (passesThrough?.Invoke() ?? false)))
                RemoveAt(i);
    }

    public Rectangle AreaOf(int index) => AreaOf(_bullets[index]);

    public bool Pierces(int index) => _bullets[index].Pierce;

    /// <summary>The direction a bullet is flying, in radians.</summary>
    public float AngleOf(int index) =>
        MathF.Atan2(_bullets[index].Velocity.Y, _bullets[index].Velocity.X);

    private static void Steer(ref Bullet bullet, Vector2 target, float maxTurn)
    {
        var aim = target - bullet.Position;
        var heading = MathF.Atan2(bullet.Velocity.Y, bullet.Velocity.X);
        var wanted = MathF.Atan2(aim.Y, aim.X);
        heading += Math.Clamp(MathHelper.WrapAngle(wanted - heading), -maxTurn, maxTurn);
        bullet.Velocity = new Vector2(MathF.Cos(heading), MathF.Sin(heading)) * bullet.Velocity.Length();
    }

    private Rectangle AreaOf(in Bullet bullet) =>
        new((int)bullet.Position.X, (int)bullet.Position.Y, _width, _height);

    private void RemoveAt(int index) => _bullets[index] = _bullets[--Count];
}
