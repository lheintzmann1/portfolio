using System.Runtime.InteropServices.JavaScript;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using Portfolio;
using Portfolio.Services;

internal static partial class BrowserVideoInterop
{
    [JSImport("globalThis.__syncHeroVideo")]
    public static partial void SyncHeroVideo(double scrollY, double viewportHeight);
}

internal sealed partial class Program
{
    private static Task Main(string[] args)
    {
        PlatformBridge.IsBrowserHost = true;
        PlatformBridge.SyncHeroVideoScroll = BrowserVideoInterop.SyncHeroVideo;

        return BuildAvaloniaApp()
            .WithInterFont()
            .StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}
