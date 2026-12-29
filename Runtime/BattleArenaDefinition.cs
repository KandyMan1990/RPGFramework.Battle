namespace RPGFramework.Battle
{
    /// <summary>One of the game's arenas, which <see cref="IBattleArenaPresentation" /> loads.</summary>
    internal sealed class BattleArenaDefinition
    {
        /// <summary>The hash of its name, which is its prefab's.</summary>
        internal ulong Arena { get; }

        /// <summary>Where its bundle is.</summary>
        internal string BundlePath { get; }

        internal BattleArenaDefinition(ulong arena, string bundlePath)
        {
            Arena      = arena;
            BundlePath = bundlePath;
        }
    }
}
