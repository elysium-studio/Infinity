using CommunityToolkit.Mvvm.Messaging;
using Elysium.Application.Abstractions;
using Elysium.Presentation;

namespace Infinity.Shell;

public sealed partial class ShowInSystemTrayViewModel(IServiceProvider provider,
    IServiceFactory factory,
    IMessenger messenger,
    IDisposer disposer,
    IDispatcher dispatcher,
    Settings settings,
    IWritableOptions<Settings> writer) :
    ObservableReadWriteViewModel<Settings, bool>(provider, factory, messenger, disposer, dispatcher, settings, writer,
        options => options.ShowInSystemTray, (options, value) => options.ShowInSystemTray = value),
    IWindowsViewModel;
