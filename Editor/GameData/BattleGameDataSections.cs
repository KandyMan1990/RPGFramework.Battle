using RPGFramework.Battle.Databases;
using RPGFramework.Battle.Providers;
using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Battle.Editor
{
    internal sealed class EnemyDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Enemy Database";

        string IGameDataSection.Tab => GameDataTabs.ENEMIES;

        int IGameDataSection.Order => GameDataTabs.ENEMIES_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(BattleEnemyDatabase), TITLE);
        }
    }

    internal sealed class EnemyGroupDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Enemy Group Database";

        string IGameDataSection.Tab => GameDataTabs.ENEMY_GROUPS;

        int IGameDataSection.Order => GameDataTabs.ENEMY_GROUPS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(BattleEnemyGroupDatabase), TITLE);
        }
    }

    internal sealed class EncounterDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Encounter Database";

        string IGameDataSection.Tab => GameDataTabs.ENCOUNTERS;

        int IGameDataSection.Order => GameDataTabs.ENCOUNTERS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(BattleEncounterDatabase), TITLE);
        }
    }

    internal sealed class ArenaDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Battle Arena Database";

        string IGameDataSection.Tab => GameDataTabs.BATTLE_ARENAS;

        int IGameDataSection.Order => GameDataTabs.BATTLE_ARENAS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(BattleArenaDatabaseScriptableObject), TITLE);
        }
    }

    internal sealed class BattleAudioSection : IGameDataSection
    {
        private const string TITLE = "Battle Audio Provider";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 80;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(BattleAudioProvider), TITLE);
        }
    }
}
