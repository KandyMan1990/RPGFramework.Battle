using System.IO;
using RPGFramework.Battle.Databases;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Editor
{
    /// <summary>Writes the Battle Arena Database's arenas as the file a player reads (<see cref="BattleArenaFile" />).</summary>
    internal static class BattleArenaFileWriter
    {
        /// <summary>
        /// The file, the same bytes each time while nothing in the list changes. The window asks for it of a list still being
        /// written, to tell whether what was exported is current, so an entry with no prefab yet is written as 0.
        /// </summary>
        internal static byte[] Write(BattleArenaDatabaseAssetAuthoring[] arenas)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            // Null in a database just made, until Unity first saves it.
            int count = arenas == null ? 0 : arenas.Length;

            writer.Write(BattleArenaFile.VERSION);
            writer.Write((ushort)count);

            for (int i = 0; i < count; i++)
            {
                GameObject prefab = arenas[i].Prefab;

                writer.Write(prefab == null ? 0UL : Fnv1a64.Hash(prefab.name));
            }

            writer.Flush();

            return stream.ToArray();
        }
    }
}
