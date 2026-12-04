using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.ProjectAuditor.Editor;
using Unity.ProjectAuditor.Editor.Core;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using Assembly = UnityEditor.Compilation.Assembly;

namespace ALS.Editor
{
    public static class CodeAuditRunner
    {
        private const string OutputPath = "Library/ProjectAuditor/als_code_issues.json";
        private const string AssemblyPrefix = "ALS.";
        private const string SourcePrefix = "Assets/";
        private const string SourceSuffix = ".cs";
        private const string CodeModule = "Code";
        private static readonly string[] _brokenDependencies =
        {
            "Unity.InputSystem",
            "Unity.Cinemachine",
            "Unity.RenderPipelines.Core.Runtime",
        };

        [InitializeOnLoadMethod]
        private static void ScheduleAudit()
        {
            EditorApplication.update += RunAudit;
        }

        private static void RunAudit()
        {
            EditorApplication.update -= RunAudit;
            if (EditorUtility.scriptCompilationFailed || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            var assemblies = CompilationPipeline
                .GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies)
                .Where(assembly => assembly.name.StartsWith(AssemblyPrefix))
                .ToArray();
            var skipped = FindSkipped(assemblies);
            var names = assemblies.Select(assembly => assembly.name).Except(skipped).ToArray();
            var issues = new List<ReportItem>();
            var failed = new List<string>();
            foreach (var name in names)
            {
                if (!TryAudit(new[] { name }, issues))
                {
                    failed.Add(name);
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            File.WriteAllText(OutputPath, AuditJson.Build(issues, failed, skipped));
        }

        private static HashSet<string> FindSkipped(Assembly[] assemblies)
        {
            var skipped = new HashSet<string>(_brokenDependencies);
            var hasGrown = true;
            while (hasGrown)
            {
                hasGrown = false;
                foreach (var assembly in assemblies)
                {
                    var dependsOnSkipped = assembly.assemblyReferences.Any(reference =>
                        skipped.Contains(reference.name)
                    );
                    hasGrown |= dependsOnSkipped && skipped.Add(assembly.name);
                }
            }

            skipped.ExceptWith(_brokenDependencies);
            skipped.IntersectWith(assemblies.Select(assembly => assembly.name));
            return skipped;
        }

        private static bool TryAudit(string[] names, List<ReportItem> issues)
        {
            var isSuccess = true;
            var analysisParams = new AnalysisParams
            {
                Categories = new SerializableEnum<IssueCategory>[] { IssueCategory.Code },
                CodeAnalysisFlags = CodeAnalysisFlags.Player,
                AssemblyNames = names,
                OnModuleCompleted = (module, result, _) =>
                    isSuccess &= module != CodeModule || result == AnalysisResult.Success,
            };
            Debug.unityLogger.logEnabled = false;
            try
            {
                var report = new ProjectAuditor().Audit(analysisParams);
                issues.AddRange(
                    report
                        .FindByCategory(IssueCategory.Code)
                        .Where(item =>
                            item.RelativePath.StartsWith(SourcePrefix) && item.RelativePath.EndsWith(SourceSuffix)
                        )
                );
            }
            finally
            {
                Debug.unityLogger.logEnabled = true;
            }

            return isSuccess;
        }
    }
}
