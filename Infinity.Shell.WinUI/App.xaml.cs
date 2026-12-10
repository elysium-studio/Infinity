#if DEBUG
using System.Diagnostics;
#endif
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace Infinity.Shell.WinUI;

public sealed partial class App
{
    private readonly ShellSession session;

    internal App(ShellSession session)
    {
        this.session = session;

        InitializeComponent();
#if DEBUG
        UnhandledException += (_, args) => Debug.WriteLine(args.Exception);
#endif
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args) =>
        session.Start(DispatcherQueue.GetForCurrentThread(),
            flush => UnhandledException += (_, args) => flush(args.Exception),
            Exit);
}
