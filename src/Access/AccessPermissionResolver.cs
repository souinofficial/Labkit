using System;

namespace LabKit.Access
{
    [Flags]
    public enum KeycardPermissions : uint
    {
        None = 0,
        Checkpoints = 1 << 0,
        ExitGates = 1 << 1,
        Intercom = 1 << 2,
        AlphaWarhead = 1 << 3,
        ContainmentLow = 1 << 4,
        ContainmentMedium = 1 << 5,
        ContainmentHigh = 1 << 6,
        ArmoryLevel1 = 1 << 7,
        ArmoryLevel2 = 1 << 8,
        ArmoryLevel3 = 1 << 9,
        Scp914 = 1 << 10,
        All = 0xFFFFFFFF
    }

    public static class AccessPermissionResolver
    {
        public static bool HasPermission(KeycardPermissions playerPermissions, KeycardPermissions requiredPermission)
        {
            if (requiredPermission == KeycardPermissions.None) return true;
            return (playerPermissions & requiredPermission) == requiredPermission;
        }

        public static bool HasAnyPermission(KeycardPermissions playerPermissions, KeycardPermissions flags)
        {
            return (playerPermissions & flags) != 0;
        }

        public static KeycardPermissions Grant(KeycardPermissions current, KeycardPermissions toAdd)
        {
            return current | toAdd;
        }

        public static KeycardPermissions Revoke(KeycardPermissions current, KeycardPermissions toRemove)
        {
            return current & ~toRemove;
        }
    }
}
