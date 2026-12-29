using System.IO;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>
    /// How export writes the list of every arena to StreamingAssets, and how a player reads it back. Little endian
    /// throughout: a version, how many arenas, then the hash of each one's name.
    /// </summary>
    internal static class BattleArenaFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Arenas.bin";

        private const string BUNDLES_FOLDER = "Battle";
        private const string BUNDLE_PREFIX  = "arena-";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        /// <summary>The folder every arena's bundle is in.</summary>
        internal static string BundlesPath => Path.Combine(Application.streamingAssetsPath, BUNDLES_FOLDER);

        // Unity opens no two bundles of one name at once, whatever their folders, and a song may share an arena's name.
        internal static string BundleName(ulong arena)
        {
            return $"{BUNDLE_PREFIX}{arena}";
        }

        internal static IBattleArenaDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a player build writes the file afresh.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The arena file was written in format {version}, where this framework reads {VERSION}. Export the arenas again from the Battle Arena Database's inspector");
            }
#endif

            string                  bundlesPath = BundlesPath;
            BattleArenaDefinition[] arenas      = new BattleArenaDefinition[reader.ReadUInt16()];

            for (int i = 0; i < arenas.Length; i++)
            {
                ulong  arena      = reader.ReadUInt64();
                string bundlePath = Path.Combine(bundlesPath, BundleName(arena));

                arenas[i] = new BattleArenaDefinition(arena, bundlePath);
            }

            return new BattleArenaDatabase(arenas);
        }
    }
}
