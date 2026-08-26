using System;
using System.Collections.Generic;
using System.Threading;

namespace LabKit.Scenario
{
    public class RoundScenario
    {
        public string ScenarioId { get; }
        private readonly List<ScenarioTrigger> _triggers = new();
        private CancellationTokenSource? _roundCts;
        private bool _isRunning = false;

        public bool IsRunning => _isRunning;

        public RoundScenario(string scenarioId)
        {
            ScenarioId = scenarioId;
        }

        public RoundScenario At(TimeSpan roundTime, Action action, string? triggerId = null)
        {
            var trigger = new ScenarioTrigger(triggerId ?? Guid.NewGuid().ToString("N"), roundTime)
            {
                OnFire = action
            };
            _triggers.Add(trigger);
            return this;
        }

        public RoundScenario Every(TimeSpan interval, Action action, TimeSpan? startAfter = null, string? triggerId = null)
        {
            var trigger = new ScenarioTrigger(
                triggerId ?? Guid.NewGuid().ToString("N"),
                startAfter ?? interval,
                repeat: true,
                repeatInterval: interval)
            {
                OnFire = action
            };
            _triggers.Add(trigger);
            return this;
        }

        public void Start()
        {
            if (_isRunning) return;
            _isRunning = true;
            _roundCts = new CancellationTokenSource();

            foreach (var trigger in _triggers)
            {
                trigger.Start(_roundCts.Token);
            }
        }

        public void Stop()
        {
            _roundCts?.Cancel();
            _isRunning = false;
        }
    }
}
