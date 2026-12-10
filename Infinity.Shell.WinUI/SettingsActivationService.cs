using System.Threading;
using System.Threading.Tasks;
using Infinity.Platform.Windows;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Dispatching;

namespace Infinity.Shell.WinUI;

internal sealed partial class SettingsActivationService(InstanceActivation activation,
    DispatcherQueue dispatcher,
    SettingsNavigation settings) :
    BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (await activation.WaitAsync(stoppingToken).ConfigureAwait(false))
            {
                dispatcher.TryEnqueue(async () =>
                {
                    if (!stoppingToken.IsCancellationRequested)
                    {
                        await settings.NavigateAsync();
                    }
                });
            }
        }
    }
}
