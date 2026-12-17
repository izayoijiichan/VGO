// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Editor
// @Class     : EnvironmentPopupWindowContent
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Editor
{
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine;

    /// <summary>
    /// Environment Popup Window Content
    /// </summary>
    internal sealed class EnvironmentPopupWindowContent : PopupWindowContent
    {
        private static readonly string[] CategoryNames =
        {
            "Unity",
            "UniVGO",
            "VRM",
            "Shaders",
            "Async",
            "Images",
            "NuGet packages",
            "Other",
        };

        private readonly List<string>[] _categories = CreateCategories();
        private readonly string _environmentInfo;
        private Vector2 _scrollPosition;

        public EnvironmentPopupWindowContent(string environmentInfo)
        {
            _environmentInfo = environmentInfo;
            AddEnvironmentEntries(environmentInfo);
        }

        public override Vector2 GetWindowSize()
        {
            return new Vector2(520, 520);
        }

        public override void OnGUI(Rect rect)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("UniVGO Environment", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Copy", EditorStyles.toolbarButton))
                {
                    EditorGUIUtility.systemCopyBuffer = _environmentInfo.Replace(", ", Environment.NewLine).Trim();
                }
            }

            EditorGUILayout.Space(4);

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            for (int i = 0; i < _categories.Length; i++)
            {
                List<string> entries = _categories[i];
                if (entries.Count == 0)
                {
                    continue;
                }

                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(CategoryNames[i], EditorStyles.boldLabel);
                    foreach (string entry in entries)
                    {
                        float height = EditorStyles.wordWrappedLabel.CalcHeight(new GUIContent(entry), rect.width - 36);
                        EditorGUILayout.SelectableLabel(entry, EditorStyles.wordWrappedLabel, GUILayout.Height(height));
                    }
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void AddEnvironmentEntries(string environmentInfo)
        {
            string[] entries = environmentInfo.Split(new[] { ',', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string rawEntry in entries)
            {
                string entry = rawEntry.Trim();
                if (entry.Length > 0)
                {
                    _categories[GetCategoryIndex(entry)].Add(entry);
                }
            }
        }

        private static List<string>[] CreateCategories()
        {
            List<string>[] categories = new List<string>[CategoryNames.Length];
            for (int i = 0; i < categories.Length; i++)
            {
                categories[i] = new List<string>();
            }

            return categories;
        }

        private static int GetCategoryIndex(string entry)
        {
            if (entry.StartsWith("UNITY_NUGET_", StringComparison.Ordinal) ||
                entry.StartsWith("ORG_NUGET_", StringComparison.Ordinal))
            {
                return 6;
            }

            if (entry.StartsWith("UNITY_", StringComparison.Ordinal))
            {
                return 0;
            }

            if (entry.StartsWith("UniVGO", StringComparison.Ordinal)
                || (entry.StartsWith("UNIVGO_", StringComparison.Ordinal) && !entry.StartsWith("UNIVGO_USE_", StringComparison.Ordinal))
                || entry.StartsWith("VGO_", StringComparison.Ordinal)
                || entry.StartsWith("USE_VGO_", StringComparison.Ordinal)
                || entry.StartsWith("IZAYOI_VGOSPRINGBONE_", StringComparison.Ordinal))
            {
                return 1;
            }

            if (entry.StartsWith("IZAYOI_LILTOON_SHADER_UTILITY_", StringComparison.Ordinal) ||
                entry.StartsWith("IZAYOI_NOVA_SHADER_UTILITY_", StringComparison.Ordinal) ||
                entry.StartsWith("IZAYOI_UNISHADERS_", StringComparison.Ordinal) ||
                entry.StartsWith("LILTOON_", StringComparison.Ordinal) ||
                entry.StartsWith("NOVA_SHADER_", StringComparison.Ordinal) ||
                entry.StartsWith("VRMC_VRMSHADERS_", StringComparison.Ordinal))
            {
                return 3;
            }

            if (entry.StartsWith("VRMC_", StringComparison.Ordinal))
            {
                return 2;
            }

            if (entry.StartsWith("CYSHARP_", StringComparison.Ordinal) || entry == "UNIVGO_USE_UNITASK" || entry == "UNIVGO_USE_UNITY_AWAITABLE")
            {
                return 4;
            }

            if (entry.StartsWith("SIXLABORS_", StringComparison.Ordinal))
            {
                return 5;
            }

            return 7;
        }
    }
}
