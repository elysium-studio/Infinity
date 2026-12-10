using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.UI.Controls.WinUI;
using Infinity.Application.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using IApplicationLifetime = Elysium.Application.Abstractions.IApplicationLifetime;

namespace Infinity.Shell.WinUI;

internal sealed partial class InfinityTray(Settings settings,
    IMessenger messenger,
    DispatcherQueue dispatcher,
    SettingsNavigation navigation,
    ITextLocalizer text,
    IApplicationLifetime lifetime) :
    IHostedService,
    IRecipient<OptionsChangedEventArgs<Settings>>,
    IDisposable
{
    private NotifyIcon? icon;

    private volatile bool isStarted;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        messenger.Register<OptionsChangedEventArgs<Settings>>(this);
        isStarted = true;
        UpdateVisibility(settings.ShowInSystemTray);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        isStarted = false;
        messenger.Unregister<OptionsChangedEventArgs<Settings>>(this);
        UpdateVisibility(false);
        return Task.CompletedTask;
    }

    public void Receive(OptionsChangedEventArgs<Settings> message) => UpdateVisibility(message.Options.ShowInSystemTray);

    private void UpdateVisibility(bool visible)
    {
        if (dispatcher.HasThreadAccess)
        {
            ApplyVisibility(visible);
        }
        else
        {
            _ = dispatcher.TryEnqueue(() => ApplyVisibility(visible));
        }
    }

    private void ApplyVisibility(bool visible)
    {
        if (!visible || !isStarted)
        {
            RemoveIcon();
            return;
        }

        if (icon is not null)
        {
            return;
        }

        MenuFlyout menu = new();
        MenuFlyoutItem openSettings = new() { Text = text.GetText("SettingsTitleBar/Title") };
        openSettings.Click += async (_, _) => await navigation.NavigateAsync();
        MenuFlyoutItem quit = new() { Text = text.GetText("QuitInfinityNavigationItem/Content") };
        quit.Click += async (_, _) => await lifetime.ExitAsync();
        menu.Items.Add(openSettings);
        menu.Items.Add(quit);

        icon = new()
        {
            IconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Infinity.ico"),
            ToolTipText = "Infinity",
            RightClickMenuFlyout = menu,
            IsVisible = true
        };
        icon.LeftClicked += async (_, _) => await navigation.NavigateAsync();
    }

    private void RemoveIcon()
    {
        icon?.Dispose();
        icon = null;
    }

    public void Dispose()
    {
        isStarted = false;
        messenger.Unregister<OptionsChangedEventArgs<Settings>>(this);
        RemoveIcon();
    }
}
