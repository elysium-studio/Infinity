using System;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Application.DependencyInjection;
using Elysium.Platform.Abstractions;
using Infinity.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Windowing;

namespace Infinity.Shell.WinUI;

public sealed class ConfigurationModule :
    IModule
{
    public void Register(IServiceCollection services)
    {
        WritableOptionsBuilder<Settings> builder = new(services, "Settings", "settings.dat");
        builder.WithJsonOptions(new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                TypeInfoResolverChain = { SettingsJsonContext.Default }
            })
            .UseJson()
            .WithChangeHandler((provider, settings, _) => provider.GetRequiredService<IMessenger>().Send(new OptionsChangedEventArgs<Settings>(settings)))
            .WithChangeHandler((provider, settings, _) => provider.GetRequiredService<ScrollerConfiguration>().PixelsPerScrollNotch = settings.ScrollSpeed.ToPixelsPerNotch())
            .WithChangeHandler((provider, settings, _) => provider.GetRequiredService<IModifierKeyState>().SetKeys(settings.ScrollModifierKeys))
            .WithAsyncChangeHandler((provider, settings, _) => ApplyStartupSettingAsync(provider.GetRequiredService<IStartupManager>(), settings.StartWithWindows))
            .WithChangeHandler((provider, settings, _) => ApplyPageLimit(settings, provider.GetRequiredService<IPager>(), provider.GetRequiredService<IPanState>()))
            .WithChangeHandler((provider, settings, _) => provider.GetRequiredService<DesktopOverviewDragScrollerConfiguration>().SpeedLevel = settings.DragScrollSpeed)
            .WithChangeHandler((provider, settings, _) => ApplyOverviewSettings(settings, provider.GetRequiredService<DesktopOverviewConfiguration>()));

        services.AddSingleton(provider => new ScrollerConfiguration { PixelsPerScrollNotch = provider.GetRequiredService<Settings>().ScrollSpeed.ToPixelsPerNotch() })
            .AddSingleton(provider => new DesktopOverviewDragScrollerConfiguration { SpeedLevel = provider.GetRequiredService<Settings>().DragScrollSpeed })
            .AddSingleton(provider =>
            {
                DesktopOverviewConfiguration configuration = new();
                ApplyOverviewSettings(provider.GetRequiredService<Settings>(), configuration);
                return configuration;
            })
            .AddSingleton<Func<ScrollerConfiguration>>(provider => provider.GetRequiredService<ScrollerConfiguration>)
            .AddSingleton<Func<DesktopOverviewDragScrollerConfiguration>>(provider => provider.GetRequiredService<DesktopOverviewDragScrollerConfiguration>)
            .AddSingleton<IConfiguration>(provider => new ConfigurationBuilder()
                .SetBasePath(provider.GetRequiredService<IHostEnvironment>().ContentRootPath)
                .AddJsonFile("settings.dat", optional: true, reloadOnChange: true)
                .Build());
    }

    private static async Task ApplyStartupSettingAsync(IStartupManager startupManager, bool enabled)
    {
        if (enabled)
        {
            await startupManager.EnableAsync();
        }
        else
        {
            await startupManager.DisableAsync();
        }
    }

    private static void ApplyPageLimit(Settings settings, IPager pager, IPanState panState)
    {
        int? maxPages = settings.VirtualPagesMode == VirtualPagesMode.Fixed ? (int?)settings.VirtualPagesCount : null;
        pager.SetMaxPages(maxPages);
        panState.SetMaxOffset(maxPages.HasValue ? (maxPages.Value - 1) * (double)DisplayArea.Primary.WorkArea.Width : double.MaxValue);
    }

    private static void ApplyOverviewSettings(Settings settings, DesktopOverviewConfiguration configuration)
    {
        configuration.Backdrop = settings.OverviewBackdrop;
        configuration.IsEdgeScrollingEnabled = settings.EnableOverviewEdgeScrolling;
        configuration.IsMonitorSpanningEnabled = settings.SpanCompatibleDisplays;
        configuration.IsSnapAssistanceEnabled = settings.EnableSnapAssistance;
        configuration.ShowApplicationDock = settings.ShowOverviewApplicationDock;
        configuration.ShowKeyboardShortcutButton = settings.ShowOverviewKeyboardShortcutButton;
        configuration.ShowClock = settings.ShowOverviewClock;
        configuration.ShowPageHeaders = settings.ShowOverviewPageHeaders;
        configuration.ShowSearchBox = settings.ShowOverviewSearchBox;
        configuration.SearchWindowContents = settings.SearchWindowContents;
    }
}
