using System.Collections.Generic;
using System.Linq;
using Unity.ProjectAuditor.Editor;

namespace ALS.Editor
{
    public static class AuditJson
    {
        private const int CriticalIndex = 2;

        public static string Build(
            IEnumerable<ReportItem> issues,
            IEnumerable<string> failedAssemblies,
            IEnumerable<string> skippedAssemblies
        )
        {
            var items = issues.Select(item =>
                $"{{\"rule\":{Quote(item.Id.ToString())},\"severity\":{Quote(item.Severity.ToString())},"
                + $"\"critical\":{Flag(item)},\"file\":{Quote(item.RelativePath)},\"line\":{item.Line},"
                + $"\"message\":{Quote(item.Description)}}}"
            );
            var failed = failedAssemblies.Select(Quote);
            var skipped = skippedAssemblies.Select(Quote);
            return $"{{\"failedAssemblies\":[{string.Join(",", failed)}],"
                + $"\"skippedAssemblies\":[{string.Join(",", skipped)}],"
                + $"\"issues\":[{string.Join(",", items)}]}}";
        }

        private static string Flag(ReportItem item)
        {
            return item.CustomProperties[CriticalIndex].ToLowerInvariant();
        }

        private static string Quote(string text)
        {
            return "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ").Replace("\r", " ") + "\"";
        }
    }
}
