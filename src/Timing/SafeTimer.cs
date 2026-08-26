using System;
using System.Threading;
using System.Threading.Tasks;

namespace LabKit.Timing
{
    public static class SafeTimer
    {
        public static CancellationTokenSource Delay(TimeSpan delay, Action action, Action<Exception>? onError = null)
        {
            var cts = new CancellationTokenSource();

            Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(delay, cts.Token);
                    if (!cts.IsCancellationRequested)
                    {
                        action();
                    }
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception ex)
                {
                    onError?.Invoke(ex);
                }
            }, cts.Token);

            return cts;
        }

        public static CancellationTokenSource Interval(TimeSpan interval, Action action, Action<Exception>? onError = null)
        {
            var cts = new CancellationTokenSource();

            Task.Run(async () =>
            {
                try
                {
                    while (!cts.IsCancellationRequested)
                    {
                        await Task.Delay(interval, cts.Token);
                        if (!cts.IsCancellationRequested)
                        {
                            action();
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception ex)
                {
                    onError?.Invoke(ex);
                }
            }, cts.Token);

            return cts;
        }
    }
}
