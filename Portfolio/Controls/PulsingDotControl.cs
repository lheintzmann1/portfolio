using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Portfolio.Styles;

namespace Portfolio.Controls;

/// <summary>
/// Animated pulsing timeline marker for active/seeking entries, matching the Tailwind
/// animate-ping ring + dark-centered blue dot.
/// </summary>
public sealed class PulsingDotControl : Control
{
    private TopLevel? _topLevel;
    private bool _running;
    private double _phase;

    public PulsingDotControl()
    {
        Width = 24;
        Height = 24;
        IsHitTestVisible = false;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _topLevel = TopLevel.GetTopLevel(this);
        _running = true;
        RequestNextFrame();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _running = false;
        _topLevel = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void RequestNextFrame()
    {
        if (!_running || _topLevel is null)
            return;

        _topLevel.RequestAnimationFrame(_ =>
        {
            if (!_running)
                return;

            _phase = (_phase + 0.016) % 1.0;
            InvalidateVisual();
            RequestNextFrame();
        });
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var center = new Point(Bounds.Width / 2.0, Bounds.Height / 2.0);

        // Ping ring expanding from radius 6 to 12 while fading from alpha 140 to 0
        var pingRadius = 6.0 + _phase * 6.0;
        var pingAlpha = (byte)Math.Clamp((int)((1.0 - _phase) * 140), 0, 255);
        if (pingAlpha > 0)
        {
            var pingBrush = new SolidColorBrush(Color.FromArgb(pingAlpha, 96, 165, 250));
            context.DrawEllipse(pingBrush, null, center, pingRadius, pingRadius);
        }

        // Core dark dot with blue-400 border
        var corePen = new Pen(ThemePalette.Blue400, 2.0);
        context.DrawEllipse(ThemePalette.DotInnerFill, corePen, center, 5.0, 5.0);
    }
}
