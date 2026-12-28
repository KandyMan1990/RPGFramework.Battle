using System;
using RPGFramework.Hashing;
using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
#endif

namespace RPGFramework.Battle.Databases
{
    /// <summary>A group of enemies fought together, by name, holding its enemies by theirs.</summary>
    [Serializable]
    public sealed class BattleEnemyGroupDefinition
    {
        [SerializeField]
        private string m_Name;

        [SerializeField]
        [EnemyName]
        private string[] m_Enemies = Array.Empty<string>();

        internal string Name => m_Name;

        /// <summary>How many enemies it holds.</summary>
        internal int Count => m_Enemies.Length;

        /// <summary>One of its enemies, by the hash of its name; the same enemy may stand in it more than once.</summary>
        internal ulong GetEnemy(int index) => Fnv1a64.Hash(m_Enemies[index]);

        /// <summary>Whether one of its enemies is named by <paramref name="nameHash" />.</summary>
        internal bool Holds(ulong nameHash)
        {
            for (int i = 0; i < m_Enemies.Length; i++)
            {
                if (Fnv1a64.Hash(m_Enemies[i]) == nameHash)
                {
                    return true;
                }
            }

            return false;
        }

#if UNITY_EDITOR
        internal const string NAME = nameof(m_Name);

        internal IReadOnlyList<string> Enemies => m_Enemies;
#endif
    }
}
