using System;
using System.Collections.Generic;
using RPGFramework.Battle.Databases;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Battle
{
    /// <summary>What beating a group of enemies gives.</summary>
    internal interface IEnemySpoils
    {
        /// <summary>Rolls the group's drops and adds up the rest; null where nobody won anything.</summary>
        BattleSpoils Roll(BattleEnemyGroupDefinition group, BattleFlags flags);
    }

    /// <summary>
    /// Every enemy's points, money and drops added up, each member still standing given the whole of the points that are not
    /// the party's: the knocked out, and whoever is not in the party, get none.
    /// </summary>
    internal sealed class EnemySpoils : IEnemySpoils
    {
        private readonly IBattleEnemyDatabase m_Enemies;
        private readonly IPartyStore          m_Party;
        private readonly IHitPointStore       m_HitPoints;
        private readonly Random               m_Random;
        private readonly ulong                m_Experience;

        public EnemySpoils(IBattleEnemyDatabase enemies, IPartyStore party, IHitPointStore hitPoints)
        {
            m_Enemies    = enemies;
            m_Party      = party;
            m_HitPoints  = hitPoints;
            m_Random     = new Random();
            m_Experience = Fnv1a64.Hash(SpoilsPoints.EXPERIENCE);
        }

        BattleSpoils IEnemySpoils.Roll(BattleEnemyGroupDefinition group, BattleFlags flags)
        {
            if ((flags & BattleFlags.DISABLE_SPOILS) != 0)
            {
                return null;
            }

            BattleEnemyDefinition[] enemies        = GetEnemies(group);
            bool                    withExperience = (flags & BattleFlags.DISABLE_EXPERIENCE) == 0;
            SpoilsPoints[]          points         = AddPoints(enemies, withExperience);
            uint                    money          = AddMoney(enemies);
            SpoilsGoods[]           goods          = RollDrops(enemies);

            return points.Length == 0 && money == 0 && goods.Length == 0 ? null : new BattleSpoils(points, money, goods);
        }

        private BattleEnemyDefinition[] GetEnemies(BattleEnemyGroupDefinition group)
        {
            BattleEnemyDefinition[] enemies = new BattleEnemyDefinition[group.Count];

            for (int i = 0; i < enemies.Length; i++)
            {
                enemies[i] = m_Enemies.Get(group.GetEnemy(i));
            }

            return enemies;
        }

        private SpoilsPoints[] AddPoints(BattleEnemyDefinition[] enemies, bool withExperience)
        {
            List<SpoilsPoints> given = new List<SpoilsPoints>();

            for (int i = 0; i < m_Enemies.PointsCount; i++)
            {
                ulong points = m_Enemies.GetPoints(i);
                uint  amount = 0;

                for (int j = 0; j < enemies.Length; j++)
                {
                    amount += enemies[j].GetPoints(points);
                }

                if (amount == 0 || (points == m_Experience && !withExperience))
                {
                    continue;
                }

                if (m_Enemies.IsForTheParty(i))
                {
                    given.Add(new SpoilsPoints(points, SpoilsPoints.PARTY, amount));
                }
                else
                {
                    AddForEachStanding(given, points, amount);
                }
            }

            return given.ToArray();
        }

        private void AddForEachStanding(List<SpoilsPoints> given, ulong points, uint amount)
        {
            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                int record = m_Party.GetRecordInSlot(slot);

                if (record >= 0 && m_HitPoints.GetHitPoints(record) > 0)
                {
                    given.Add(new SpoilsPoints(points, record, amount));
                }
            }
        }

        private static uint AddMoney(BattleEnemyDefinition[] enemies)
        {
            uint money = 0;

            for (int i = 0; i < enemies.Length; i++)
            {
                money += enemies[i].Money;
            }

            return money;
        }

        private SpoilsGoods[] RollDrops(BattleEnemyDefinition[] enemies)
        {
            List<SpoilsGoods> goods = new List<SpoilsGoods>();

            for (int i = 0; i < enemies.Length; i++)
            {
                IReadOnlyList<EnemyDrop> drops = enemies[i].Drops;

                for (int j = 0; j < drops.Count; j++)
                {
                    EnemyDropChoice dropped = drops[j].Roll(m_Random.Next(100), m_Random.NextDouble());

                    if (dropped != null)
                    {
                        Add(goods, dropped);
                    }
                }
            }

            return goods.ToArray();
        }

        private static void Add(List<SpoilsGoods> goods, EnemyDropChoice dropped)
        {
            for (int i = 0; i < goods.Count; i++)
            {
                if (goods[i].Source == dropped.Source && goods[i].Goods == dropped.Goods)
                {
                    goods[i] = new SpoilsGoods(dropped.Source, dropped.Goods, goods[i].Count + dropped.Count);

                    return;
                }
            }

            goods.Add(new SpoilsGoods(dropped.Source, dropped.Goods, dropped.Count));
        }
    }
}
