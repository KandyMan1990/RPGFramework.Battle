using System.IO;
using NUnit.Framework;
using RPGFramework.Battle.Databases;
using RPGFramework.Battle.Editor;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Battle.Tests
{
    /// <summary>Two arenas written to their file and read as a player reads it.</summary>
    internal sealed class WhenAnArenasFileIsRead
    {
        private GameObject           m_Plains;
        private GameObject           m_Cave;
        private IBattleArenaDatabase m_Read;

        [SetUp]
        public void SetUp()
        {
            m_Plains = new GameObject("Plains");
            m_Cave   = new GameObject("Cave");

            BattleArenaDatabaseAssetAuthoring[] arenas =
            {
                new BattleArenaDatabaseAssetAuthoring { Prefab = m_Plains },
                new BattleArenaDatabaseAssetAuthoring { Prefab = m_Cave }
            };

            m_Read = BattleArenaFile.Read(BattleArenaFileWriter.Write(arenas));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Plains);
            Object.DestroyImmediate(m_Cave);
        }

        [Test]
        public void ThenEachArenaIsFoundByItsName()
        {
            Assert.AreEqual(Fnv1a64.Hash("Plains"), m_Read.Get(Fnv1a64.Hash("Plains")).Arena);
            Assert.AreEqual(Fnv1a64.Hash("Cave"),   m_Read.Get(Fnv1a64.Hash("Cave")).Arena);
        }

        [Test]
        public void ThenTheyAreInTheDatabasesOrder()
        {
            Assert.AreEqual(2,                      m_Read.Arenas.Count);
            Assert.AreEqual(Fnv1a64.Hash("Plains"), m_Read.Arenas[0].Arena);
            Assert.AreEqual(Fnv1a64.Hash("Cave"),   m_Read.Arenas[1].Arena);
        }

        [Test]
        public void ThenItsBundleIsNamedByItsNamesHash()
        {
            ulong plains = Fnv1a64.Hash("Plains");

            Assert.AreEqual(Path.Combine(BattleArenaFile.BundlesPath, $"arena-{plains}"), m_Read.Arenas[0].BundlePath);
        }
    }
}
