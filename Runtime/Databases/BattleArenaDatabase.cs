using System.Collections.Generic;

namespace RPGFramework.Battle.Databases
{
    internal sealed class BattleArenaDatabase : IBattleArenaDatabase
    {
        private readonly BattleArenaDefinition[]                  m_Arenas;
        private readonly Dictionary<ulong, BattleArenaDefinition> m_ByNameHash;

        internal BattleArenaDatabase(BattleArenaDefinition[] arenas)
        {
            m_Arenas     = arenas;
            m_ByNameHash = new Dictionary<ulong, BattleArenaDefinition>(arenas.Length);

            for (int i = 0; i < arenas.Length; i++)
            {
                m_ByNameHash.Add(arenas[i].Arena, arenas[i]);
            }
        }

        IReadOnlyList<BattleArenaDefinition> IBattleArenaDatabase.Arenas => m_Arenas;

        BattleArenaDefinition IBattleArenaDatabase.Get(ulong nameHash)
        {
            return m_ByNameHash[nameHash];
        }
    }
}
