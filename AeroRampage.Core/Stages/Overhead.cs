using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>
/// The rails and tunnels of a stage. Each scrolls in from the right when its sections begin
/// and out to the left after they end. A straight tunnel is a roof and a back wall over the
/// stage's floor.
/// </summary>
public sealed class Overhead
{
    private const float Funnel = 150f;      // how far ahead of the ship a ceiling starts to push
    private const float PortalWidth = 6f;

    private static readonly Color WallTint = new(190, 190, 200); // keeps the action readable

    private sealed class Span
    {
        public Ceiling Kind;
        public float Left;
        public float Right;
    }

    private readonly List<Span> _spans = new(4);
    private readonly int _width;
    private Ceiling _current;

    /// <param name="start">What is overhead when the run begins.</param>
    public Overhead(Ceiling start, int width)
    {
        _width = width;
        _current = start;
        // Already there: its end is well off the left edge.
        if (start != Ceiling.None) Add(start, -width);
    }

    /// <summary>How far down from the top of the screen this kind of ceiling reaches.</summary>
    public static int HeightOf(Ceiling kind) => kind switch
    {
        Ceiling.Rail => 16,
        Ceiling.Tunnel => 46,
        _ => 0
    };

    public void Enter(Ceiling kind)
    {
        if (kind == _current) return;

        if (_current != Ceiling.None) _spans[^1].Right = _width;
        if (kind != Ceiling.None) Add(kind, _width);
        _current = kind;
    }

    public void Update(float seconds)
    {
        foreach (var span in _spans)
        {
            span.Left -= GroundBases.ScrollSpeed * seconds;
            span.Right -= GroundBases.ScrollSpeed * seconds;
        }

        _spans.RemoveAll(span => span.Right < 0);
    }

    /// <summary>
    /// The highest a ship occupying this area may fly. It lowers gradually as a ceiling
    /// approaches, so its front edge guides the ship under it instead of hitting it.
    /// </summary>
    public float LimitFor(Rectangle ship)
    {
        var limit = 0f;
        foreach (var span in _spans)
        {
            if (span.Right <= ship.Left) continue;

            var near = 1f - MathF.Max(0, span.Left - ship.Right) / Funnel;
            limit = MathF.Max(limit, HeightOf(span.Kind) * near);
        }

        return limit;
    }

    /// <param name="floorTop">Where the tunnel wall meets the floor.</param>
    public void Draw(SpriteBatch spriteBatch, Texture2D girder, Texture2D wall, Texture2D pixel,
        int floorTop)
    {
        foreach (var span in _spans)
        {
            var height = HeightOf(span.Kind);
            if (span.Kind == Ceiling.Tunnel)
                Tile(spriteBatch, wall, span, height, floorTop - height, WallTint);
            Tile(spriteBatch, girder, span, 0, height, Color.White);

            var wallBottom = span.Kind == Ceiling.Tunnel ? floorTop : height;
            Portal(spriteBatch, pixel, span.Left, height, wallBottom);
            Portal(spriteBatch, pixel, span.Right - PortalWidth, height, wallBottom);
        }
    }

    private void Add(Ceiling kind, float left) =>
        _spans.Add(new Span { Kind = kind, Left = left, Right = float.PositiveInfinity });

    // Every other tile is mirrored, so the joins always match.
    private void Tile(SpriteBatch spriteBatch, Texture2D texture, Span span, float y,
        float height, Color color)
    {
        var scaleY = height / texture.Height;
        var scaleX = MathF.Max(scaleY, 0.25f);
        var width = texture.Width * scaleX;
        var end = MathF.Min(span.Right, _width);
        var index = Math.Max(0, (int)(-span.Left / width));

        for (var x = span.Left + index * width; x < end; x += width, index++)
        {
            // The last tile is cut where the span ends.
            var shown = Math.Min(texture.Width, (int)MathF.Ceiling((end - x) / scaleX));
            var mirrored = index % 2 == 1;
            var source = new Rectangle(
                mirrored ? texture.Width - shown : 0, 0, shown, texture.Height);
            spriteBatch.Draw(texture, new Vector2(x, y), source, color, 0f, Vector2.Zero,
                new Vector2(scaleX, scaleY),
                mirrored ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }
    }

    // A hazard-striped end to the roof, and under it a dark edge to the tunnel wall.
    private void Portal(
        SpriteBatch spriteBatch, Texture2D pixel, float x, int ceiling, int wallBottom)
    {
        if (x < -PortalWidth || x > _width) return;

        for (var y = 0; y < ceiling; y += 6)
            Fill(spriteBatch, pixel, x, y, Math.Min(6, ceiling - y),
                y / 6 % 2 == 0 ? new Color(214, 160, 32) : new Color(28, 28, 32));
        if (wallBottom > ceiling)
            Fill(spriteBatch, pixel, x, ceiling, wallBottom - ceiling, new Color(28, 28, 32));
    }

    private static void Fill(
        SpriteBatch spriteBatch, Texture2D pixel, float x, int y, int height, Color color) =>
        spriteBatch.Draw(pixel, new Vector2(x, y), null, color, 0f, Vector2.Zero,
            new Vector2(PortalWidth, height), SpriteEffects.None, 0f);
}
