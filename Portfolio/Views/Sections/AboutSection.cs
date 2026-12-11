using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class AboutSection : UserControl
{
    private readonly Border _root;

    public AboutSection()
    {
        var profile = SiteData.Profile;

        var columns = new ResponsiveColumnPanel
        {
            SmallColumns = 1,
            MediumColumns = 2,
            LargeColumns = 2,
            ColumnSpacing = 48,
            RowSpacing = 48
        };

        // Avatar card
        Bitmap? avatarBitmap = null;
        var avatarUri = new Uri("avares://Portfolio/Assets/me.png");
        if (AssetLoader.Exists(avatarUri))
        {
            using var stream = AssetLoader.Open(avatarUri);
            avatarBitmap = new Bitmap(stream);
        }

        var avatarImage = new Image
        {
            Source = avatarBitmap,
            Stretch = Stretch.UniformToFill,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch
        };

        var avatarCard = new Border
        {
            MaxWidth = 448,
            MaxHeight = 448,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            CornerRadius = new CornerRadius(32),
            ClipToBounds = true,
            BorderBrush = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
            BorderThickness = new Thickness(1),
            Background = ThemePalette.GlassCardFill,
            Child = avatarImage
        };

        avatarCard.PointerEntered += (_, _) =>
            avatarCard.BorderBrush = new SolidColorBrush(Color.FromArgb(36, 255, 255, 255));
        avatarCard.PointerExited += (_, _) =>
            avatarCard.BorderBrush = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));

        columns.Children.Add(avatarCard);

        // Biography + stats
        var bioStack = new StackPanel
        {
            Spacing = 24,
            VerticalAlignment = VerticalAlignment.Center
        };

        foreach (var paragraph in profile.Bio)
        {
            bioStack.Children.Add(new TextBlock
            {
                Text = paragraph,
                FontSize = 18,
                LineHeight = 29,
                Foreground = ThemePalette.TextGray300,
                TextWrapping = TextWrapping.Wrap
            });
        }

        var statsGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*,*"),
            ColumnSpacing = 24,
            Margin = new Thickness(0, 24, 0, 0)
        };

        for (var i = 0; i < profile.Stats.Count; i++)
        {
            var stat = profile.Stats[i];
            var statStack = new StackPanel
            {
                Spacing = 6,
                HorizontalAlignment = HorizontalAlignment.Center,
                Children =
                {
                    new TextBlock
                    {
                        Text = stat.Value,
                        FontSize = 32,
                        FontWeight = FontWeight.Light,
                        Foreground = Brushes.White,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        TextAlignment = TextAlignment.Center
                    },
                    new TextBlock
                    {
                        Text = stat.Label.ToUpperInvariant(),
                        FontSize = 12,
                        LetterSpacing = 1.2,
                        Foreground = ThemePalette.TextGray500,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        TextAlignment = TextAlignment.Center,
                        TextWrapping = TextWrapping.Wrap
                    }
                }
            };
            Grid.SetColumn(statStack, i);
            statsGrid.Children.Add(statStack);
        }

        bioStack.Children.Add(statsGrid);
        columns.Children.Add(bioStack);

        var inner = new StackPanel
        {
            MaxWidth = 1280,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children =
            {
                UiHelpers.CreateSectionHeader("About Me"),
                columns
            }
        };

        _root = new Border
        {
            Padding = new Thickness(80, 80),
            Child = inner
        };

        Content = _root;
    }

    public void UpdateViewportWidth(double width)
    {
        var px = UiHelpers.ResolveHorizontalPadding(width);
        _root.Padding = new Thickness(px, 80);
    }
}
