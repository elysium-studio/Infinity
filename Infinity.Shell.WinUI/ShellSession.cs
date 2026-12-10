using System;
using System.Threading;
using System.Threading.Tasks;
using Elysium.Application;
using Elysium.UI.WinUI;
using Infinity.Platform.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;

namespace Infinity.Shell.WinUI;

internal sealed class ShellSession(InstanceActivation activation)
{
    private readonly Lock shutdownLock = new();

    private DispatcherQueue? dispatcherQueue;

    private Action? exit;

    private IHost? host;

    private Task? shutdownTask;

    private Task? startupNavigationTask;

    public void Start(DispatcherQueue dispatcher,
        Action<Action<Exception?>> registerExceptionHandler,
        Action exit)
    {
        dispatcherQueue = dispatcher;
        this.exit = exit;

        IHost? startingHost = null;
        ILogger<ShellSession>? logger = null;
        try
        {
            startingHost = ShellHost.Build(dispatcher, registerExceptionHandler, new ApplicationLifetime(ShutdownAsync), activation);
            host = startingHost;
            IServiceProvider services = startingHost.Services;
            logger = services.GetRequiredService<ILogger<ShellSession>>();

            ViewExtension.DefaultProvider = services;
            ViewModelExtension.DefaultProvider = services;
            DesktopOverviewView overview = services.GetRequiredKeyedService<DesktopOverviewView>(nameof(DesktopOverviewView));
            LaunchRouter router = services.GetRequiredService<LaunchRouter>();

            startingHost.Start();
            startupNavigationTask = router.RouteAsync(overview);
        }
        catch (Exception exception)
        {
            logger?.LogCritical(exception, "Infinity failed to start");
            try
            {
                startingHost?.Dispose();
            }
            catch (Exception cleanupException)
            {
                logger?.LogError(cleanupException, "Infinity startup cleanup failed");
            }

            host = null;
            throw;
        }
    }

    private Task ShutdownAsync()
    {
        lock (shutdownLock)
        {
            return shutdownTask ??= ShutdownCoreAsync();
        }
    }

    private async Task ShutdownCoreAsync()
    {
        IHost? currentHost = host;
        if (currentHost is not null)
        {
            try
            {
                if (startupNavigationTask is not null)
                {
                    await startupNavigationTask;
                }

                await currentHost.StopAsync();
            }
            finally
            {
                await CompleteShutdownAsync(currentHost);
            }

            return;
        }

        exit!();
    }

    private Task CompleteShutdownAsync(IHost currentHost)
    {
        DispatcherQueue currentDispatcherQueue = dispatcherQueue ?? throw new InvalidOperationException("The application dispatcher is not available");
        if (currentDispatcherQueue.HasThreadAccess)
        {
            CompleteShutdown(currentHost);
            return Task.CompletedTask;
        }

        TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!currentDispatcherQueue.TryEnqueue(() =>
        {
            try
            {
                CompleteShutdown(currentHost);
                completion.SetResult();
            }
            catch (Exception exception)
            {
                completion.SetException(exception);
            }
        }))
        {
            completion.SetException(new InvalidOperationException("The application dispatcher rejected the shutdown request"));
        }

        return completion.Task;
    }

    private void CompleteShutdown(IHost currentHost)
    {
        try
        {
            currentHost.Dispose();
        }
        finally
        {
            host = null;
            exit!();
        }
    }
}
