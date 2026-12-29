using System.Threading.Tasks;
using RPGFramework.Battle.Databases;

namespace RPGFramework.Battle.Loaders
{
    /// <summary>Reads the game's arenas from their file in StreamingAssets, for whoever asked to hold.</summary>
    internal interface IBattleArenaDatabaseLoader
    {
        /// <summary>The arenas as their file holds them now.</summary>
        Task<IBattleArenaDatabase> LoadAsync();
    }
}
