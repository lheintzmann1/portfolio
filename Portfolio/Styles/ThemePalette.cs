using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Styles;

public sealed record TagVisualColors(IBrush Background, IBrush Border, IBrush Foreground);

/// <summary>
/// Centralized palette and brush definitions matching the cosmic glassmorphism aesthetic
/// and resolving language tag colors from the embedded language color data.
/// </summary>
public static class ThemePalette
{
    public static readonly Color PageBackgroundColor = Color.Parse("#030014");
    public static readonly IBrush PageBackground = new SolidColorBrush(PageBackgroundColor);
    public static readonly IBrush DotInnerFill = new SolidColorBrush(Color.Parse("#080808"));

    public static readonly IBrush TextPrimary = Brushes.White;
    public static readonly IBrush TextGray300 = new SolidColorBrush(Color.Parse("#D1D5DB"));
    public static readonly IBrush TextGray400 = new SolidColorBrush(Color.Parse("#9CA3AF"));
    public static readonly IBrush TextGray500 = new SolidColorBrush(Color.Parse("#6B7280"));
    public static readonly IBrush Blue300 = new SolidColorBrush(Color.Parse("#93C5FD"));
    public static readonly IBrush Blue400 = new SolidColorBrush(Color.Parse("#60A5FA"));
    public static readonly IBrush Blue500 = new SolidColorBrush(Color.Parse("#3B82F6"));

    public static readonly IBrush NavbarBackground = new SolidColorBrush(Color.FromArgb(145, 3, 0, 20));
    public static readonly IBrush MobileMenuBackground = new SolidColorBrush(Color.FromArgb(238, 5, 3, 22));
    public static readonly IBrush BorderSubtle = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
    public static readonly IBrush CardBorder = new SolidColorBrush(Color.FromArgb(16, 255, 255, 255));
    public static readonly IBrush CardBorderHover = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
    public static readonly IBrush TimelineLine = new SolidColorBrush(Color.FromArgb(51, 255, 255, 255));

    public static readonly IBrush GlassCardFill = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(16, 255, 255, 255), 0.0),
            new GradientStop(Color.FromArgb(10, 255, 255, 255), 0.5),
            new GradientStop(Color.FromArgb(5, 255, 255, 255), 1.0)
        }
    };

    public static readonly IBrush GlassCardFillHover = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(24, 255, 255, 255), 0.0),
            new GradientStop(Color.FromArgb(16, 255, 255, 255), 0.5),
            new GradientStop(Color.FromArgb(10, 255, 255, 255), 1.0)
        }
    };

    public static readonly IBrush BulletGradient = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(90, 255, 255, 255), 0.0),
            new GradientStop(Color.FromArgb(30, 255, 255, 255), 1.0)
        }
    };

    public static readonly IBrush BlueBulletGradient = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(128, 96, 165, 250), 0.0),
            new GradientStop(Color.FromArgb(51, 96, 165, 250), 1.0)
        }
    };

    public static readonly IBrush WelcomeTextGradient = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse("#F0C4FF"), 0.0),
            new GradientStop(Color.Parse("#D0BFFF"), 0.5),
            new GradientStop(Color.Parse("#B8C8FF"), 1.0)
        }
    };

    public static readonly IBrush WelcomeBoxBorder = new SolidColorBrush(Color.FromArgb(139, 112, 66, 248));
    public static readonly IBrush WelcomeBoxFill = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(14, 164, 143, 255), 0.0),
            new GradientStop(Color.FromArgb(34, 164, 143, 255), 1.0)
        }
    };

    public static readonly IBrush FinishedPeriodFill = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(178, 96, 165, 250), 0.0),
            new GradientStop(Color.FromArgb(128, 59, 130, 246), 1.0)
        }
    };

    public static readonly IBrush ActivePeriodFill = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromArgb(0, 96, 165, 250), 0.0),
            new GradientStop(Color.FromArgb(255, 96, 165, 250), 0.25),
            new GradientStop(Color.FromArgb(128, 59, 130, 246), 1.0)
        }
    };

    private static readonly Dictionary<string, Color> TailwindColors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["orange-300"] = Color.Parse("#FDBA74"),
        ["orange-400"] = Color.Parse("#FB923C"),
        ["orange-500"] = Color.Parse("#F97316"),
        ["orange-600"] = Color.Parse("#EA580C"),
        ["blue-300"] = Color.Parse("#93C5FD"),
        ["blue-500"] = Color.Parse("#3B82F6"),
        ["blue-600"] = Color.Parse("#2563EB"),
        ["blue-800"] = Color.Parse("#1E40AF"),
        ["yellow-300"] = Color.Parse("#FDE047"),
        ["yellow-500"] = Color.Parse("#EAB308"),
        ["purple-300"] = Color.Parse("#D8B4FE"),
        ["purple-500"] = Color.Parse("#A855F7"),
        ["red-300"] = Color.Parse("#FCA5A5"),
        ["red-500"] = Color.Parse("#EF4444"),
        ["red-600"] = Color.Parse("#DC2626"),
        ["gray-300"] = Color.Parse("#D1D5DB"),
        ["gray-500"] = Color.Parse("#6B7280"),
        ["pink-300"] = Color.Parse("#F9A8D4"),
        ["pink-500"] = Color.Parse("#EC4899"),
        ["green-300"] = Color.Parse("#86EFAC"),
        ["green-600"] = Color.Parse("#16A34A"),
        ["green-700"] = Color.Parse("#15803D"),
        ["cyan-300"] = Color.Parse("#67E8F9"),
        ["cyan-500"] = Color.Parse("#06B6D4"),
        ["indigo-300"] = Color.Parse("#A5B4FC"),
        ["indigo-500"] = Color.Parse("#6366F1"),
        ["teal-300"] = Color.Parse("#5EEAD4"),
        ["teal-500"] = Color.Parse("#14B8A6"),
        ["amber-300"] = Color.Parse("#FCD34D"),
        ["amber-500"] = Color.Parse("#F59E0B")
    };

    private static readonly TagVisualColors FallbackTagColors = new(
        new SolidColorBrush(Color.FromArgb(16, 255, 255, 255)),
        new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)),
        TextGray300);

    public static TagVisualColors ResolveTagColors(string tag)
    {
        if (!SiteData.LanguageColors.TryGetValue(tag, out var entry))
            return FallbackTagColors;

        var bg = ParseTailwindBrush(entry.BgClass, "bg-", 51) ?? FallbackTagColors.Background;
        var border = ParseTailwindBrush(entry.BgClass, "border-", 102) ?? FallbackTagColors.Border;
        var fg = ParseTailwindBrush(entry.TextClass, "text-", 255) ?? FallbackTagColors.Foreground;

        return new TagVisualColors(bg, border, fg);
    }

    private static IBrush? ParseTailwindBrush(string classes, string prefix, byte defaultAlpha)
    {
        foreach (var token in classes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.Contains(':'))
                continue;

            if (!token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                continue;

            var value = token[prefix.Length..];
            var alpha = defaultAlpha;
            var slashIndex = value.IndexOf('/');
            if (slashIndex >= 0)
            {
                if (int.TryParse(value[(slashIndex + 1)..], out var pct))
                    alpha = (byte)Math.Clamp((int)Math.Round(pct * 2.55), 0, 255);
                value = value[..slashIndex];
            }

            if (TailwindColors.TryGetValue(value, out var baseColor))
                return new SolidColorBrush(Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B));
        }

        return null;
    }
}
