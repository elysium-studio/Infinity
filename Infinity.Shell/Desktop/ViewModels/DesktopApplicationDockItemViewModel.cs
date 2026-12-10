using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Infinity.Platform.Abstractions;

namespace Infinity.Shell;

public sealed class DesktopApplicationDockItemViewModel(IServiceProvider provider,
    IServiceFactory factory,
    IMessenger messenger,
    IDisposer disposer,
    LaunchableApplication application,
    DesktopApplicationDockSource source) :
    DesktopApplicationItemViewModel(provider, factory, messenger, disposer, application)
{
    public DesktopApplicationDockSource Source { get; } = source;

    public bool CanUnpin => Source == DesktopApplicationDockSource.Infinity;
}
