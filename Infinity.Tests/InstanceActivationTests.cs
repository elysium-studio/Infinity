using Infinity.Platform.Windows;

namespace Infinity.Tests;

public sealed class InstanceActivationTests
{
    [Fact]
    public async Task SequentialLaunchesReachTheSameActivationEndpoint()
    {
        InstanceActivation activation = new($"Infinity.Tests.Settings.{Guid.NewGuid():N}");
        using CancellationTokenSource stopping = new(TimeSpan.FromSeconds(10));

        for (int index = 0; index < 2; index++)
        {
            Task<bool> request = activation.WaitAsync(stopping.Token);

            Assert.True(activation.TryForward());
            Assert.True(await request);
        }
    }

    [Fact]
    public async Task StoppingCancelsThePendingActivationWait()
    {
        InstanceActivation activation = new($"Infinity.Tests.Settings.{Guid.NewGuid():N}");
        using CancellationTokenSource stopping = new();
        Task<bool> request = activation.WaitAsync(stopping.Token);

        await stopping.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);
    }
}
