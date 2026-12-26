using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UGCS.Editor
{
    /// <summary>Editor-side checks for common UGCS project setup errors.</summary>
    public static class UGCSProjectValidator
    {
        [MenuItem("UGCS/Validation/Validate Project")]
        public static void ValidateProject()
        {
            var issues = new List<string>();
            if (string.IsNullOrWhiteSpace(PlayerSettings.productName))
                issues.Add("Set a product name in Player Settings.");

            if (EditorBuildSettings.scenes.Length == 0)
                issues.Add("Add at least one scene to Build Settings.");

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                issues.Add("Active build target is not Android.");

            if (issues.Count == 0)
            {
                Debug.Log("UGCS validation: no basic project setup issues found. This is not a build or device test.");
                return;
            }

            foreach (var issue in issues)
                Debug.LogWarning("UGCS: " + issue);
            Debug.LogWarning("UGCS validation found " + issues.Count + " issue(s).");
        }
    }
}
