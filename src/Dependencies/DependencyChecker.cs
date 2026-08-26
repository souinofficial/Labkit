using System;
using System.Collections.Generic;

namespace LabKit.Dependencies
{
    public enum DependencyStatus
    {
        Satisfied,
        Missing,
        VersionMismatch
    }

    public class DependencyEntry
    {
        public string Name { get; }
        public string? MinVersion { get; }
        public bool IsRequired { get; }
        public DependencyStatus Status { get; internal set; } = DependencyStatus.Missing;
        public string? ActualVersion { get; internal set; }

        public DependencyEntry(string name, string? minVersion = null, bool required = true)
        {
            Name = name;
            MinVersion = minVersion;
            IsRequired = required;
        }
    }

    public class DependencyCheckResult
    {
        public bool AllSatisfied { get; }
        public IReadOnlyList<DependencyEntry> Entries { get; }
        public IReadOnlyList<DependencyEntry> Missing { get; }

        public DependencyCheckResult(List<DependencyEntry> entries)
        {
            Entries = entries.AsReadOnly();

            var missing = new List<DependencyEntry>();
            foreach (var e in entries)
            {
                if (e.IsRequired && e.Status != DependencyStatus.Satisfied)
                {
                    missing.Add(e);
                }
            }

            Missing = missing.AsReadOnly();
            AllSatisfied = missing.Count == 0;
        }

        public string GetSummary()
        {
            if (AllSatisfied) return "[LabKit.Dependencies] All dependencies satisfied.";

            var lines = new System.Text.StringBuilder();
            lines.AppendLine("[LabKit.Dependencies] Missing required dependencies:");
            foreach (var dep in Missing)
            {
                string versionInfo = dep.MinVersion != null ? $" (required >= {dep.MinVersion})" : "";
                lines.AppendLine($"  - {dep.Name}{versionInfo} [Status: {dep.Status}]");
            }
            return lines.ToString().TrimEnd();
        }
    }

    public class DependencyChecker
    {
        private readonly List<DependencyEntry> _dependencies = new();
        private readonly Func<string, string?> _versionResolver;

        public DependencyChecker(Func<string, string?> versionResolver)
        {
            _versionResolver = versionResolver;
        }

        public DependencyChecker Require(string name, string? minVersion = null)
        {
            _dependencies.Add(new DependencyEntry(name, minVersion, required: true));
            return this;
        }

        public DependencyChecker Optional(string name, string? minVersion = null)
        {
            _dependencies.Add(new DependencyEntry(name, minVersion, required: false));
            return this;
        }

        public DependencyCheckResult Check()
        {
            foreach (var dep in _dependencies)
            {
                string? actualVersion = _versionResolver(dep.Name);

                if (actualVersion == null)
                {
                    dep.Status = DependencyStatus.Missing;
                    dep.ActualVersion = null;
                    continue;
                }

                dep.ActualVersion = actualVersion;

                if (dep.MinVersion == null)
                {
                    dep.Status = DependencyStatus.Satisfied;
                    continue;
                }

                dep.Status = IsVersionSufficient(actualVersion, dep.MinVersion)
                    ? DependencyStatus.Satisfied
                    : DependencyStatus.VersionMismatch;
            }

            return new DependencyCheckResult(_dependencies);
        }

        private static bool IsVersionSufficient(string actual, string minimum)
        {
            try
            {
                return Version.Parse(actual) >= Version.Parse(minimum);
            }
            catch
            {
                return string.Compare(actual, minimum, StringComparison.Ordinal) >= 0;
            }
        }
    }
}
