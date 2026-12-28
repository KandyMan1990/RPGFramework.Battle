using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Stores;

namespace RPGFramework.Battle.Stores
{
    public sealed class BattleSpoilsStore : IBattleSpoilsStore
    {
        private BattleSpoils m_Spoils;

        bool IBattleSpoilsStore.HasSpoils => m_Spoils != null;

        void IBattleSpoilsStore.Set(BattleSpoils spoils) => m_Spoils = spoils;

        BattleSpoils IBattleSpoilsStore.Take()
        {
            BattleSpoils spoils = m_Spoils;

            m_Spoils = null;

            return spoils;
        }
    }
}
