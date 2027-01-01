using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>The scenery behind a stage.</summary>
public interface IStageBackground
{
    void Update(float seconds);
    void Draw(SpriteBatch spriteBatch);
}
