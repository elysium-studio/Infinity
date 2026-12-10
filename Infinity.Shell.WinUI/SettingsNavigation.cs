using System;
using System.Threading.Tasks;
using Elysium.Presentation.Abstractions;
using Elysium.UI.WinUI;
using Infinity.Platform.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace Infinity.Shell.WinUI;

internal sealed class SettingsNavigation(INavigator navigator,
    WindowRegistry windows,
    IWindowActivator windowActivator,
    ILogger<SettingsNavigation> logger) :
    IDesktopOverviewSettingsNavigator
{
    Task IDesktopOverviewSettingsNavigator.NavigateAsync() => OpenAsync();

    public async Task OpenAsync()
    {
        try
        {
            if (!windows.TryGetOpen(typeof(SettingsWindow), out Window? window))
            {
                await navigator.NavigateAsync(nameof(SettingsWindow));
                _ = windows.TryGetOpen(typeof(SettingsWindow), out window);
            }

            if (window is not null)
            {
                windowActivator.Activate(WindowNative.GetWindowHandle(window));
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to navigate to Settings");
        }
    }
}
