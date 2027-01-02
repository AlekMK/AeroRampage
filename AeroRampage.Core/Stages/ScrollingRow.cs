using System;
using System.Collections.Generic;

namespace AeroRampage.Stages;

/// <summary>
/// An endless row of randomly picked pieces that scrolls left. A negative gap overlaps
/// neighbours, which hides the seam between them.
/// </summary>
public class ScrollingRow
{
    private readonly List<(int Piece, float X)> _items = new(16);
    private readonly float[] _widths;
    private readonly float _speed;
    private readonly float _minGap;
    private readonly float _maxGap;
    private readonly int _screenWidth;
    private readonly Random _random;
    private readonly int _pictures;

    /// <param name="pictures">
    /// When pieces are variants of fewer pictures (piece % pictures), neighbours never share one.
    /// </param>
    public ScrollingRow(
        float[] widths, float speed, float minGap, float maxGap, int screenWidth, Random random,
        int? pictures = null)
    {
        _pictures = pictures ?? widths.Length;
        _widths = widths;
        _speed = speed;
        _minGap = minGap;
        _maxGap = maxGap;
        _screenWidth = screenWidth;
        _random = random;
        Fill();
    }

    public IReadOnlyList<(int Piece, float X)> Items => _items;

    public float WidthOf(int piece) => _widths[piece];

    public void Update(float seconds)
    {
        for (var i = 0; i < _items.Count; i++)
            _items[i] = (_items[i].Piece, _items[i].X - _speed * seconds);

        while (_items.Count > 0 && _items[0].X + _widths[_items[0].Piece] < 0)
            _items.RemoveAt(0);

        Fill();
    }

    private void Fill()
    {
        while (_items.Count == 0 || RightEdge() < _screenWidth)
        {
            var previous = _items.Count == 0 ? -1 : _items[^1].Piece;
            var piece = _random.Next(_widths.Length);
            // Never the same picture twice in a row.
            while (previous >= 0 && _pictures > 1 && piece % _pictures == previous % _pictures)
                piece = (piece + 1) % _widths.Length;

            var gap = _minGap + (float)_random.NextDouble() * (_maxGap - _minGap);
            _items.Add((piece, _items.Count == 0 ? Math.Min(gap, 0) : RightEdge() + gap));
        }
    }

    private float RightEdge() => _items[^1].X + _widths[_items[^1].Piece];
}
