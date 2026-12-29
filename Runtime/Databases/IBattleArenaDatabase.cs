using System.Collections.Generic;

namespace RPGFramework.Battle.Databases
{
    /// <summary>Every arena the game's battles can be fought in, by the hash of its name, which <c>BattleArgs.Arena</c> holds.</summary>
    internal interface IBattleArenaDatabase
    {
        /// <summary>Every arena, in the Battle Arena Database's order.</summary>
        IReadOnlyList<BattleArenaDefinition> Arenas { get; }

        /// <summary>The arena named by <paramref name="nameHash" />.</summary>
        BattleArenaDefinition Get(ulong nameHash);
    }
}
