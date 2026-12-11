using System;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Battle.Editor
{
    /// <summary>The project's arena database, its script and its arenas' bundles.</summary>
    internal sealed class ArenaDatabaseExport : IGameDataExport
    {
        private const string TITLE = "Battle Arena Database";

        string IGameDataExport.Tab => GameDataTabs.BATTLE_ARENAS;

        int IGameDataExport.Order => GameDataExportOrder.ARENAS;

        string[] IGameDataExport.Problems
        {
            get
            {
                string[] paths = ProjectDatabasePaths();

                return paths.Length == 1 ? Load(paths[0]).Problems : NotOne(paths);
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

        bool IGameDataExport.Export(bool rebuild)
        {
            string[] paths = ProjectDatabasePaths();

            return paths.Length == 1 && Load(paths[0]).Export(rebuild);
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild)
        {
            string[] paths = ProjectDatabasePaths();

            return paths.Length == 1 ? Load(paths[0]).BuildForPlayer(platform, rebuild) : NotOne(paths);
        }

        // What stops a project with no database, or several, which has nothing to export or cannot tell which to.
        private static string[] NotOne(string[] paths)
        {
            if (paths.Length == 0)
            {
                return Array.Empty<string>();
            }

            return new[] { $"{paths.Length} {TITLE}s in the project ({string.Join(", ", paths)}), where a game has one" };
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
