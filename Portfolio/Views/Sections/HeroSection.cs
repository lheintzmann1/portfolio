using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Services;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class HeroSection : UserControl
{
    private readonly Border _root;
    private readonly TextBlock _headlineText;

    public HeroSection()
    {
        var profile = SiteData.Profile;

        var roleBadge = new Border
        {
            Background = ThemePalette.WelcomeBoxFill,
            BorderBrush = ThemePalette.WelcomeBoxBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(32),
            Padding = new Thickness(10, 8),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new Border
                    {
                        Margin = new Thickness(4, 0, 0, 0),
                        Child = SvgVectors.CreateSparklesIcon(20)
                    },
                    new TextBlock
                    {
                        Text = profile.Role,
                        FontSize = 13,
                        FontWeight = FontWeight.Medium,
                        Foreground = ThemePalette.WelcomeTextGradient,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 0, 4, 0)
                    }
                }
            }
        };

        _headlineText = new TextBlock
        {
            Text = profile.Headline,
            FontSize = 64,
            FontWeight = FontWeight.Normal,
            Foreground = Brushes.White,
            MaxWidth = 600,
            TextWrapping = TextWrapping.Wrap,
            HorizontalAlignment = HorizontalAlignment.Left,
            LineHeight = 72,
            Margin = new Thickness(0, 16, 0, 0)
        };

        var introText = new TextBlock
        {
            Text = profile.Intro,
            FontSize = 18,
            LineHeight = 28,
            FontWeight = FontWeight.Normal,
            Foreground = ThemePalette.TextGray400,
            MaxWidth = 600,
            TextWrapping = TextWrapping.Wrap,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 12, 0, 0)
        };

        var contentStack = new StackPanel
        {
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children = { roleBadge, _headlineText, introText }
        };

        // Transparent when hosted over the HTML blackhole video; fallback cosmic glow on desktop
        IBrush? fallbackBg = PlatformBridge.IsBrowserHost
            ? Brushes.Transparent
            : new RadialGradientBrush
            {
                Center = new RelativePoint(0.5, 0.12, RelativeUnit.Relative),
                GradientOrigin = new RelativePoint(0.5, 0.12, RelativeUnit.Relative),
                RadiusX = new RelativeScalar(0.55, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.45, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(115, 112, 66, 248), 0.0),
                    new GradientStop(Color.FromArgb(40, 59, 130, 246), 0.45),
                    new GradientStop(Color.FromArgb(0, 3, 0, 20), 1.0)
                }
            };

        _root = new Border
        {
            Background = fallbackBg,
            MinHeight = 720,
            Padding = new Thickness(80, 0),
            Child = contentStack
        };

        Content = _root;
    }

    public void UpdateViewportSize(double width, double height)
    {
        var px = UiHelpers.ResolveHorizontalPadding(width);
        _root.Padding = new Thickness(px, 64, px, 0);
        _root.MinHeight = Math.Max(600, height);

        double fontSize = width switch
        {
            >= 1024 => 72,
            >= 768 => 60,
            >= 640 => 48,
            _ => 36
        };
        _headlineText.FontSize = fontSize;
        _headlineText.LineHeight = fontSize * 1.1;
    }
}
