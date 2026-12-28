using System;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>One of the things a drop can be: goods of any kind, as a shop's ware is, how many, and its part of the whole.</summary>
    [Serializable]
    internal sealed class EnemyDropChoice
    {
        [SerializeField]
        private string m_Source;

        [SerializeField]
        private string m_Name;

        [SerializeField]
        [Min(1)]
        [Tooltip("How many drop")]
        private int m_Count = 1;

        [SerializeField]
        [Min(1)]
        [Tooltip("How likely it is beside the drop's other choices: 7 parts beside 1 is seven times in eight")]
        private int m_Parts = 1;

        internal ulong Source => Fnv1a64.Hash(m_Source);

        internal ulong Goods => Fnv1a64.Hash(m_Name);

        internal int Count => m_Count;

        internal int Parts => m_Parts;

#if UNITY_EDITOR
        internal const string SOURCE = nameof(m_Source);
        internal const string NAME   = nameof(m_Name);
        internal const string COUNT  = nameof(m_Count);
        internal const string PARTS  = nameof(m_Parts);

        internal void Validate()
        {
            m_Count = Math.Max(m_Count, 1);
            m_Parts = Math.Max(m_Parts, 1);
        }
#endif
    }
}
