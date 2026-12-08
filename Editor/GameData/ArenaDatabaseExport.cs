using System;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Battle.Editor
{
    /// <summary>The project's arena database, its script and its arenas' bundles.</summary>
    internal sealed class ArenaDatabaseExport : IGameDataExport
    {
        private const string TITLE = "Battle Arena Database";

        string IGameDataExport.Tab => GameDataTabs.ARENAS;

        int IGameDataExport.Order => GameDataExportOrder.ARENAS;

        string[] IGameDataExport.Problems
        {
            get
            {
                string[] paths = ProjectDatabasePaths();

                if (paths.Length == 0)
                {
                    return Array.Empty<string>();
                }

                if (paths.Length > 1)
                {
                    return new[] { $"{paths.Length} {TITLE}s in the project ({string.Join(", ", paths)}), where a game has one" };
                }

                return Load(paths[0]).Problems;
            }
        }

        bool IGameDataExport.IsExported
        {
            get
            {
                string[] paths = ProjectDatabasePaths();

                return paths.Length == 0 || (paths.Length == 1 && Load(paths[0]).IsExported);
            }
        }

        bool IGameDataExport.Export()
        {
            string[] paths = ProjectDatabasePaths();

            return paths.Length == 1 && Load(paths[0]).Export();
        }

        private static string[] ProjectDatabasePaths()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(BattleArenaDatabaseScriptableObject), new[] { "Assets" });
            string[] paths = new string[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            }

            return paths;
        }

        private static BattleArenaDatabaseScriptableObject Load(string path)
        {
            return AssetDatabase.LoadAssetAtPath<BattleArenaDatabaseScriptableObject>(path);
        }
    }
}
