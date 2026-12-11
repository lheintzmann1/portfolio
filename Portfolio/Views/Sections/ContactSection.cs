using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Portfolio.Controls;
using Portfolio.Data;
using Portfolio.Styles;

namespace Portfolio.Views.Sections;

public sealed class ContactSection : UserControl
{
    private static readonly HttpClient Http = new();

    private readonly Border _sectionRoot;
    private readonly TextBox _nameBox;
    private readonly TextBox _emailBox;
    private readonly TextBox _messageBox;
    private readonly TextBlock _statusText;
    private readonly Border _submitButton;
    private readonly TextBlock _submitLabel;
    private bool _isSubmitting;

    public ContactSection()
    {
        var contact = SiteData.Contact;
        var profile = SiteData.Profile;

        var columns = new ResponsiveColumnPanel
        {
            SmallColumns = 1,
            MediumColumns = 2,
            LargeColumns = 2,
            ColumnSpacing = 48,
            RowSpacing = 48
        };

        // Left: Contact info & social links
        var infoStack = new StackPanel { Spacing = 24 };
        infoStack.Children.Add(new TextBlock
        {
            Text = "Contact Information",
            FontSize = 24,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.White
        });

        foreach (var info in contact.Info)
        {
            var valueText = new TextBlock
            {
                Text = info.Value,
                FontSize = 18,
                Foreground = Brushes.White
            };

            var entryPanel = new StackPanel
            {
                Spacing = 4,
                Background = Brushes.Transparent,
                Children =
                {
                    new TextBlock
                    {
                        Text = info.Label,
                        FontSize = 14,
                        Foreground = ThemePalette.TextGray500
                    },
                    valueText
                }
            };

            if (!string.IsNullOrWhiteSpace(info.Href) && info.Href != "#")
            {
                var href = info.Href;
                entryPanel.Cursor = new Cursor(StandardCursorType.Hand);
                entryPanel.PointerEntered += (_, _) => valueText.Foreground = ThemePalette.Blue400;
                entryPanel.PointerExited += (_, _) => valueText.Foreground = Brushes.White;
                entryPanel.PointerPressed += (_, e) =>
                {
                    if (e.GetCurrentPoint(entryPanel).Properties.IsLeftButtonPressed)
                        UiHelpers.OpenUri(this, href);
                };
            }

            infoStack.Children.Add(entryPanel);
        }

        var socialWrap = new WrapPanel();
        foreach (var link in contact.SocialLinks)
        {
            var url = link.Url;
            var pill = CreateSocialPill(link.Name, () => UiHelpers.OpenUri(this, url));
            pill.Margin = new Thickness(0, 0, 12, 12);
            socialWrap.Children.Add(pill);
        }

        infoStack.Children.Add(new StackPanel
        {
            Spacing = 16,
            Margin = new Thickness(0, 16, 0, 0),
            Children =
            {
                new TextBlock
                {
                    Text = "Social Links",
                    FontSize = 20,
                    FontWeight = FontWeight.SemiBold,
                    Foreground = Brushes.White
                },
                socialWrap
            }
        });

        columns.Children.Add(infoStack);

        // Right: Contact form
        _nameBox = CreateFormInput("Your name");
        _emailBox = CreateFormInput("your.email@example.com");
        _messageBox = CreateFormInput("Your message...", multiline: true);

        _statusText = new TextBlock
        {
            FontSize = 14,
            TextWrapping = TextWrapping.Wrap,
            IsVisible = false
        };

        _submitLabel = new TextBlock
        {
            Text = "Send Message",
            FontSize = 15,
            FontWeight = FontWeight.Medium,
            Foreground = Brushes.Black,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        _submitButton = new Border
        {
            Background = Brushes.White,
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(24, 16),
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = _submitLabel
        };

        _submitButton.PointerEntered += (_, _) =>
        {
            if (!_isSubmitting)
            {
                _submitButton.Background = ThemePalette.Blue400;
                _submitLabel.Foreground = Brushes.White;
            }
        };
        _submitButton.PointerExited += (_, _) =>
        {
            _submitButton.Background = Brushes.White;
            _submitLabel.Foreground = Brushes.Black;
        };
        _submitButton.PointerPressed += async (_, e) =>
        {
            if (e.GetCurrentPoint(_submitButton).Properties.IsLeftButtonPressed)
                await SubmitFormAsync(contact.FormAction);
        };

        var formCard = new Border
        {
            Background = ThemePalette.GlassCardFill,
            BorderBrush = ThemePalette.CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(32),
            Padding = new Thickness(40),
            Child = new StackPanel
            {
                Spacing = 24,
                Children =
                {
                    WrapField("Name", _nameBox),
                    WrapField("Email", _emailBox),
                    WrapField("Message", _messageBox),
                    _statusText,
                    _submitButton
                }
            }
        };

        columns.Children.Add(formCard);

        var sectionInner = new StackPanel
        {
            MaxWidth = 1152,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children =
            {
                UiHelpers.CreateSectionHeader("Get In Touch", contact.Intro),
                columns
            }
        };

        _sectionRoot = new Border
        {
            Padding = new Thickness(80, 80),
            Child = sectionInner
        };

        var footer = new Border
        {
            BorderBrush = ThemePalette.BorderSubtle,
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(32, 32),
            Child = new TextBlock
            {
                Text = $"© {profile.CopyrightYear} {profile.Name}. All rights reserved.",
                FontSize = 14,
                Foreground = ThemePalette.TextGray400,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center
            }
        };

        Content = new StackPanel
        {
            Spacing = 0,
            Children = { _sectionRoot, footer }
        };
    }

    public void UpdateViewportWidth(double width)
    {
        var px = UiHelpers.ResolveHorizontalPadding(width);
        _sectionRoot.Padding = new Thickness(px, 80);
    }

    private static Control WrapField(string label, Control input) => new StackPanel
    {
        Spacing = 12,
        Children =
        {
            new TextBlock
            {
                Text = label,
                FontSize = 14,
                FontWeight = FontWeight.Light,
                LetterSpacing = 0.4,
                Foreground = Brushes.White
            },
            input
        }
    };

    private static TextBox CreateFormInput(string watermark, bool multiline = false)
    {
        var box = new TextBox
        {
            PlaceholderText = watermark,
            Foreground = Brushes.White,
            CaretBrush = Brushes.White,
            Background = new SolidColorBrush(Color.FromArgb(10, 255, 255, 255)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16),
            Padding = new Thickness(20, 16),
            FontSize = 15,
            FontWeight = FontWeight.Light,
            AcceptsReturn = multiline,
            TextWrapping = multiline ? TextWrapping.Wrap : TextWrapping.NoWrap,
            MinHeight = multiline ? 136 : 54
        };

        return box;
    }

    private static Border CreateSocialPill(string label, Action onClick)
    {
        var defaultBg = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
        var hoverBg = new SolidColorBrush(Color.FromArgb(51, 255, 255, 255));

        var pill = new Border
        {
            Background = defaultBg,
            BorderBrush = new SolidColorBrush(Color.FromArgb(51, 255, 255, 255)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(24, 10),
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = new TextBlock
            {
                Text = label,
                FontSize = 14,
                FontWeight = FontWeight.Medium,
                Foreground = Brushes.White
            }
        };

        pill.PointerEntered += (_, _) => pill.Background = hoverBg;
        pill.PointerExited += (_, _) => pill.Background = defaultBg;
        pill.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(pill).Properties.IsLeftButtonPressed)
                onClick();
        };

        return pill;
    }

    private async Task SubmitFormAsync(string formAction)
    {
        if (_isSubmitting)
            return;

        if (string.IsNullOrWhiteSpace(formAction))
        {
            ShowStatus("The contact form is not configured. Please reach out through GitHub or LinkedIn.", isError: false);
            return;
        }

        var name = _nameBox.Text?.Trim() ?? string.Empty;
        var email = _emailBox.Text?.Trim() ?? string.Empty;
        var message = _messageBox.Text?.Trim() ?? string.Empty;

        if (name.Length == 0 || email.Length == 0 || !email.Contains('@') || message.Length == 0)
        {
            ShowStatus("Please fill in your name, a valid email address, and a message.", isError: true);
            return;
        }

        _isSubmitting = true;
        _submitLabel.Text = "Sending...";
        ShowStatus("Sending your message...", isError: false);

        try
        {
            var ajaxUrl = formAction.Contains("/ajax/", StringComparison.OrdinalIgnoreCase)
                ? formAction
                : formAction.Replace("formsubmit.co/", "formsubmit.co/ajax/", StringComparison.OrdinalIgnoreCase);

            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["name"] = name,
                ["email"] = email,
                ["message"] = message,
                ["_captcha"] = "false",
                ["_subject"] = "New Portfolio Contact Form Submission",
                ["_template"] = "table"
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, ajaxUrl)
            {
                Content = content
            };
            request.Headers.Accept.ParseAdd("application/json");

            using var response = await Http.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                _nameBox.Text = string.Empty;
                _emailBox.Text = string.Empty;
                _messageBox.Text = string.Empty;
                ShowStatus("Message sent! Thank you for reaching out.", isError: false);
            }
            else
            {
                ShowStatus("Unable to send your message. Please reach out through GitHub or LinkedIn.", isError: true);
            }
        }
        catch
        {
            ShowStatus("Network error while sending your message. Please reach out through GitHub or LinkedIn.", isError: true);
        }
        finally
        {
            _isSubmitting = false;
            _submitLabel.Text = "Send Message";
        }
    }

    private void ShowStatus(string text, bool isError)
    {
        _statusText.Text = text;
        _statusText.Foreground = isError
            ? new SolidColorBrush(Color.Parse("#FCA5A5"))
            : ThemePalette.Blue300;
        _statusText.IsVisible = true;
    }
}
