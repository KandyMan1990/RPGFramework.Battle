#if ENABLE_RPG_FRAMEWORK_DEBUG
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Battle.Databases;
using RPGFramework.Battle.Loaders;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.StreamingAssets;
using UnityEngine;

namespace RPGFramework.Battle
{
    /// <summary>Reads every arena's name from its prefab, as the file listing the arenas holds only its hash.</summary>
    public sealed class DebugBattleArenaNameLoader : IDebugBattleArenaNameLoader
    {
        private readonly IBattleArenaDatabaseLoader m_DatabaseLoader;

        internal DebugBattleArenaNameLoader(IStreamingAssetLoader streamingAssets)
        {
            m_DatabaseLoader = new BattleArenaDatabaseLoader(streamingAssets);
        }

        async Task<IReadOnlyList<string>> IDebugBattleArenaNameLoader.LoadAsync()
        {
            IBattleArenaDatabase                 database = await m_DatabaseLoader.LoadAsync();
            IReadOnlyList<BattleArenaDefinition> arenas   = database.Arenas;
            string[]                             names    = new string[arenas.Count];

            for (int i = 0; i < names.Length; i++)
            {
                names[i] = await ReadNameAsync(arenas[i].BundlePath);
            }

            return names;
        }

        private static async Task<string> ReadNameAsync(string bundlePath)
        {
            AssetBundleCreateRequest bundleRequest = AssetBundle.LoadFromFileAsync(bundlePath);

            await bundleRequest;

            AssetBundle        bundle        = bundleRequest.assetBundle;
            AssetBundleRequest prefabRequest = bundle.LoadAllAssetsAsync<GameObject>();

            await prefabRequest;

            string name = prefabRequest.allAssets[0].name;

            await bundle.UnloadAsync(true);

            return name;
        }
    }
}
#endif
