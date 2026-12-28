using Microsoft.Xna.Framework;

namespace AeroRampage.Input;

/// <summary>What one player wants to do, whatever device it comes from.</summary>
public interface IPlayerInput
{
    /// <summary>Direction with a length of at most 1.</summary>
    Vector2 Move();

    bool Fire();
}
