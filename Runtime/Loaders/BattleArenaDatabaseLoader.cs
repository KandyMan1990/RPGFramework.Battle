using System.Threading.Tasks;
using RPGFramework.Battle.Databases;
using RPGFramework.Core.StreamingAssets;
#if UNITY_EDITOR
using System.IO;
#endif

namespace RPGFramework.Battle.Loaders
{
    /// <summary>Reads the arena file afresh for every caller, keeping nothing.</summary>
    internal sealed class BattleArenaDatabaseLoader : IBattleArenaDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;

        internal BattleArenaDatabaseLoader(IStreamingAssetLoader streamingAssets)
        {
            m_StreamingAssets = streamingAssets;
        }

        async Task<IBattleArenaDatabase> IBattleArenaDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(BattleArenaFile.Location);

#if UNITY_EDITOR
            if (file == null)
            {
                throw new FileNotFoundException($"No arena file at {BattleArenaFile.Location}. Export the arenas from the Battle Arena Database's inspector");
            }
#endif

            return BattleArenaFile.Read(file);
        }
    }
}
