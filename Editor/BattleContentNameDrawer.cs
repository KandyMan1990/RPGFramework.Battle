using System.Collections.Generic;
using RPGFramework.Battle.Databases;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Battle.Editor
{
    /// <summary>
    /// A name picked from the project's databases, for an enemy, an enemy group or a kind of points. What is already written stays shown when
    /// nothing answers to it, so opening an asset cannot repoint it.
    /// </summary>
    [CustomPropertyDrawer(typeof(EnemyNameAttribute))]
    [CustomPropertyDrawer(typeof(EnemyGroupNameAttribute))]
    [CustomPropertyDrawer(typeof(SpoilsPointsNameAttribute))]
    internal sealed class BattleContentNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            List<string> names = GetNames();

            DropdownField field = new DropdownField(property.displayName, names, -1);

            field.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            field.SetValueWithoutNotify(property.stringValue);
            field.RegisterValueChangedCallback(e =>
                                               {
                                                   property.stringValue = e.newValue;
                                                   property.serializedObject.ApplyModifiedProperties();
                                               });

            return field;
        }

        private List<string> GetNames()
        {
            if ((attribute as EnemyNameAttribute) != null)
            {
                return BattleContentNames.Enemies();
            }

            return (attribute as EnemyGroupNameAttribute) != null ? BattleContentNames.EnemyGroups() : BattleContentNames.Points();
        }
    }
}
