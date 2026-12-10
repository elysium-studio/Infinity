using System;
using System.IO;
using Elysium.Application.Abstractions;
using Elysium.Application.DependencyInjection;
using Infinity.Application.DependencyInjection;
using Infinity.Platform.Windows;
using Infinity.Platform.Windows.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Dispatching;
using IApplicationLifetime = Elysium.Application.Abstractions.IApplicationLifetime;

namespace Infinity.Shell.WinUI;

internal static class ShellHost
{
    public static IHost Build(DispatcherQueue dispatcher,
        Action<Action<Exception?>> registerExceptionHandler,
        IApplicationLifetime lifetime,
        InstanceActivation activation)
    {
        string applicationData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Infinity");

        return Host.CreateDefaultBuilder()
            .UseWritableContentRoot(applicationData)
            .ConfigureServices(services => services
                .AddSingleton(lifetime)
                .AddSingleton(activation)
                .AddSingleton<LaunchRouter>()
                .AddInfinityApplication()
                .AddInfinityPlatform()
                .AddApplication()
                .AddPresentation()
                .AddModules(new ApplicationModule(applicationData, dispatcher, registerExceptionHandler),
                    new ConfigurationModule(),
                    new LocalizationModule(),
                    new NavigationModule(),
                    new DesktopSettingsModule(),
                    new DesktopModule(),
                    new ShellModule(),
                    new SettingsModule(),
                    new TourModule(),
                    new UpdateModule(),
                    new WindowsSettingsModule(),
                    new WindowingModule())
                .AddHostedService<TrayController>()
                .AddHostedService<SettingsActivationService>())
            .Build();
    }
}
