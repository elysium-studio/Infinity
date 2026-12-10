using System;
using System.Diagnostics;
using Elysium.Platform.Windows;
using Infinity.Platform.Windows;
using Velopack;
using XamlApplication = Microsoft.UI.Xaml.Application;

namespace Infinity.Shell.WinUI;

public static class Start
{
    [STAThread]
    public static void Main(string[] args)
    {
        using Process process = Process.GetCurrentProcess();
        InstanceActivation activation = new($"ElysiumStudio.Infinity.Settings.{process.SessionId}.{Environment.UserName}");
        using SingleInstanceGuard? instanceGuard = SingleInstanceGuard.TryAcquire($"{Environment.UserName}.Infinity");
        if (instanceGuard is null)
        {
            if (!Array.Exists(args, argument => argument.StartsWith("--veloapp-", StringComparison.Ordinal)))
            {
                _ = activation.TryForward();
            }

            return;
        }

        if (!PackageIdentity.IsPackaged)
        {
            VelopackApp.Build().OnBeforeUninstallFastCallback(UninstallCleanup.Run).Run();
        }

        XamlApplication.Start(context => { _ = new App(new ShellSession(activation)); });
    }
}
