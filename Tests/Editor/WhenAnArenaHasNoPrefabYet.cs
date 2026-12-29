using NUnit.Framework;
using RPGFramework.Battle.Editor;

namespace RPGFramework.Battle.Tests
{
    /// <summary>A list still being written, whose file the Game Data window asks for to tell whether the export is current.</summary>
    internal sealed class WhenAnArenaHasNoPrefabYet
    {
        [Test]
        public void ThenTheFileWrittenBeforeIsOnlyStale()
        {
            byte[] before = BattleArenaFileWriter.Write(new BattleArenaDatabaseAssetAuthoring[0]);
            byte[] after  = BattleArenaFileWriter.Write(new[] { new BattleArenaDatabaseAssetAuthoring() });

            CollectionAssert.AreNotEqual(before, after);
        }

        [Test]
        public void ThenADatabaseJustMadeHasNone()
        {
            byte[] none = BattleArenaFileWriter.Write(new BattleArenaDatabaseAssetAuthoring[0]);

            CollectionAssert.AreEqual(none, BattleArenaFileWriter.Write(null));
        }
    }
}
