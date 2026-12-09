using RPGFramework.Battle.Databases;
using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Battle.Editor
{
    /// <summary>Inspector for <see cref="BattleEnemyDatabase" />: its enemies master–detail, Delete's question listing each group naming one.</summary>
    [UnityEditor.CustomEditor(typeof(BattleEnemyDatabase))]
    internal sealed class BattleEnemyDatabaseEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewEnemy";

        public override VisualElement CreateInspectorGUI()
        {
            IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();

            return inspectors.Create(serializedObject, BattleEnemyDatabase.ENEMIES, BattleEnemyDefinition.NAME, NEW_NAME, BattleContentNames.GroupsNaming);
        }
    }

    /// <summary>Inspector for <see cref="BattleEnemyGroupDatabase" />: its groups master–detail, Delete's question listing each encounter fighting one.</summary>
    [UnityEditor.CustomEditor(typeof(BattleEnemyGroupDatabase))]
    internal sealed class BattleEnemyGroupDatabaseEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewEnemyGroup";

        public override VisualElement CreateInspectorGUI()
        {
            IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();

            return inspectors.Create(serializedObject, BattleEnemyGroupDatabase.ENEMY_GROUPS, BattleEnemyGroupDefinition.NAME, NEW_NAME, BattleContentNames.EncountersNaming);
        }
    }

    /// <summary>Inspector for <see cref="BattleEncounterDatabase" />: its encounters master–detail.</summary>
    [UnityEditor.CustomEditor(typeof(BattleEncounterDatabase))]
    internal sealed class BattleEncounterDatabaseEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewEncounter";

        public override VisualElement CreateInspectorGUI()
        {
            IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();

            return inspectors.Create(serializedObject, BattleEncounterDatabase.ENCOUNTERS, BattleEncounterDefinition.NAME, NEW_NAME, null);
        }
    }
}
