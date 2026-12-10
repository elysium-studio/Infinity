using System;
using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Application.DependencyInjection;
using Elysium.Presentation;
using Elysium.Presentation.Abstractions;
using Elysium.UI.WinUI;
using Infinity.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NavigationCompletedEventArgs = Infinity.Application.Abstractions.NavigationCompletedEventArgs;
using NavigationStartedEventArgs = Infinity.Application.Abstractions.NavigationStartedEventArgs;

namespace Infinity.Shell.WinUI;

public sealed class NavigationModule :
    IModule
{
    public void Register(IServiceCollection services) => services
        .AddSingleton<IViewModelFactory>(provider => new ViewModelFactory((key, viewModelArgs) =>
        {
            key = GetViewKey(key);
            Type? type = provider.GetKeyedService<ViewDescriptor>(key)?.ViewModelType;
            if (type is null)
            {
                return null;
            }

            if (viewModelArgs is { Length: > 0 })
            {
                return provider.GetRequiredService<IServiceFactory>().Create(type, viewModelArgs);
            }

            return provider.GetRequiredKeyedService(type, key);
        }))
        .AddSingleton<IViewFactory>(provider => new ViewFactory((key, viewArgs) =>
        {
            key = GetViewKey(key);
            Type? type = provider.GetKeyedService<ViewDescriptor>(key)?.ViewType;
            if (type is null)
            {
                return null;
            }

            if (viewArgs is { Length: > 0 })
            {
                return provider.GetRequiredService<IServiceFactory>().Create(type, viewArgs);
            }

            return provider.GetKeyedService(type, key);
        }))
        .AddServiceFactory()
        .AddSingleton<WindowRegistry>()
        .AddKeyedSingleton<INavigationHandler, WindowHandler>(typeof(Window))
        .AddKeyedSingleton<INavigationHandler, ContentDialogHandler>(typeof(ContentDialog))
        .AddKeyedSingleton<INavigationHandler, PopupHandler>(typeof(Popup))
        .Subscribe<IWindowNavigationCoordinator>((provider, coordinator) =>
        {
            IMessenger messenger = provider.GetRequiredService<IMessenger>();
            void HandleNavigationStarted(object? sender, NavigationStartedEventArgs args) => messenger.Send(args);
            void HandleNavigationCompleted(object? sender, EventArgs args) => messenger.Send(new NavigationCompletedEventArgs());
            void HandleWindowActivationRequested(object? sender, EventArgs args) => messenger.Send(new WindowActivationRequestedEventArgs());

            coordinator.NavigationStarted += HandleNavigationStarted;
            coordinator.NavigationCompleted += HandleNavigationCompleted;
            coordinator.WindowActivationRequested += HandleWindowActivationRequested;

            return () =>
            {
                coordinator.NavigationStarted -= HandleNavigationStarted;
                coordinator.NavigationCompleted -= HandleNavigationCompleted;
                coordinator.WindowActivationRequested -= HandleWindowActivationRequested;
            };
        });

    private static string GetViewKey(string key) => key.EndsWith("ViewModel", StringComparison.Ordinal) ? key[..^"ViewModel".Length] : key;
}
