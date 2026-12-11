using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class NavbarSection : UserControl
{
    private readonly Grid _desktopNavRow;
    private readonly StackPanel _mobileLinksPanel;
    private readonly Border _mobileDrawer;
    private readonly TextBlock _ownerNameText;
    private readonly Border _menuToggleBtn;
    private readonly TextBlock _menuToggleText;
    private bool _isMenuOpen;
    private bool _isDesktop = true;

    public event Action<string>? NavigateRequested;

    public NavbarSection()
    {
        var profile = SiteData.Profile;

        var logoButton = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
            Cursor = new Cursor(StandardCursorType.Hand),
            Background = Brushes.Transparent
        };
        logoButton.Children.Add(SvgVectors.CreateLogo(40));

        _ownerNameText = new TextBlock
        {
            Text = profile.Name,
            FontSize = 16,
            FontWeight = FontWeight.Normal,
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center
        };
        logoButton.Children.Add(_ownerNameText);

        logoButton.PointerEntered += (_, _) => _ownerNameText.Foreground = ThemePalette.Blue400;
        logoButton.PointerExited += (_, _) => _ownerNameText.Foreground = Brushes.White;
        logoButton.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(logoButton).Properties.IsLeftButtonPressed)
            {
                CloseMenu();
                NavigateRequested?.Invoke("#top");
            }
        };

        _desktopNavRow = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto,*"),
            Height = 64,
            MaxWidth = 1440,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        Grid.SetColumn(logoButton, 0);
        logoButton.HorizontalAlignment = HorizontalAlignment.Left;
        _desktopNavRow.Children.Add(logoButton);

        var desktopLinks = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 28,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        _mobileLinksPanel = new StackPanel
        {
            Spacing = 4,
            Margin = new Thickness(16, 8, 16, 12)
        };

        foreach (var link in SiteData.Navigation)
        {
            desktopLinks.Children.Add(CreateDesktopNavLink(link.Text, link.Href));
            _mobileLinksPanel.Children.Add(CreateMobileNavLink(link.Text, link.Href));
        }

        Grid.SetColumn(desktopLinks, 1);
        _desktopNavRow.Children.Add(desktopLinks);

        _menuToggleText = new TextBlock
        {
            Text = "Menu",
            FontSize = 14,
            FontWeight = FontWeight.Medium,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        _menuToggleBtn = new Border
        {
            Padding = new Thickness(12, 8),
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Cursor = new Cursor(StandardCursorType.Hand),
            IsVisible = false,
            Child = _menuToggleText
        };
        _menuToggleBtn.PointerEntered += (_, _) =>
            _menuToggleBtn.Background = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
        _menuToggleBtn.PointerExited += (_, _) =>
            _menuToggleBtn.Background = Brushes.Transparent;
        _menuToggleBtn.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(_menuToggleBtn).Properties.IsLeftButtonPressed)
                ToggleMenu();
        };

        Grid.SetColumn(_menuToggleBtn, 2);
        _desktopNavRow.Children.Add(_menuToggleBtn);

        var topBar = new Border
        {
            Background = ThemePalette.NavbarBackground,
            BorderBrush = ThemePalette.BorderSubtle,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(24, 0),
            Child = _desktopNavRow
        };

        _mobileDrawer = new Border
        {
            Background = ThemePalette.MobileMenuBackground,
            BorderBrush = ThemePalette.BorderSubtle,
            BorderThickness = new Thickness(0, 0, 0, 1),
            IsVisible = false,
            Child = _mobileLinksPanel
        };

        Content = new StackPanel
        {
            Spacing = 0,
            Children = { topBar, _mobileDrawer }
        };
    }

    public void UpdateViewportWidth(double width)
    {
        var desktop = width >= 768;
        if (desktop == _isDesktop)
            return;

        _isDesktop = desktop;
        _ownerNameText.IsVisible = desktop;
        _desktopNavRow.Children[1].IsVisible = desktop;
        _menuToggleBtn.IsVisible = !desktop;

        if (desktop)
            CloseMenu();
    }

    private void ToggleMenu()
    {
        _isMenuOpen = !_isMenuOpen;
        _menuToggleText.Text = _isMenuOpen ? "Close" : "Menu";
        _mobileDrawer.IsVisible = _isMenuOpen && !_isDesktop;
    }

    private void CloseMenu()
    {
        _isMenuOpen = false;
        _menuToggleText.Text = "Menu";
        _mobileDrawer.IsVisible = false;
    }

    private Control CreateDesktopNavLink(string text, string href)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = 14,
            FontWeight = FontWeight.Medium,
            Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255)),
            HorizontalAlignment = HorizontalAlignment.Center
        };

        var underline = new Border
        {
            Height = 2,
            Background = ThemePalette.Blue400,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            RenderTransformOrigin = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            RenderTransform = new ScaleTransform(0, 1),
            Margin = new Thickness(0, 4, 0, 0)
        };

        if (underline.RenderTransform is ScaleTransform st)
        {
            st.Transitions =
            [
                new DoubleTransition
                {
                    Property = ScaleTransform.ScaleXProperty,
                    Duration = TimeSpan.FromMilliseconds(250),
                    Easing = new CubicEaseOut()
                }
            ];
        }

        var container = new Border
        {
            Padding = new Thickness(12, 8),
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = new StackPanel
            {
                Spacing = 0,
                Children = { label, underline }
            }
        };

        container.PointerEntered += (_, _) =>
        {
            container.Background = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
            label.Foreground = Brushes.White;
            if (underline.RenderTransform is ScaleTransform s) s.ScaleX = 1;
        };

        container.PointerExited += (_, _) =>
        {
            container.Background = Brushes.Transparent;
            label.Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255));
            if (underline.RenderTransform is ScaleTransform s) s.ScaleX = 0;
        };

        container.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(container).Properties.IsLeftButtonPressed)
                NavigateRequested?.Invoke(href);
        };

        return container;
    }

    private Control CreateMobileNavLink(string text, string href)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = 15,
            FontWeight = FontWeight.Medium,
            Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255))
        };

        var item = new Border
        {
            Padding = new Thickness(12, 12),
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = label
        };

        item.PointerEntered += (_, _) =>
        {
            item.Background = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
            label.Foreground = Brushes.White;
        };
        item.PointerExited += (_, _) =>
        {
            item.Background = Brushes.Transparent;
            label.Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255));
        };
        item.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(item).Properties.IsLeftButtonPressed)
            {
                CloseMenu();
                NavigateRequested?.Invoke(href);
            }
        };

        return item;
    }
}
