using System;
using RPGFramework.Battle.Databases;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Battle.Editor
{
    /// <summary>The project's arena database: the file listing its arenas, and their bundles.</summary>
    internal sealed class ArenaDatabaseExport : IGameDataExport
    {
        private const string TITLE = "Battle Arena Database";

        private readonly IDatabaseFileExport m_File;

        public ArenaDatabaseExport()
        {
            IDatabaseFileExportFactory files = new DatabaseFileExportFactory();

            m_File = files.Create<BattleArenaDatabaseScriptableObject>(TITLE, BattleArenaFile.FILE_NAME, database => database.Problems, database => BattleArenaFileWriter.Write(database.m_Arenas));
        }

        string IGameDataExport.Tab => GameDataTabs.BATTLE_ARENAS;

        int IGameDataExport.Order => GameDataExportOrder.ARENAS;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported
        {
            get
            {
                BattleArenaDatabaseScriptableObject database = FindDatabase();

                return m_File.IsExported && (database == null || database.HasEveryBundle());
            }
        }

        bool IGameDataExport.Export(bool rebuild)
        {
            Build(EditorUserBuildSettings.activeBuildTarget, rebuild);

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => Build(platform, rebuild);

        // The file after the bundles, so a list never goes out ahead of what it lists.
        private string[] Build(BuildTarget platform, bool rebuild)
        {
            string[] problems = m_File.Problems;

            if (problems.Length > 0)
            {
                return problems;
            }

            BattleArenaDatabaseScriptableObject database = FindDatabase();

            if (database != null)
            {
                database.BuildBundles(platform, rebuild);
                m_File.Export();
            }

            return Array.Empty<string>();
        }

        /// <summary>The project's one database; null where it has none, or several, which <see cref="m_File" />'s problems say.</summary>
        private static BattleArenaDatabaseScriptableObject FindDatabase()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(BattleArenaDatabaseScriptableObject));

            return guids.Length == 1 ? AssetDatabase.LoadAssetAtPath<BattleArenaDatabaseScriptableObject>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }
    }
}
