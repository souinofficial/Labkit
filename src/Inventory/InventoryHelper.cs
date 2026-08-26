using System;
using System.Collections.Generic;

namespace LabKit.Inventory
{
    public static class InventoryHelper
    {
        public const int MaxVanillaItemSlots = 8;

        public static bool HasFreeSlot(int currentItemCount, int maxSlots = MaxVanillaItemSlots)
        {
            return currentItemCount < maxSlots;
        }

        public static int CalculateFreeSlots(int currentItemCount, int maxSlots = MaxVanillaItemSlots)
        {
            return Math.Max(0, maxSlots - currentItemCount);
        }

        public static bool CanHoldAmmo(int currentAmmo, int ammoToAdd, int maxAmmoCapacity)
        {
            return (currentAmmo + ammoToAdd) <= maxAmmoCapacity;
        }

        public static int GetClampedAddAmmo(int currentAmmo, int requestedAdd, int maxCapacity)
        {
            int spaceLeft = Math.Max(0, maxCapacity - currentAmmo);
            return Math.Min(spaceLeft, requestedAdd);
        }
    }
}
