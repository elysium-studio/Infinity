using System;
using System.Threading.Tasks;
using Elysium.Presentation.Abstractions;
using Microsoft.Extensions.Logging;
#if DEBUG
using Microsoft.UI.Dispatching;
#endif

namespace Infinity.Shell.WinUI;

internal sealed class LaunchRouter(INavigator navigator,
    Settings settings,
#if DEBUG
    DispatcherQueue dispatcher,
    DesktopOverviewConfiguration configuration,
    SettingsNavigation settingsNavigation,
#endif
    ILogger<LaunchRouter> logger)
{
    public Task RouteAsync(DesktopOverviewView overview)
    {
#if DEBUG
        if (Enum.TryParse(Environment.GetEnvironmentVariable("INFINITY_DEBUG_LEVEL"), true, out DebugLaunchLevel level))
        {
            dispatcher.TryEnqueue(() => _ = OpenDebugViewAsync(overview, level));
        }
#endif

        return settings.ShowHintOnStartup ? OpenTourAsync() : Task.CompletedTask;
    }

    private async Task OpenTourAsync()
    {
        try
        {
            await navigator.NavigateAsync(nameof(TourWindow));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to navigate to the startup tour");
        }
    }

#if DEBUG
    private async Task OpenDebugViewAsync(DesktopOverviewView overview, DebugLaunchLevel level)
    {
        switch (level)
        {
            case DebugLaunchLevel.DesktopOverviewDark:
                configuration.Backdrop = DesktopOverviewBackdrop.Dark;
                goto case DebugLaunchLevel.DesktopOverview;
            case DebugLaunchLevel.DesktopOverviewLight:
                configuration.Backdrop = DesktopOverviewBackdrop.Light;
                goto case DebugLaunchLevel.DesktopOverview;
            case DebugLaunchLevel.DesktopOverview:
            case DebugLaunchLevel.DesktopApplicationDock:
                await overview.ViewModel.OpenDesktopPreviewForDebugAsync();
                break;
            case DebugLaunchLevel.DesktopApplicationPicker:
                await overview.ViewModel.OpenDesktopPreviewForDebugAsync();
                await overview.OpenApplicationPickerForDebugAsync();
                break;
            case DebugLaunchLevel.Settings:
                await settingsNavigation.NavigateAsync();
                break;
        }
    }

    private enum DebugLaunchLevel
    {
        None,
        DesktopOverview,
        DesktopOverviewDark,
        DesktopOverviewLight,
        DesktopApplicationPicker,
        DesktopApplicationDock,
        Settings
    }
#endif
}
