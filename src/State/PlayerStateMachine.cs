using System;
using System.Collections.Concurrent;

namespace LabKit.State
{
    public class PlayerStateMachine<TState> where TState : struct, Enum
    {
        public string PlayerId { get; }
        public TState CurrentState { get; private set; }
        public DateTime StateEnteredAtUtc { get; private set; }

        public event Action<TState, TState>? OnStateChanged;

        public TimeSpan TimeInCurrentState => DateTime.UtcNow - StateEnteredAtUtc;

        public PlayerStateMachine(string playerId, TState initialState)
        {
            PlayerId = playerId;
            CurrentState = initialState;
            StateEnteredAtUtc = DateTime.UtcNow;
        }

        public bool ChangeState(TState newState)
        {
            if (CurrentState.Equals(newState)) return false;

            TState oldState = CurrentState;
            CurrentState = newState;
            StateEnteredAtUtc = DateTime.UtcNow;

            OnStateChanged?.Invoke(oldState, newState);
            return true;
        }
    }

    public class PlayerStateManager<TState> where TState : struct, Enum
    {
        private readonly ConcurrentDictionary<string, PlayerStateMachine<TState>> _states = new();
        private readonly TState _defaultState;

        public PlayerStateManager(TState defaultState)
        {
            _defaultState = defaultState;
        }

        public PlayerStateMachine<TState> GetOrCreate(string playerId)
        {
            return _states.GetOrAdd(playerId, id => new PlayerStateMachine<TState>(id, _defaultState));
        }

        public bool TryGet(string playerId, out PlayerStateMachine<TState>? stateMachine)
        {
            return _states.TryGetValue(playerId, out stateMachine);
        }

        public void Remove(string playerId)
        {
            _states.TryRemove(playerId, out _);
        }

        public void Clear()
        {
            _states.Clear();
        }
    }
}
