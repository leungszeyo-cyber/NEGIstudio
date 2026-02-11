using UnityEditor;
using UnityEngine;

namespace Kawetofe.EditorTools
{
    /// <summary>
    /// 提供一个整合后的快捷子菜单，减少层级跳转。
    /// </summary>
    public static class ToolsSubmenuOptimizer
    {
        private const string Root = "Tools/kawetofe tools";
        private const string QuickAccessPath = Root + "/Quick Access";

        private readonly struct MenuShortcut
        {
            public MenuShortcut(string label, string menuPath)
            {
                Label = label;
                MenuPath = menuPath;
            }

            public string Label { get; }
            public string MenuPath { get; }
        }

        // 基于当前截图中的主要分组进行合并。后续只需维护这里即可。
        private static readonly MenuShortcut[] Shortcuts =
        {
            new("Save / Easy Save 3", Root + "/Easy Save 3"),
            new("Variables / SGVariables", Root + "/SGVariables"),
            new("Mesh / ProBuilder", Root + "/ProBuilder"),
            new("Debug / Diagnostics", Root + "/Diagnostics"),
            new("UI / Material", Root + "/Material"),
            new("UI / Modern UI Pack", Root + "/Modern UI Pack"),
            new("World / Terrain", Root + "/Terrain"),
            new("World / 材质", Root + "/材质"),
            new("Batch / Batch Rename", Root + "/Batch Rename"),
            new("Batch / Batch Full-Image Slice", Root + "/Batch Full-Image Slice")
        };

        [MenuItem(QuickAccessPath + "/Open Shortcut Panel", priority = 10)]
        public static void OpenShortcutPanel()
        {
            var menu = new GenericMenu();

            foreach (var shortcut in Shortcuts)
            {
                menu.AddItem(new GUIContent(shortcut.Label), false, () => Execute(shortcut));
            }

            menu.ShowAsContext();
        }

        [MenuItem(QuickAccessPath + "/Run Diagnostics", priority = 50)]
        public static void RunDiagnostics()
        {
            Execute(new MenuShortcut("Diagnostics", Root + "/Diagnostics"));
        }


        [MenuItem(QuickAccessPath + "/Refresh", priority = 200)]
        public static void Refresh()
        {
            AssetDatabase.Refresh();
            Debug.Log("[kawetofe tools] Quick Access menu refreshed.");
        }

        private static void Execute(in MenuShortcut shortcut)
        {
            if (!EditorApplication.ExecuteMenuItem(shortcut.MenuPath))
            {
                Debug.LogWarning($"[kawetofe tools] Menu not found: {shortcut.MenuPath}");
            }
        }

    }
}
