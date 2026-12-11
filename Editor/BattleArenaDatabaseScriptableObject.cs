using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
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
        internal const string FILE_NAME = "BattleArenaDatabase.cs";
        internal const string ARENAS    = nameof(m_Arenas);

        private readonly string m_AssetBundlesPath = Path.Combine(Application.streamingAssetsPath, "Battle");

        public BattleArenaDatabaseAssetAuthoring[] m_Arenas;

        [SerializeField]
        [Tooltip("The folder under Assets the generated " + FILE_NAME + " goes in. The folder decides which assembly compiles it, which must be the one binding the database")]
        private string m_ScriptFolder;

        [SerializeField]
        [Tooltip("The namespace of the generated " + FILE_NAME)]
        private string m_ScriptNamespace;

        /// <summary>What stops <see cref="Export" />; empty when nothing does.</summary>
        internal string[] Problems
        {
            get
            {
                List<string> problems = new List<string>();

                if (string.IsNullOrWhiteSpace(m_ScriptFolder) || !m_ScriptFolder.StartsWith("Assets"))
                {
                    problems.Add($"{name} has no Script Folder under Assets for {FILE_NAME}: set one in its inspector");
                }

                if (string.IsNullOrWhiteSpace(m_ScriptNamespace))
                {
                    problems.Add($"{name} has no Script Namespace for {FILE_NAME}: set one in its inspector");
                }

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

                        if (earlier != null && string.Equals(earlier.name, prefab.name, StringComparison.OrdinalIgnoreCase))
                        {
                            problems.Add($"Two arenas of {name} are named {prefab.name}, and a bundle's name ignores case");

                            break;
                        }
                    }
                }

                return problems.ToArray();
            }
        }

        /// <summary>
        /// Whether the script holds the arenas as they are and each has its bundle. A prefab edited since its bundle was
        /// built is not seen.
        /// </summary>
        internal bool IsExported
        {
            get
            {
                if (Problems.Length > 0)
                {
                    return false;
                }

                string script = Path.Combine(m_ScriptFolder, FILE_NAME);

                if (!File.Exists(script) || File.ReadAllText(script) != ScriptText(FILE_NAME, m_ScriptNamespace))
                {
                    return false;
                }

                for (int i = 0; i < m_Arenas.Length; i++)
                {
                    if (!File.Exists(Path.Combine(m_AssetBundlesPath, m_Arenas[i].Prefab.name.ToLowerInvariant())))
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// Writes the database script to its folder and builds the arenas' bundles, Unity building again only those that
        /// changed unless asked to rebuild them all, once nothing stops it. A caller asks for the compile itself, as the
        /// bundle build drops the one the script's write started.
        /// </summary>
        /// <returns>Whether the script was written.</returns>
        internal bool Export(bool rebuild)
        {
            bool written = BuildScriptFile(m_ScriptFolder, FILE_NAME, m_ScriptNamespace);

            BuildBundlesFor(EditorUserBuildSettings.activeBuildTarget, rebuild);

            return written;
        }

        /// <summary>
        /// For a player build: the arenas' bundles built for its platform, and the database script compared, as a build
        /// cannot compile one it writes.
        /// </summary>
        /// <returns>What refuses the build: the database's problems, or a script that would change; empty when nothing does.</returns>
        internal string[] BuildForPlayer(BuildTarget platform, bool rebuild)
        {
            string[] problems = Problems;

            if (problems.Length > 0)
            {
                return problems;
            }

            string script = Path.Combine(m_ScriptFolder, FILE_NAME);

            if (!File.Exists(script) || File.ReadAllText(script) != ScriptText(FILE_NAME, m_ScriptNamespace))
            {
                return new[] { $"{script} would change: Export All, let it compile, then build" };
            }

            BuildBundlesFor(platform, rebuild);

            return Array.Empty<string>();
        }

        /// <summary>
        /// Writes the database script, leaving the file alone when it already holds the same text. A bundle build in the
        /// same editor call drops the compile the write starts, so a caller building both asks for one after them.
        /// </summary>
        /// <returns>Whether it was written, so the editor has a script to compile.</returns>
        public bool BuildScriptFile(string path, string filename, string namespaceForScript)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string filePath = Path.Combine(path, filename);
            string file     = ScriptText(filename, namespaceForScript);

            if (File.Exists(filePath) && File.ReadAllText(filePath) == file)
            {
                return false;
            }

            File.WriteAllText(filePath, file);

            AssetDatabase.Refresh();

            return true;
        }

        private string ScriptText(string filename, string namespaceForScript)
        {
            StringBuilder sb             = new StringBuilder();
            string        scriptFileName = filename.Split('.')[0];

            sb.AppendLine("// THIS FILE IS AUTOGENERATED, DO NOT MODIFY");
            sb.AppendLine();

            sb.AppendLine("using RPGFramework.Battle;");
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using System.IO;");
            sb.AppendLine("using RPGFramework.Battle.Databases;");
            sb.AppendLine("using RPGFramework.Battle.SharedTypes;");
            sb.AppendLine("using UnityEngine;");
            sb.AppendLine();
            sb.AppendLine($"namespace {namespaceForScript}");
            sb.AppendLine("{");

            sb.AppendLine($"\tinternal sealed class {scriptFileName.Replace(" ", "")} : IBattleArenaDatabase");
            sb.AppendLine("#if ENABLE_RPG_FRAMEWORK_DEBUG");
            sb.AppendLine("\t\t, IDebugBattleArenaDatabase");
            sb.AppendLine("#endif");
            sb.AppendLine("\t{");
            sb.AppendLine("\t\tprivate readonly Dictionary<ulong, BattleArenaDefinition> m_Arenas;");
            sb.AppendLine();
            sb.AppendLine($"\t\tinternal {scriptFileName.Replace(" ", "")}()");
            sb.AppendLine("\t\t{");

            sb.AppendLine("\t\t\tstring assetBundlesPath = Path.Combine(Application.streamingAssetsPath, \"Battle\");");
            sb.AppendLine("\t\t\tm_Arenas = new Dictionary<ulong, BattleArenaDefinition>");
            sb.AppendLine("\t\t\t{");
            for (int i = 0; i < m_Arenas.Length; i++)
            {
                sb.AppendLine($"\t\t\t\t[0x{Fnv1a64.Hash(m_Arenas[i].Prefab.name):X16}UL] = new BattleArenaDefinition(\"{m_Arenas[i].Prefab.name}\", Path.Combine(assetBundlesPath, \"{m_Arenas[i].Prefab.name.ToLower()}\")),");
            }

            sb.AppendLine("\t\t\t};");

            sb.AppendLine("\t\t}");

            sb.AppendLine();

            sb.AppendLine("\t\tBattleArenaDefinition IBattleArenaDatabase.Get(ulong nameHash)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t\treturn m_Arenas[nameHash];");
            sb.AppendLine("\t\t}");

            sb.AppendLine();
            sb.AppendLine("#if ENABLE_RPG_FRAMEWORK_DEBUG");
            sb.AppendLine("\t\tIReadOnlyList<string> IDebugBattleArenaDatabase.ArenaNames => new string[]");
            sb.AppendLine("\t\t{");
            for (int i = 0; i < m_Arenas.Length; i++)
            {
                sb.AppendLine($"\t\t\t\"{m_Arenas[i].Prefab.name}\",");
            }

            sb.AppendLine("\t\t};");
            sb.AppendLine("#endif");

            sb.AppendLine("\t}");

            sb.AppendLine("}");

            return sb.ToString();
        }

        /// <summary>Builds every arena's bundle for the editor's active platform.</summary>
        public void BuildAssetBundles()
        {
            BuildBundlesFor(EditorUserBuildSettings.activeBuildTarget, false);
        }

        private void BuildBundlesFor(BuildTarget platform, bool rebuild)
        {
            if (m_Arenas.Length == 0)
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

                bundleNames[i]   = m_Arenas[i].Prefab.name;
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
    }

    /// <summary>
    /// Inspector for <see cref="BattleArenaDatabaseScriptableObject" />: its arenas master–detail, Add making an empty
    /// prefab, the script's folder and namespace, and its export through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(BattleArenaDatabaseScriptableObject))]
    internal sealed class BattleArenaDatabaseScriptableObjectEditor : UnityEditor.Editor
    {
        private const string PREFAB   = nameof(BattleArenaDatabaseAssetAuthoring.Prefab);
        private const string EXPORTED = "The script and the bundles hold these arenas as they are.";
        private const string STALE    = "The script or the bundles are out of date: export again before playing or building.";

        public override VisualElement CreateInspectorGUI()
        {
            IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();
            IExportPanelFactory       exports    = new ExportPanelFactory();

            VisualElement root = inspectors.CreateForAssets(serializedObject, BattleArenaDatabaseScriptableObject.ARENAS, PREFAB, new ArenaPrefabFactory());

            root.Add(exports.Create(serializedObject, new ArenaDatabaseExport(), EXPORTED, STALE,
                                    $"Write {BattleArenaDatabaseScriptableObject.FILE_NAME} to the Script Folder and build every arena's bundle, for the editor's active platform"));

            return root;
        }
    }
}
