using System;
using System.Threading;
using System.Threading.Tasks;

namespace LabKit.Scenario
{
    public class ScenarioTrigger
    {
        public string TriggerId { get; }
        public TimeSpan FireAt { get; }
        public bool Repeat { get; }
        public TimeSpan RepeatInterval { get; }
        public Action? OnFire { get; set; }
        public bool HasFired { get; private set; } = false;

        private CancellationTokenSource? _cts;

        public ScenarioTrigger(string triggerId, TimeSpan fireAt, bool repeat = false, TimeSpan? repeatInterval = null)
        {
            TriggerId = triggerId;
            FireAt = fireAt;
            Repeat = repeat;
            RepeatInterval = repeatInterval ?? TimeSpan.FromSeconds(30);
        }

        internal void Start(CancellationToken roundToken)
        {
            _cts = CancellationTokenSource.CreateLinkedTokenSource(roundToken);
            var token = _cts.Token;

            Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(FireAt, token);

                    if (token.IsCancellationRequested) return;

                    Fire();

                    if (Repeat)
                    {
                        while (!token.IsCancellationRequested)
                        {
                            await Task.Delay(RepeatInterval, token);
                            if (!token.IsCancellationRequested) Fire();
                        }
                    }
                }
                catch (OperationCanceledException) { }
            }, token);
        }

        private void Fire()
        {
            HasFired = true;
            OnFire?.Invoke();
        }

        internal void Cancel()
        {
            _cts?.Cancel();
        }
    }
}
