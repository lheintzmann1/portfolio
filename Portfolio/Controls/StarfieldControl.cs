using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Portfolio.Controls;

/// <summary>
/// Full-viewport animated starfield with twinkling stars and diagonal shooting stars,
/// rendered natively with Avalonia's DrawingContext via RequestAnimationFrame.
/// </summary>
public sealed class StarfieldControl : Control
{
    public static readonly StyledProperty<int> StarCountProperty =
        AvaloniaProperty.Register<StarfieldControl, int>(nameof(StarCount), 360);

    public static readonly StyledProperty<int> ShootingStarCountProperty =
        AvaloniaProperty.Register<StarfieldControl, int>(nameof(ShootingStarCount), 3);

    public static readonly StyledProperty<double> StarOpacityProperty =
        AvaloniaProperty.Register<StarfieldControl, double>(nameof(StarOpacity), 0.6);

    public static readonly StyledProperty<double> SpeedMultiplierProperty =
        AvaloniaProperty.Register<StarfieldControl, double>(nameof(SpeedMultiplier), 1.0);

    public int StarCount
    {
        get => GetValue(StarCountProperty);
        set => SetValue(StarCountProperty, value);
    }

    public int ShootingStarCount
    {
        get => GetValue(ShootingStarCountProperty);
        set => SetValue(ShootingStarCountProperty, value);
    }

    public double StarOpacity
    {
        get => GetValue(StarOpacityProperty);
        set => SetValue(StarOpacityProperty, value);
    }

    public double SpeedMultiplier
    {
        get => GetValue(SpeedMultiplierProperty);
        set => SetValue(SpeedMultiplierProperty, value);
    }

    private sealed class Star
    {
        public double X;
        public double Y;
        public double Radius;
        public double Opacity;
        public double TwinkleSpeed;
        public int TwinkleDirection;
    }

    private sealed class ShootingStar
    {
        public double X;
        public double Y;
        public double Length;
        public double Speed;
        public double Opacity;
        public bool FadeIn;
        public int Life;
        public double MaxLife;
        public byte R;
        public byte G;
        public byte B;
    }

    private const double ShootingAngle = Math.PI / 4.0;
    private static readonly IBrush[] StarBrushes = CreateStarBrushes();
    private readonly Random _rng = new();
    private readonly List<Star> _stars = [];
    private readonly List<ShootingStar> _shootingStars = [];
    private TopLevel? _topLevel;
    private bool _running;

    private static IBrush[] CreateStarBrushes()
    {
        var brushes = new IBrush[64];
        for (var i = 0; i < brushes.Length; i++)
        {
            var alpha = (byte)Math.Round(i * 255.0 / (brushes.Length - 1));
            brushes[i] = new SolidColorBrush(Color.FromArgb(alpha, 255, 255, 255));
        }
        return brushes;
    }

    public StarfieldControl()
    {
        IsHitTestVisible = false;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _topLevel = TopLevel.GetTopLevel(this);
        _running = true;
        EnsureInitialized(Bounds.Size);
        RequestNextFrame();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _running = false;
        _topLevel = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        var newSize = e.NewSize;
        if (newSize.Width <= 0 || newSize.Height <= 0)
            return;

        if (_stars.Count == 0)
        {
            EnsureInitialized(newSize);
        }
        else
        {
            foreach (var star in _stars)
            {
                if (star.X > newSize.Width) star.X = _rng.NextDouble() * newSize.Width;
                if (star.Y > newSize.Height) star.Y = _rng.NextDouble() * newSize.Height;
            }
        }
    }

    private void RequestNextFrame()
    {
        if (!_running || _topLevel is null)
            return;

        _topLevel.RequestAnimationFrame(_ =>
        {
            if (!_running)
                return;

            Step();
            InvalidateVisual();
            RequestNextFrame();
        });
    }

    private void EnsureInitialized(Size size)
    {
        if (size.Width <= 0 || size.Height <= 0)
            return;

        if (_stars.Count == 0)
        {
            for (var i = 0; i < StarCount; i++)
            {
                _stars.Add(new Star
                {
                    X = _rng.NextDouble() * size.Width,
                    Y = _rng.NextDouble() * size.Height,
                    Radius = _rng.NextDouble() * 2.0 + 0.5,
                    Opacity = _rng.NextDouble() * StarOpacity,
                    TwinkleSpeed = _rng.NextDouble() * 0.02 + 0.005,
                    TwinkleDirection = _rng.NextDouble() > 0.5 ? 1 : -1
                });
            }
        }

        if (_shootingStars.Count == 0)
        {
            for (var i = 0; i < ShootingStarCount; i++)
            {
                var s = new ShootingStar();
                ResetShootingStar(s, size);
                _shootingStars.Add(s);
            }
        }
    }

    private void ResetShootingStar(ShootingStar s, Size size)
    {
        s.X = _rng.NextDouble() * size.Width;
        s.Y = _rng.NextDouble() * size.Height * 0.5;
        s.Length = _rng.NextDouble() * 80.0 + 40.0;
        s.Speed = (_rng.NextDouble() * 8.0 + 4.0) * SpeedMultiplier;
        s.Opacity = 0;
        s.FadeIn = true;
        s.Life = 0;
        s.MaxLife = _rng.NextDouble() * 100.0 + 100.0;
        s.R = (byte)_rng.Next(205, 255);
        s.G = (byte)_rng.Next(205, 255);
        s.B = 255;
    }

    private void Step()
    {
        var size = Bounds.Size;
        if (size.Width <= 0 || size.Height <= 0)
            return;

        EnsureInitialized(size);
        var maxOpacity = StarOpacity;

        foreach (var star in _stars)
        {
            star.Opacity += star.TwinkleSpeed * star.TwinkleDirection;
            if (star.Opacity >= maxOpacity || star.Opacity <= 0.1)
            {
                star.TwinkleDirection *= -1;
                star.Opacity = Math.Clamp(star.Opacity, 0.1, maxOpacity);
            }
        }

        var cos = Math.Cos(ShootingAngle);
        var sin = Math.Sin(ShootingAngle);

        foreach (var s in _shootingStars)
        {
            s.Life++;
            if (s.FadeIn && s.Opacity < 1.0)
            {
                s.Opacity = Math.Min(1.0, s.Opacity + 0.05);
                if (s.Opacity >= 1.0)
                    s.FadeIn = false;
            }

            if (s.Life > s.MaxLife * 0.7)
            {
                s.Opacity -= 0.02;
            }

            s.X += cos * s.Speed;
            s.Y += sin * s.Speed;

            if (s.X > size.Width + s.Length ||
                s.Y > size.Height + s.Length ||
                s.Opacity <= 0 ||
                s.Life > s.MaxLife)
            {
                ResetShootingStar(s, size);
            }
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var size = Bounds.Size;
        if (size.Width <= 0 || size.Height <= 0)
            return;

        EnsureInitialized(size);

        foreach (var star in _stars)
        {
            var idx = Math.Clamp((int)Math.Round(star.Opacity * (StarBrushes.Length - 1)), 0, StarBrushes.Length - 1);
            if (idx == 0)
                continue;

            context.DrawEllipse(StarBrushes[idx], null, new Point(star.X, star.Y), star.Radius, star.Radius);
        }

        var cos = Math.Cos(ShootingAngle);
        var sin = Math.Sin(ShootingAngle);

        foreach (var s in _shootingStars)
        {
            var alpha = (byte)Math.Clamp((int)(s.Opacity * 255), 0, 255);
            if (alpha == 0)
                continue;

            var head = new Point(s.X, s.Y);
            var tail = new Point(s.X - cos * s.Length, s.Y - sin * s.Length);

            var gradient = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(head, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(tail, RelativeUnit.Absolute),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(alpha, s.R, s.G, s.B), 0.0),
                    new GradientStop(Color.FromArgb(0, s.R, s.G, s.B), 1.0)
                }
            };

            var pen = new Pen(gradient, 2.0, lineCap: PenLineCap.Round);
            context.DrawLine(pen, head, tail);
        }
    }
}
