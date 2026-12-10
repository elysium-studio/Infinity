using Elysium.Application.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Infinity.Shell.WinUI;

public sealed class SettingsModule :
    IModule
{
    public void Register(IServiceCollection services) => services
        .AddSingleton<SettingsNavigation>()
        .AddSingleton<IDesktopOverviewSettingsNavigator>(provider => provider.GetRequiredService<SettingsNavigation>())
        .AddTransient<SettingsNavigationPathResolver>()
        .AddView(ServiceLifetime.Transient, provider => ActivatorUtilities.CreateInstance<AboutDialog>(provider))
        .AddView(ServiceLifetime.Transient, provider => ActivatorUtilities.CreateInstance<QuitDialog>(provider))
        .AddViewFor(ServiceLifetime.Transient, _ => new AboutView(),
            provider => ActivatorUtilities.CreateInstance<AboutViewModel>(provider))
        .AddViewFor(ServiceLifetime.Transient, provider => ActivatorUtilities.CreateInstance<SettingsWindow>(provider),
            provider => ActivatorUtilities.CreateInstance<SettingsViewModel>(provider))
        .AddViewFor<DesktopView, ISettingViewModel, DesktopViewModel>(ServiceLifetime.Transient, _ => new DesktopView(),
            provider => ActivatorUtilities.CreateInstance<DesktopViewModel>(provider))
        .AddViewFor<WindowsView, ISettingViewModel, WindowsViewModel>(ServiceLifetime.Transient, _ => new WindowsView(),
            provider => ActivatorUtilities.CreateInstance<WindowsViewModel>(provider));
}
