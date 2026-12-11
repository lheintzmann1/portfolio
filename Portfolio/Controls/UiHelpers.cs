using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Styles;

namespace Portfolio.Controls;

/// <summary>
/// Shared UI builders and helpers for consistent typography, buttons, section titles,
/// responsive padding, and external URI launching across all portfolio sections.
/// </summary>
public static class UiHelpers
{
    public static double ResolveHorizontalPadding(double width)
    {
        if (width >= 1536) return 128; // 2xl:px-32
        if (width >= 1280) return 96;  // xl:px-24
        if (width >= 1024) return 80;  // lg:px-20
        if (width >= 768) return 64;   // md:px-16
        if (width >= 640) return 48;   // sm:px-12
        return 32;                     // px-8
    }

    public static StackPanel CreateSectionHeader(string title, string? subtitle = null)
    {
        var panel = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 64),
            Spacing = 0
        };

        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 42,
            FontWeight = FontWeight.Bold,
            Foreground = ThemePalette.TextPrimary,
            HorizontalAlignment = HorizontalAlignment.Center,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 16)
        });

        panel.Children.Add(new Border
        {
            Width = 80,
            Height = 2,
            Background = ThemePalette.Blue400,
            HorizontalAlignment = HorizontalAlignment.Center
        });

        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            panel.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 18,
                Foreground = ThemePalette.TextGray300,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 672,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 24, 0, 0),
                LineHeight = 28
            });
        }

        return panel;
    }

    public static Border CreatePillButton(string label, bool primary, Action onClick)
    {
        IBrush defaultBg = primary
            ? Brushes.White
            : new SolidColorBrush(Color.FromArgb(15, 255, 255, 255));
        IBrush hoverBg = primary
            ? ThemePalette.Blue400
            : new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));

        IBrush defaultFg = primary ? Brushes.Black : Brushes.White;
        IBrush hoverFg = Brushes.White;

        IBrush defaultBorder = primary
            ? Brushes.Transparent
            : new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
        IBrush hoverBorder = primary
            ? Brushes.Transparent
            : new SolidColorBrush(Color.FromArgb(32, 255, 255, 255));

        var textBlock = new TextBlock
        {
            Text = label,
            FontSize = 14,
            FontWeight = primary ? FontWeight.Medium : FontWeight.Light,
            Foreground = defaultFg,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        var button = new Border
        {
            Background = defaultBg,
            BorderBrush = defaultBorder,
            BorderThickness = new Thickness(primary ? 0 : 1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(20, 12),
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = textBlock
        };

        button.PointerEntered += (_, _) =>
        {
            button.Background = hoverBg;
            button.BorderBrush = hoverBorder;
            textBlock.Foreground = hoverFg;
        };

        button.PointerExited += (_, _) =>
        {
            button.Background = defaultBg;
            button.BorderBrush = defaultBorder;
            textBlock.Foreground = defaultFg;
        };

        button.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(button).Properties.IsLeftButtonPressed)
            {
                e.Handled = true;
                onClick();
            }
        };

        return button;
    }

    public static async void OpenUri(Visual visual, string url)
    {
        if (string.IsNullOrWhiteSpace(url) || url == "#")
            return;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return;

        var launcher = TopLevel.GetTopLevel(visual)?.Launcher;
        if (launcher is not null)
            await launcher.LaunchUriAsync(uri);
    }
}
