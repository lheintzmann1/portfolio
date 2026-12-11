using System.Collections.Generic;

namespace Portfolio.Models;

public sealed record Stat(string Value, string Label);

public sealed record ProfileData(
    string Name,
    string Initials,
    string Role,
    string Headline,
    string Intro,
    IReadOnlyList<string> Bio,
    IReadOnlyList<Stat> Stats,
    ushort CopyrightYear);

public sealed record ContactInfo(string Label, string Value, string Href);

public sealed record SocialLink(string Name, string Url);

public sealed record ContactData(
    string Intro,
    string FormAction,
    IReadOnlyList<ContactInfo> Info,
    IReadOnlyList<SocialLink> SocialLinks);

public sealed record SkillCategory(string Title, IReadOnlyList<string> Skills);

public sealed record ExperienceEntry(
    string Position,
    string Company,
    string Period,
    string Marker,
    string? Status,
    string Description,
    IReadOnlyList<string> Achievements,
    string Align,
    IReadOnlyList<ExperienceEntry> Nested);

public sealed record NavLink(string Href, string Text);

public sealed record ProjectButton(string Label, string Url, bool Primary);

public sealed record ProjectData(
    string Title,
    string Description,
    IReadOnlyList<string> Tags,
    IReadOnlyList<ProjectButton> Buttons);

public sealed record LanguageColor(string BgClass, string TextClass);
