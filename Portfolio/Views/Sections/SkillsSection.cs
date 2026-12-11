using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class SkillsSection : UserControl
{
    private readonly Border _root;

    public SkillsSection()
    {
        var grid = new ResponsiveColumnPanel
        {
            SmallColumns = 1,
            MediumColumns = 2,
            LargeColumns = 3,
            ColumnSpacing = 32,
            RowSpacing = 32
        };

        foreach (var category in SiteData.Skills)
        {
            var list = new StackPanel { Spacing = 12 };
            foreach (var skill in category.Skills)
            {
                list.Children.Add(CreateSkillRow(skill));
            }

            grid.Children.Add(new GlassCard
            {
                HoverLift = -4,
                Child = new StackPanel
                {
                    Spacing = 0,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = category.Title,
                            FontSize = 24,
                            FontWeight = FontWeight.Light,
                            Foreground = Brushes.White,
                            Margin = new Thickness(0, 0, 0, 24)
                        },
                        list
                    }
                }
            });
        }

        var inner = new StackPanel
        {
            MaxWidth = 1280,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children =
            {
                UiHelpers.CreateSectionHeader("Skills & Technologies"),
                grid
            }
        };

        _root = new Border
        {
            Padding = new Thickness(80, 80),
            Child = inner
        };

        Content = _root;
    }

    private static Control CreateSkillRow(string skill)
    {
        var shift = new TranslateTransform();
        shift.Transitions =
        [
            new DoubleTransition
            {
                Property = TranslateTransform.XProperty,
                Duration = System.TimeSpan.FromMilliseconds(220),
                Easing = new CubicEaseOut()
            }
        ];

        var label = new TextBlock
        {
            Text = skill,
            FontSize = 15,
            FontWeight = FontWeight.Light,
            Foreground = ThemePalette.TextGray400,
            VerticalAlignment = VerticalAlignment.Center
        };

        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 16,
            Background = Brushes.Transparent,
            RenderTransform = shift,
            Children =
            {
                new Border
                {
                    Width = 6,
                    Height = 6,
                    CornerRadius = new CornerRadius(3),
                    Background = ThemePalette.BulletGradient,
                    VerticalAlignment = VerticalAlignment.Center
                },
                label
            }
        };

        row.PointerEntered += (_, _) =>
        {
            label.Foreground = Brushes.White;
            shift.X = 4;
        };
        row.PointerExited += (_, _) =>
        {
            label.Foreground = ThemePalette.TextGray400;
            shift.X = 0;
        };

        return row;
    }

    public void UpdateViewportWidth(double width)
    {
        var px = UiHelpers.ResolveHorizontalPadding(width);
        _root.Padding = new Thickness(px, 80);
    }
}
