using System;
using UnityEngine;

namespace RPGFramework.Battle.Databases
{
    /// <summary>One thing an enemy may drop: how often anything drops at all, then one of its choices by their parts.</summary>
    [Serializable]
    internal sealed class EnemyDrop
    {
        [SerializeField]
        [Range(1, 100)]
        [Tooltip("How often it drops, in percent; 100 for always. Each of an enemy's drops is rolled by itself")]
        private int m_Chance = 100;

        [SerializeField]
        [Tooltip("What drops when it does: one of these, chosen by its parts")]
        private EnemyDropChoice[] m_Choices = Array.Empty<EnemyDropChoice>();

        /// <summary>What drops, given its rolls; null for nothing.</summary>
        /// <param name="chance">A whole number from 0 to 99.</param>
        /// <param name="choice">A number from 0 up to, not including, 1.</param>
        internal EnemyDropChoice Roll(int chance, double choice)
        {
            if (chance >= m_Chance)
            {
                return null;
            }

            int parts = 0;

            for (int i = 0; i < m_Choices.Length; i++)
            {
                parts += m_Choices[i].Parts;
            }

            int left = (int)(choice * parts);

            for (int i = 0; i < m_Choices.Length; i++)
            {
                left -= m_Choices[i].Parts;

                if (left < 0)
                {
                    return m_Choices[i];
                }
            }

            return null;
        }

#if UNITY_EDITOR
        /// <summary>Whether it can ever drop anything.</summary>
        internal bool GivesSomething => m_Choices.Length > 0;

        // The first one added to an empty list is made with zeros, not with the values above.
        internal void Validate()
        {
            if (m_Chance == 0)
            {
                m_Chance = 100;
            }

            for (int i = 0; i < m_Choices.Length; i++)
            {
                m_Choices[i]?.Validate();
            }
        }
#endif
    }
}
