using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class ProjectsSection : UserControl
{
    private readonly Border _root;

    public ProjectsSection()
    {
        var grid = new ResponsiveColumnPanel
        {
            SmallColumns = 1,
            MediumColumns = 2,
            LargeColumns = 3,
            ColumnSpacing = 32,
            RowSpacing = 32
        };

        foreach (var project in SiteData.Projects)
        {
            grid.Children.Add(CreateProjectCard(project));
        }

        var inner = new StackPanel
        {
            MaxWidth = 1280,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children =
            {
                UiHelpers.CreateSectionHeader("Featured Projects"),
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

    private static GlassCard CreateProjectCard(ProjectData project)
    {
        var card = new GlassCard { HoverLift = -8 };

        var layout = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto")
        };

        var title = new TextBlock
        {
            Text = project.Title,
            FontSize = 24,
            FontWeight = FontWeight.Light,
            Foreground = Brushes.White,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 16)
        };
        Grid.SetRow(title, 0);
        layout.Children.Add(title);

        var description = new TextBlock
        {
            Text = project.Description,
            FontSize = 15,
            LineHeight = 24,
            FontWeight = FontWeight.Light,
            Foreground = ThemePalette.TextGray400,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 24)
        };
        Grid.SetRow(description, 1);
        layout.Children.Add(description);

        var tagsWrap = new WrapPanel
        {
            Margin = new Thickness(0, 0, 0, project.Buttons.Count > 0 ? 14 : 0)
        };

        foreach (var tag in project.Tags)
        {
            var colors = ThemePalette.ResolveTagColors(tag);
            tagsWrap.Children.Add(new Border
            {
                Background = colors.Background,
                BorderBrush = colors.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(16, 6),
                Margin = new Thickness(0, 0, 10, 10),
                Child = new TextBlock
                {
                    Text = tag,
                    FontSize = 12,
                    FontWeight = FontWeight.Light,
                    LetterSpacing = 0.4,
                    Foreground = colors.Foreground
                }
            });
        }

        Grid.SetRow(tagsWrap, 2);
        layout.Children.Add(tagsWrap);

        if (project.Buttons.Count > 0)
        {
            var buttonsGrid = new Grid
            {
                ColumnSpacing = 12
            };
            for (var i = 0; i < project.Buttons.Count; i++)
            {
                buttonsGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                var button = project.Buttons[i];
                var url = button.Url;
                var pill = UiHelpers.CreatePillButton(button.Label, button.Primary, () => UiHelpers.OpenUri(card, url));
                Grid.SetColumn(pill, i);
                buttonsGrid.Children.Add(pill);
            }

            Grid.SetRow(buttonsGrid, 3);
            layout.Children.Add(buttonsGrid);
        }

        card.Child = layout;
        return card;
    }

    public void UpdateViewportWidth(double width)
    {
        var px = UiHelpers.ResolveHorizontalPadding(width);
        _root.Padding = new Thickness(px, 80);
    }
}
