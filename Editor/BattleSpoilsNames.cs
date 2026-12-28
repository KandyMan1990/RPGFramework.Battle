using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes;

namespace RPGFramework.Battle.Editor
{
    internal sealed class BattleSpoilsNames : IBattleSpoilsNames
    {
        IReadOnlyList<string> IBattleSpoilsNames.Points => BattleContentNames.Points();

        bool IBattleSpoilsNames.AnyGiven => BattleContentNames.AnyGiven();
    }
}
