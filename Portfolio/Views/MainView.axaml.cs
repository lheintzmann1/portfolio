using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Portfolio.Controls;
using Portfolio.Services;
using Portfolio.Styles;
using Portfolio.Views.Sections;

namespace Portfolio.Views;

public partial class MainView : UserControl
{
    private readonly ScrollViewer _scrollViewer;
    private readonly StackPanel _contentStack;
    private readonly NavbarSection _navbar;
    private readonly HeroSection _hero;
    private readonly AboutSection _about;
    private readonly SkillsSection _skills;
    private readonly ProjectsSection _projects;
    private readonly ExperienceSection _experience;
    private readonly ContactSection _contact;

    private int _scrollAnimToken;

    public MainView()
    {
        InitializeComponent();

        _navbar = new NavbarSection
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        _navbar.NavigateRequested += ScrollToSection;

        _hero = new HeroSection();
        _about = new AboutSection();
        _skills = new SkillsSection();
        _projects = new ProjectsSection();
        _experience = new ExperienceSection();
        _contact = new ContactSection();

        _contentStack = new StackPanel
        {
            Spacing = 0,
            Children =
            {
                _hero,
                _about,
                _skills,
                _projects,
                _experience,
                _contact
            }
        };

        _scrollViewer = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Background = Brushes.Transparent,
            Content = _contentStack
        };

        _scrollViewer.ScrollChanged += (_, _) => SyncVideo();

        var starfield = new StarfieldControl
        {
            StarCount = 360,
            ShootingStarCount = 3,
            StarOpacity = 0.6,
            SpeedMultiplier = 1.0
        };

        Content = new Grid
        {
            Background = PlatformBridge.IsBrowserHost ? Brushes.Transparent : ThemePalette.PageBackground,
            Children =
            {
                starfield,
                _scrollViewer,
                _navbar
            }
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (PlatformBridge.IsBrowserHost && TopLevel.GetTopLevel(this) is { } topLevel)
        {
            topLevel.Background = Brushes.Transparent;
            topLevel.TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
            // The browser backend reports no transparency support, so TopLevel paints
            // TransparencyBackgroundFallback (Fluent's opaque #202020) on its
            // PART_TransparencyFallback border, hiding the HTML blackhole video behind the
            // canvas. TopLevel only copies that brush onto the border in OnApplyTemplate,
            // which has already run by now: set the property for any future re-template,
            // and clear the border that is already there.
            topLevel.TransparencyBackgroundFallback = Brushes.Transparent;
            foreach (var border in topLevel.GetVisualDescendants().OfType<Border>())
            {
                if (border.Name == "PART_TransparencyFallback")
                    border.Background = null;
            }
        }
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        var width = e.NewSize.Width;
        var height = e.NewSize.Height;
        if (width <= 0 || height <= 0)
            return;

        _navbar.UpdateViewportWidth(width);
        _hero.UpdateViewportSize(width, height);
        _about.UpdateViewportWidth(width);
        _skills.UpdateViewportWidth(width);
        _projects.UpdateViewportWidth(width);
        _experience.UpdateViewportWidth(width);
        _contact.UpdateViewportWidth(width);
        SyncVideo();
    }

    private void SyncVideo()
    {
        PlatformBridge.SyncHeroVideoScroll?.Invoke(_scrollViewer.Offset.Y, Bounds.Height);
    }

    private void ScrollToSection(string href)
    {
        double targetY = 0;
        Control? target = href switch
        {
            "#about" => _about,
            "#skills" => _skills,
            "#projects" => _projects,
            "#experience" => _experience,
            "#contact" => _contact,
            _ => null
        };

        if (target is not null)
        {
            var pt = target.TranslatePoint(new Point(0, 0), _contentStack);
            if (pt.HasValue)
                targetY = Math.Max(0, pt.Value.Y);
        }

        AnimateScrollTo(targetY);
    }

    private void AnimateScrollTo(double targetY)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var startY = _scrollViewer.Offset.Y;
        var maxScroll = Math.Max(0, _scrollViewer.Extent.Height - _scrollViewer.Viewport.Height);
        targetY = Math.Clamp(targetY, 0, maxScroll);

        if (topLevel is null || Math.Abs(targetY - startY) < 1)
        {
            _scrollViewer.Offset = new Vector(_scrollViewer.Offset.X, targetY);
            return;
        }

        var token = ++_scrollAnimToken;
        TimeSpan? startTime = null;
        const double durationMs = 480.0;

        void Step(TimeSpan elapsed)
        {
            if (token != _scrollAnimToken)
                return;

            startTime ??= elapsed;
            var t = Math.Clamp((elapsed - startTime.Value).TotalMilliseconds / durationMs, 0.0, 1.0);
            // Smooth cubic ease-in-out
            var eased = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
            var nextY = startY + (targetY - startY) * eased;
            _scrollViewer.Offset = new Vector(_scrollViewer.Offset.X, nextY);

            if (t < 1.0)
                topLevel.RequestAnimationFrame(Step);
        }

        topLevel.RequestAnimationFrame(Step);
    }
}
