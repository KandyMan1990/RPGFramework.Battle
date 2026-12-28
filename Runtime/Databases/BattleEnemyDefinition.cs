using System;
using System.Collections.Generic;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>One enemy, by name, and what beating it gives.</summary>
    [Serializable]
    public sealed class BattleEnemyDefinition
    {
        [SerializeField]
        private string m_Name;

        [SerializeField]
        [Tooltip("The points it gives, each a kind the database declares above")]
        private EnemyPoints[] m_Points = Array.Empty<EnemyPoints>();

        [SerializeField]
        [Tooltip("The money it gives")]
        private uint m_Money;

        [SerializeField]
        [Tooltip("What it may drop, each rolled by itself")]
        private EnemyDrop[] m_Drops = Array.Empty<EnemyDrop>();

        internal ulong Hash => Fnv1a64.Hash(m_Name);

        internal uint Money => m_Money;

        internal IReadOnlyList<EnemyDrop> Drops => m_Drops;

        /// <summary>How many points of a kind it gives, by the hash of their name.</summary>
        internal uint GetPoints(ulong points)
        {
            uint amount = 0;

            for (int i = 0; i < m_Points.Length; i++)
            {
                if (m_Points[i].Points == points)
                {
                    amount += m_Points[i].Amount;
                }
            }

            return amount;
        }

#if UNITY_EDITOR
        internal const string NAME = nameof(m_Name);

        internal string Name => m_Name;

        /// <summary>Whether beating it can give anything.</summary>
        internal bool GivesSomething
        {
            get
            {
                for (int i = 0; i < m_Points.Length; i++)
                {
                    if (m_Points[i].Amount > 0)
                    {
                        return true;
                    }
                }

                for (int i = 0; i < m_Drops.Length; i++)
                {
                    if (m_Drops[i].GivesSomething)
                    {
                        return true;
                    }
                }

                return m_Money > 0;
            }
        }

        internal void Validate()
        {
            for (int i = 0; i < m_Drops.Length; i++)
            {
                m_Drops[i]?.Validate();
            }
        }
#endif
    }
}
