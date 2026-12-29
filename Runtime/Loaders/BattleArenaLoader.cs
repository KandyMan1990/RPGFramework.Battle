using System.Threading.Tasks;
using RPGFramework.Battle.Databases;
using UnityEngine;

namespace RPGFramework.Battle.Loaders
{
    /// <summary>Loads a battle's arena by the hash of its name, looking it up in the arenas export listed.</summary>
    public interface IBattleArenaLoader
    {
        /// <summary>Loads the arena named by <paramref name="nameHash" /> into the scene, returning its root.</summary>
        Task<GameObject> LoadAsync(ulong nameHash);

        /// <summary>Takes the arena loaded last out of the scene.</summary>
        Task UnloadAsync();
    }

    internal sealed class BattleArenaLoader : IBattleArenaLoader
    {
        private readonly IBattleArenaDatabaseLoader m_DatabaseLoader;
        private readonly IBattleArenaPresentation   m_ArenaPresentation;

        internal BattleArenaLoader(IBattleArenaDatabaseLoader databaseLoader,
                                   IBattleArenaPresentation   arenaPresentation)
        {
            m_DatabaseLoader    = databaseLoader;
            m_ArenaPresentation = arenaPresentation;
        }

        // A battle has one arena, so the list is read for it and let go.
        async Task<GameObject> IBattleArenaLoader.LoadAsync(ulong nameHash)
        {
            IBattleArenaDatabase  database        = await m_DatabaseLoader.LoadAsync();
            BattleArenaDefinition arenaDefinition = database.Get(nameHash);

            return await m_ArenaPresentation.LoadAsync(arenaDefinition);
        }

        Task IBattleArenaLoader.UnloadAsync()
        {
            return m_ArenaPresentation.UnloadAsync();
        }
    }
}
