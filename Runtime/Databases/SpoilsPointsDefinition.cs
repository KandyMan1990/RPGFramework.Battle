using System;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>One kind of points the game's enemies give, by name, and whose they are.</summary>
    [Serializable]
    internal sealed class SpoilsPointsDefinition
    {
        [SerializeField]
        [Tooltip("What the points are called: Experience, which raises levels, or a kind of your game's own, which its growth provider is given")]
        private string m_Name;

        [SerializeField]
        [Tooltip("Given once, to the party as a whole, rather than to each member still standing")]
        private bool m_ForTheParty;

        internal ulong Hash => Fnv1a64.Hash(m_Name);

        internal bool ForTheParty => m_ForTheParty;

        internal SpoilsPointsDefinition(string name)
        {
            m_Name = name;
        }

#if UNITY_EDITOR
        internal string Name => m_Name;
#endif
    }
}
