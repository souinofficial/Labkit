using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace LabKit.Patching
{
    public class PatchManager
    {
        private static PatchManager? _instance;
        public static PatchManager Instance => _instance ??= new PatchManager();

        private readonly ConcurrentDictionary<string, HarmonyPatchBase> _patches = new();

        public void Register(HarmonyPatchBase patch)
        {
            _patches[patch.PatchId] = patch;
        }

        public void ApplyAll()
        {
            foreach (var patch in _patches.Values)
            {
                patch.Apply();
            }
        }

        public void RevertAll()
        {
            foreach (var patch in _patches.Values)
            {
                patch.Revert();
            }
        }

        public bool Apply(string patchId)
        {
            if (_patches.TryGetValue(patchId, out var patch))
            {
                patch.Apply();
                return true;
            }
            return false;
        }

        public bool Revert(string patchId)
        {
            if (_patches.TryGetValue(patchId, out var patch))
            {
                patch.Revert();
                return true;
            }
            return false;
        }

        public IEnumerable<HarmonyPatchBase> GetAll() => _patches.Values;
    }
}
