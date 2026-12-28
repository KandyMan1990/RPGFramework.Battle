using System;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>How many points of one kind an enemy gives.</summary>
    [Serializable]
    internal sealed class EnemyPoints
    {
        [SerializeField]
        [SpoilsPointsName]
        private string m_Points;

        [SerializeField]
        private uint m_Amount;

        internal ulong Points => Fnv1a64.Hash(m_Points);

        internal uint Amount => m_Amount;
    }
}
