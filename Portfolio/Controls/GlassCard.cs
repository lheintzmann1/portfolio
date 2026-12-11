using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Portfolio.Styles;

namespace Portfolio.Controls;

/// <summary>
/// Frosted glass card matching the portfolio's glassmorphism border, gradient fill,
/// and subtle hover lift.
/// </summary>
public class GlassCard : Border
{
    public static readonly StyledProperty<double> HoverLiftProperty =
        AvaloniaProperty.Register<GlassCard, double>(nameof(HoverLift), -4.0);

    public double HoverLift
    {
        get => GetValue(HoverLiftProperty);
        set => SetValue(HoverLiftProperty, value);
    }

    private readonly TranslateTransform _translate = new();

    public GlassCard()
    {
        Background = ThemePalette.GlassCardFill;
        BorderBrush = ThemePalette.CardBorder;
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(28);
        Padding = new Thickness(32);
        RenderTransform = _translate;

        Transitions =
        [
            new DoubleTransition
            {
                Property = TranslateTransform.YProperty,
                Duration = TimeSpan.FromMilliseconds(350),
                Easing = new CubicEaseOut()
            }
        ];

        _translate.Transitions =
        [
            new DoubleTransition
            {
                Property = TranslateTransform.YProperty,
                Duration = TimeSpan.FromMilliseconds(350),
                Easing = new CubicEaseOut()
            }
        ];
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        Background = ThemePalette.GlassCardFillHover;
        BorderBrush = ThemePalette.CardBorderHover;
        _translate.Y = HoverLift;
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        Background = ThemePalette.GlassCardFill;
        BorderBrush = ThemePalette.CardBorder;
        _translate.Y = 0;
    }
}
