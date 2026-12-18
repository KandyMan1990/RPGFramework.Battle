using System;
using System.Collections.Generic;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>Every group of enemies the game's encounters fight, by the hash of its name, which an encounter holds.</summary>
    public interface IBattleEnemyGroupDatabase
    {
        /// <summary>The group named by <paramref name="nameHash" />.</summary>
        BattleEnemyGroupDefinition Get(ulong nameHash);
    }

    [CreateAssetMenu(menuName = "RPG Framework/Battle/Enemy Group Database", fileName = "Enemy Group Database")]
    public sealed class BattleEnemyGroupDatabase : ScriptableObject, IBattleEnemyGroupDatabase
    {
        [SerializeField]
        private BattleEnemyGroupDefinition[] m_EnemyGroups = Array.Empty<BattleEnemyGroupDefinition>();

        private Dictionary<ulong, BattleEnemyGroupDefinition> m_ByNameHash;

#if UNITY_EDITOR
        internal const string ENEMY_GROUPS = nameof(m_EnemyGroups);

        internal IReadOnlyList<BattleEnemyGroupDefinition> EnemyGroups => m_EnemyGroups;

        // As it is edited; a player only ever loads it.
        private void OnValidate()
        {
            BuildLookup();
        }
#endif

        private void OnEnable()
        {
            BuildLookup();
        }

        BattleEnemyGroupDefinition IBattleEnemyGroupDatabase.Get(ulong nameHash)
        {
            return m_ByNameHash[nameHash];
        }

        private void BuildLookup()
        {
            m_ByNameHash = new Dictionary<ulong, BattleEnemyGroupDefinition>(m_EnemyGroups.Length);

            for (int i = 0; i < m_EnemyGroups.Length; i++)
            {
                if (m_EnemyGroups[i] != null)
                {
                    m_ByNameHash[Fnv1a64.Hash(m_EnemyGroups[i].Name)] = m_EnemyGroups[i];
                }
            }
        }
    }
}
