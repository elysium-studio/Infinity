using System.IO.Pipes;
using Windows.Win32;

namespace Infinity.Platform.Windows;

public sealed class InstanceActivation(string pipeName)
{
    private const byte Activate = 1;

    private const int TimeoutMilliseconds = 3000;

    public bool TryForward()
    {
        try
        {
            using NamedPipeClientStream pipe = new(".", pipeName, PipeDirection.Out, PipeOptions.CurrentUserOnly);
            pipe.Connect(TimeoutMilliseconds);
            if (PInvoke.GetNamedPipeServerProcessId(pipe.SafePipeHandle, out uint processId))
            {
                _ = PInvoke.AllowSetForegroundWindow(processId);
            }

            pipe.WriteByte(Activate);
            return true;
        }
        catch (Exception exception) when (exception is TimeoutException or IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public async Task<bool> WaitAsync(CancellationToken cancellationToken)
    {
        using NamedPipeServerStream pipe = new(pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte,
            PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        await pipe.WaitForConnectionAsync(cancellationToken).ConfigureAwait(false);

        using CancellationTokenSource deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeoutMilliseconds);
        try
        {
            byte[] message = new byte[1];
            int length = await pipe.ReadAsync(message, deadline.Token).ConfigureAwait(false);
            return length == 1 && message[0] == Activate;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
