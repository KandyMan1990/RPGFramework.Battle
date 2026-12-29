using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Battle.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Battle.Editor
{
    [Serializable]
    internal sealed class BattleArenaDatabaseAssetAuthoring
    {
        public GameObject Prefab;
    }

    [CreateAssetMenu(fileName = "Battle Arena Database", menuName = "RPG Framework/Battle/Battle Arena Database")]
    internal sealed class BattleArenaDatabaseScriptableObject : ScriptableObject
    {
        internal const string ARENAS = nameof(m_Arenas);

        private readonly string m_AssetBundlesPath = BattleArenaFile.BundlesPath;

        public BattleArenaDatabaseAssetAuthoring[] m_Arenas;

        /// <summary>What stops the arenas being exported; empty when nothing does.</summary>
        internal string[] Problems
        {
            get
            {
                List<string> problems = new List<string>();

                int count = m_Arenas == null ? 0 : m_Arenas.Length;

                for (int i = 0; i < count; i++)
                {
                    GameObject prefab = m_Arenas[i].Prefab;

                    if (prefab == null)
                    {
                        problems.Add($"Arena {i} of {name} has no prefab");

                        continue;
                    }

                    for (int j = 0; j < i; j++)
                    {
                        GameObject earlier = m_Arenas[j].Prefab;

                        if (earlier != null && earlier.name == prefab.name)
                        {
                            problems.Add($"Two arenas of {name} are named {prefab.name}, so a battle could not say which it is fought in. Rename one, or delete one of its entries");

                            break;
                        }
                    }
                }

                return problems.ToArray();
            }
        }

        /// <summary>Whether each arena has its bundle. A prefab edited since its bundle was built is not seen.</summary>
        internal bool HasEveryBundle()
        {
            int count = m_Arenas == null ? 0 : m_Arenas.Length;

            for (int i = 0; i < count; i++)
            {
                GameObject prefab = m_Arenas[i].Prefab;

                if (prefab == null || !File.Exists(Path.Combine(m_AssetBundlesPath, BundleName(prefab))))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Builds the arenas' bundles for a platform, Unity building again only those that changed unless asked to rebuild them all.</summary>
        internal void BuildBundles(BuildTarget platform, bool rebuild)
        {
            if (m_Arenas == null || m_Arenas.Length == 0)
            {
                return;
            }

            // The folder is kept, so Unity builds again only the arenas whose assets changed.
            Directory.CreateDirectory(m_AssetBundlesPath);

            AssetBundleBuild[] arenasToBuild = new AssetBundleBuild[m_Arenas.Length];
            string[]           bundleNames   = new string[m_Arenas.Length];

            for (int i = 0; i < m_Arenas.Length; i++)
            {
                string prefabPath = AssetDatabase.GetAssetPath(m_Arenas[i].Prefab);

                bundleNames[i]   = BundleName(m_Arenas[i].Prefab);
                arenasToBuild[i] = new AssetBundleBuild
                                   {
                                       assetBundleName = bundleNames[i],
                                       assetNames      = new string[] { prefabPath }
                                   };
            }

            BuildAssetBundleOptions options = rebuild ? BuildAssetBundleOptions.StrictMode | BuildAssetBundleOptions.ForceRebuildAssetBundle : BuildAssetBundleOptions.StrictMode;

            BuildPipeline.BuildAssetBundles(m_AssetBundlesPath, arenasToBuild, options, platform);

            IAssetBundleFolder folder = new AssetBundleFolder();
            folder.DeleteAllBut(m_AssetBundlesPath, bundleNames);

            AssetDatabase.Refresh();
        }

        private static string BundleName(GameObject prefab)
        {
            ulong arena = Fnv1a64.Hash(prefab.name);

            return BattleArenaFile.BundleName(arena);
        }
    }

    /// <summary>
    /// Inspector for <see cref="BattleArenaDatabaseScriptableObject" />: its arenas master–detail, Add making an empty
    /// prefab, and its export through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(BattleArenaDatabaseScriptableObject))]
    internal sealed class BattleArenaDatabaseScriptableObjectEditor : UnityEditor.Editor
    {
        private const string PREFAB   = nameof(BattleArenaDatabaseAssetAuthoring.Prefab);
        private const string EXPORTED = "The file and the bundles hold these arenas as they are.";
        private const string STALE    = "The file or the bundles are out of date: export again before playing or building.";

        public override VisualElement CreateInspectorGUI()
        {
            IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();
            IExportPanelFactory       exports    = new ExportPanelFactory();

            VisualElement root = inspectors.CreateForAssets(serializedObject, BattleArenaDatabaseScriptableObject.ARENAS, PREFAB, new ArenaPrefabFactory());

            root.Add(exports.Create(serializedObject, new ArenaDatabaseExport(), EXPORTED, STALE,
                                    $"Write {BattleArenaFile.FILE_NAME} to StreamingAssets and build every arena's bundle, for the editor's active platform"));

            return root;
        }
    }
}
