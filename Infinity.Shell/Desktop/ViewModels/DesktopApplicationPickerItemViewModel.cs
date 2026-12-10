using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Infinity.Platform.Abstractions;

namespace Infinity.Shell;

public sealed class DesktopApplicationPickerItemViewModel(IServiceProvider provider,
    IServiceFactory factory,
    IMessenger messenger,
    IDisposer disposer,
    LaunchableApplication application) :
    DesktopApplicationItemViewModel(provider, factory, messenger, disposer, application)
{
}
