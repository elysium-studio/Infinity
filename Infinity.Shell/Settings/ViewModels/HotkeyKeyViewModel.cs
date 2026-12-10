using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Presentation;

namespace Infinity.Shell;

public sealed class HotkeyKeyViewModel(IServiceProvider provider,
    IServiceFactory factory,
    IMessenger messenger,
    IDisposer disposer,
    ScrollModifierKeyLabel label) :
    ObservableViewModel(provider, factory, messenger, disposer)
{
    public string Text => label.Text;

    public string? ToolTip => label.ToolTip;
}
