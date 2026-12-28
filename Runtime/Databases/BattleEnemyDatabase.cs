using System;
using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>
    /// Every enemy the game's enemy groups hold, by the hash of its name, and the kinds of points they give. What an enemy is
    /// beyond what beating it gives, the battle module gives it once it fights.
    /// </summary>
    public interface IBattleEnemyDatabase
    {
        /// <summary>The enemy named by <paramref name="nameHash" />.</summary>
        BattleEnemyDefinition Get(ulong nameHash);

        /// <summary>How many kinds of points the enemies give.</summary>
        int PointsCount { get; }

        /// <summary>One kind of points' name, as its hash.</summary>
        ulong GetPoints(int index);

        /// <summary>Whether one kind of points is given once, to the party, rather than to each member still standing.</summary>
        bool IsForTheParty(int index);
    }

    [CreateAssetMenu(menuName = "RPG Framework/Battle/Enemy Database", fileName = "Enemy Database")]
    public sealed class BattleEnemyDatabase : ScriptableObject, IBattleEnemyDatabase
    {
        [SerializeField]
        [Tooltip("The kinds of points your enemies give. Experience raises levels; any other is your game's own")]
        private SpoilsPointsDefinition[] m_Points = { new SpoilsPointsDefinition(SpoilsPoints.EXPERIENCE) };

        [SerializeField]
        private BattleEnemyDefinition[] m_Enemies = Array.Empty<BattleEnemyDefinition>();

        private Dictionary<ulong, BattleEnemyDefinition> m_ByNameHash;

#if UNITY_EDITOR
        internal const string ENEMIES = nameof(m_Enemies);

        internal IReadOnlyList<SpoilsPointsDefinition> Points => m_Points;

        internal IReadOnlyList<BattleEnemyDefinition> Enemies => m_Enemies;

        // As it is edited; a player only ever loads it.
        private void OnValidate()
        {
            for (int i = 0; i < m_Enemies.Length; i++)
            {
                m_Enemies[i]?.Validate();
            }

            BuildLookup();
        }
#endif

        private void OnEnable()
        {
            BuildLookup();
        }

        BattleEnemyDefinition IBattleEnemyDatabase.Get(ulong nameHash) => m_ByNameHash[nameHash];

        int IBattleEnemyDatabase.PointsCount => m_Points.Length;

        ulong IBattleEnemyDatabase.GetPoints(int index) => m_Points[index].Hash;

        bool IBattleEnemyDatabase.IsForTheParty(int index) => m_Points[index].ForTheParty;

        private void BuildLookup()
        {
            m_ByNameHash = new Dictionary<ulong, BattleEnemyDefinition>(m_Enemies.Length);

            for (int i = 0; i < m_Enemies.Length; i++)
            {
                if (m_Enemies[i] != null)
                {
                    m_ByNameHash[m_Enemies[i].Hash] = m_Enemies[i];
                }
            }
        }
    }
}
