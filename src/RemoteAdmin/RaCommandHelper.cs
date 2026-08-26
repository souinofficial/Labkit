using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace LabKit.RemoteAdmin
{
    public class RaCommandHelper
    {
        private static RaCommandHelper? _instance;
        public static RaCommandHelper Instance => _instance ??= new RaCommandHelper();

        private readonly ConcurrentDictionary<string, RaAction> _actions = new();

        public event Action<string, RaAction, string?>? OnActionExecuted;

        public void Register(RaAction action)
        {
            _actions[action.ActionId] = action;
        }

        public bool Unregister(string actionId)
        {
            return _actions.TryRemove(actionId, out _);
        }

        public bool Execute(string adminId, string actionId, string? parameter = null)
        {
            if (!_actions.TryGetValue(actionId, out var action))
            {
                return false;
            }

            try
            {
                action.Execute(adminId, parameter);
                OnActionExecuted?.Invoke(adminId, action, parameter);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LabKit.RemoteAdmin] Error executing action '{actionId}': {ex.Message}");
                return false;
            }
        }

        public IEnumerable<RaAction> GetAllActions() => _actions.Values;

        public bool TryGetAction(string actionId, out RaAction? action)
        {
            return _actions.TryGetValue(actionId, out action);
        }
    }
}
