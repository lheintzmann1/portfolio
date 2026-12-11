using System;

namespace Portfolio.Services;

/// <summary>
/// Platform hook registered by Portfolio.Browser to sync the HTML blackhole video layer
/// with Avalonia's ScrollViewer position and viewport height.
/// </summary>
public static class PlatformBridge
{
    public static Action<double, double>? SyncHeroVideoScroll { get; set; }
    public static bool IsBrowserHost { get; set; }
}
