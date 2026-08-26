using System;

namespace LabKit.RemoteAdmin
{
    public enum RaActionType
    {
        Button,
        Toggle,
        InputCommand
    }

    public class RaAction
    {
        public string ActionId { get; }
        public string Label { get; set; }
        public string Description { get; set; }
        public RaActionType ActionType { get; }
        public string RequiredPermission { get; set; }
        public Action<string, string?>? OnExecute { get; set; }

        public RaAction(
            string actionId,
            string label,
            string description = "",
            RaActionType actionType = RaActionType.Button,
            string requiredPermission = "")
        {
            ActionId = actionId;
            Label = label;
            Description = description;
            ActionType = actionType;
            RequiredPermission = requiredPermission;
        }

        public void Execute(string adminId, string? parameter = null)
        {
            OnExecute?.Invoke(adminId, parameter);
        }
    }
}
