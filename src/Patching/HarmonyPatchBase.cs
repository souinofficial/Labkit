using System;

namespace LabKit.Patching
{
    public abstract class HarmonyPatchBase
    {
        public abstract string PatchId { get; }

        private bool _isApplied = false;

        public bool IsApplied => _isApplied;

        public void Apply()
        {
            if (_isApplied) return;

            try
            {
                OnApply();
                _isApplied = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LabKit.Patching] Failed to apply patch '{PatchId}': {ex.Message}");
            }
        }

        public void Revert()
        {
            if (!_isApplied) return;

            try
            {
                OnRevert();
                _isApplied = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LabKit.Patching] Failed to revert patch '{PatchId}': {ex.Message}");
            }
        }

        protected abstract void OnApply();
        protected abstract void OnRevert();
    }
}
