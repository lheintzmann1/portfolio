using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class ExperienceSection : UserControl
{
    private readonly Border _root;
    private readonly Grid _timelineHost;
    private bool? _isDesktop;

    public ExperienceSection()
    {
        _timelineHost = new Grid();

        var inner = new StackPanel
        {
            MaxWidth = 1024,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children =
            {
                UiHelpers.CreateSectionHeader("Experience"),
                _timelineHost
            }
        };

        _root = new Border
        {
            Padding = new Thickness(80, 80),
            Child = inner
        };

        RebuildTimeline(desktop: true);
        Content = _root;
    }

    public void UpdateViewportWidth(double width)
    {
        var px = UiHelpers.ResolveHorizontalPadding(width);
        _root.Padding = new Thickness(px, 80);

        var desktop = width >= 768;
        if (_isDesktop != desktop)
            RebuildTimeline(desktop);
    }

    private void RebuildTimeline(bool desktop)
    {
        _isDesktop = desktop;
        _timelineHost.Children.Clear();

        var line = new Border
        {
            Width = 1,
            Background = ThemePalette.TimelineLine,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = desktop ? HorizontalAlignment.Center : HorizontalAlignment.Left,
            Margin = desktop ? default : new Thickness(6, 0, 0, 0)
        };
        _timelineHost.Children.Add(line);

        var entriesStack = new StackPanel { Spacing = 48 };
        foreach (var entry in SiteData.Experience)
        {
            entriesStack.Children.Add(BuildTimelineEntry(entry, desktop));
        }

        _timelineHost.Children.Add(entriesStack);
    }

    private static IBrush PeriodFill(string? status) =>
        status is not null ? ThemePalette.ActivePeriodFill : ThemePalette.FinishedPeriodFill;

    private static Control BuildTimelineEntry(ExperienceEntry entry, bool desktop)
    {
        if (entry.Nested.Count == 0)
            return BuildExperienceItem(entry, marked: true, desktop);

        var container = new Grid();

        var bar = new Border
        {
            Width = 3,
            CornerRadius = new CornerRadius(1.5),
            Background = PeriodFill(entry.Status),
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = desktop ? HorizontalAlignment.Center : HorizontalAlignment.Left,
            Margin = desktop ? default : new Thickness(5, 0, 0, 0)
        };
        container.Children.Add(bar);

        var stack = new StackPanel { Spacing = 48 };
        foreach (var child in entry.Nested)
        {
            stack.Children.Add(BuildTimelineEntry(child, desktop));
        }
        stack.Children.Add(BuildExperienceItem(entry, marked: false, desktop));

        container.Children.Add(stack);
        return container;
    }

    private static Control BuildExperienceItem(ExperienceEntry entry, bool marked, bool desktop)
    {
        var statusLabel = entry.Status ?? string.Empty;
        var unfinished = statusLabel.Length > 0;

        var markerKind = !marked ? "none"
            : entry.Marker == "range" ? "range"
            : unfinished ? "open"
            : "dot";

        var row = new Grid();
        if (desktop)
            row.ColumnDefinitions = new ColumnDefinitions("*,*");

        var card = BuildExperienceCard(entry, statusLabel, unfinished, desktop);
        if (desktop)
        {
            var alignRight = string.Equals(entry.Align, "right", StringComparison.OrdinalIgnoreCase);
            Grid.SetColumn(card, alignRight ? 1 : 0);
            card.Margin = alignRight ? new Thickness(48, 0, 0, 0) : new Thickness(0, 0, 48, 0);
        }
        else
        {
            card.Margin = new Thickness(32, 0, 0, 0);
        }

        row.Children.Add(card);

        if (markerKind != "none")
        {
            var marker = CreateMarker(markerKind, entry.Status, desktop);
            if (desktop)
                Grid.SetColumnSpan(marker, 2);
            row.Children.Add(marker);
        }

        return row;
    }

    private static Control CreateMarker(string markerKind, string? status, bool desktop)
    {
        if (markerKind == "range")
        {
            return new Border
            {
                Width = 3,
                CornerRadius = new CornerRadius(1.5),
                Background = PeriodFill(status),
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalAlignment = desktop ? HorizontalAlignment.Center : HorizontalAlignment.Left,
                Margin = desktop ? default : new Thickness(5, 0, 0, 0),
                IsHitTestVisible = false
            };
        }

        if (markerKind == "open")
        {
            var dot = new PulsingDotControl
            {
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = desktop ? HorizontalAlignment.Center : HorizontalAlignment.Left,
                Margin = desktop ? new Thickness(0, -6, 0, 0) : new Thickness(-6, -6, 0, 0)
            };
            return dot;
        }

        return new Border
        {
            Width = 14,
            Height = 14,
            CornerRadius = new CornerRadius(7),
            Background = ThemePalette.Blue400,
            BorderBrush = ThemePalette.DotInnerFill,
            BorderThickness = new Thickness(3),
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = desktop ? HorizontalAlignment.Center : HorizontalAlignment.Left,
            Margin = desktop ? new Thickness(0, 0, 0, 0) : new Thickness(-1, 0, 0, 0),
            IsHitTestVisible = false
        };
    }

    private static GlassCard BuildExperienceCard(
        ExperienceEntry entry,
        string statusLabel,
        bool unfinished,
        bool desktop)
    {
        var titleRow = new WrapPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Center
        };

        titleRow.Children.Add(new TextBlock
        {
            Text = entry.Position,
            FontSize = 20,
            FontWeight = FontWeight.Light,
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 12, 4)
        });

        if (unfinished)
        {
            titleRow.Children.Add(new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(26, 96, 165, 250)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(77, 96, 165, 250)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(10, 3),
                Margin = new Thickness(0, 0, 8, 4),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = statusLabel.ToUpperInvariant(),
                    FontSize = 10,
                    LetterSpacing = 0.8,
                    Foreground = ThemePalette.Blue300
                }
            });
        }

        var periodText = new TextBlock
        {
            Text = entry.Period.ToUpperInvariant(),
            FontSize = 12,
            LetterSpacing = 0.8,
            Foreground = ThemePalette.TextGray500,
            VerticalAlignment = VerticalAlignment.Center
        };

        Control header;
        if (desktop)
        {
            var headerGrid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                Margin = new Thickness(0, 0, 0, 12)
            };
            Grid.SetColumn(titleRow, 0);
            Grid.SetColumn(periodText, 1);
            periodText.Margin = new Thickness(12, 0, 0, 0);
            headerGrid.Children.Add(titleRow);
            headerGrid.Children.Add(periodText);
            header = headerGrid;
        }
        else
        {
            periodText.Margin = new Thickness(0, 4, 0, 0);
            header = new StackPanel
            {
                Spacing = 2,
                Margin = new Thickness(0, 0, 0, 12),
                Children = { titleRow, periodText }
            };
        }

        var achievementsStack = new StackPanel { Spacing = 12 };
        foreach (var achievement in entry.Achievements)
        {
            achievementsStack.Children.Add(CreateAchievementRow(achievement));
        }

        return new GlassCard
        {
            HoverLift = -4,
            Child = new StackPanel
            {
                Spacing = 0,
                Children =
                {
                    header,
                    new TextBlock
                    {
                        Text = entry.Company,
                        FontSize = 18,
                        FontWeight = FontWeight.Light,
                        Foreground = ThemePalette.TextGray400,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 0, 0, 16)
                    },
                    new TextBlock
                    {
                        Text = entry.Description,
                        FontSize = 15,
                        LineHeight = 24,
                        FontWeight = FontWeight.Light,
                        Foreground = ThemePalette.TextGray400,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 0, 0, 20)
                    },
                    achievementsStack
                }
            }
        };
    }

    private static Control CreateAchievementRow(string achievement)
    {
        var shift = new TranslateTransform();
        shift.Transitions =
        [
            new DoubleTransition
            {
                Property = TranslateTransform.XProperty,
                Duration = TimeSpan.FromMilliseconds(220),
                Easing = new CubicEaseOut()
            }
        ];

        var text = new TextBlock
        {
            Text = achievement,
            FontSize = 14,
            LineHeight = 20,
            FontWeight = FontWeight.Light,
            Foreground = ThemePalette.TextGray500,
            TextWrapping = TextWrapping.Wrap
        };

        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
            ColumnSpacing = 12,
            Background = Brushes.Transparent,
            RenderTransform = shift
        };

        var bullet = new Border
        {
            Width = 6,
            Height = 6,
            CornerRadius = new CornerRadius(3),
            Background = ThemePalette.BlueBulletGradient,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 7, 0, 0)
        };

        Grid.SetColumn(bullet, 0);
        Grid.SetColumn(text, 1);
        grid.Children.Add(bullet);
        grid.Children.Add(text);

        grid.PointerEntered += (_, _) =>
        {
            text.Foreground = Brushes.White;
            shift.X = 4;
        };
        grid.PointerExited += (_, _) =>
        {
            text.Foreground = ThemePalette.TextGray500;
            shift.X = 0;
        };

        return grid;
    }
}
