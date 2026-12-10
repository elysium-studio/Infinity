using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Presentation;

namespace Infinity.Shell;

public sealed class SettingsBreadcrumbViewModel(IServiceProvider provider,
    IServiceFactory factory,
    IMessenger messenger,
    IDisposer disposer,
    string title) :
    ObservableViewModel(provider, factory, messenger, disposer)
{
    public string Title { get; } = title;
}
