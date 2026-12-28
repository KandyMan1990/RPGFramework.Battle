using RPGFramework.Battle.Databases;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Battle.Editor
{
    /// <summary>One of the things a drop can be: a shop's ware picker over everything there is, priced or not, how many and its parts.</summary>
    [CustomPropertyDrawer(typeof(EnemyDropChoice))]
    internal sealed class EnemyDropChoiceDrawer : PropertyDrawer
    {
        private const string LABEL   = "Drops";
        private const string TOOLTIP = "What drops: an item, a piece of equipment, or goods of your game's own that are given to the party";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            IGoodsFieldFactory fields = new GoodsFieldFactory();
            VisualElement      root   = new VisualElement();
            SerializedProperty source = property.FindPropertyRelative(EnemyDropChoice.SOURCE);
            SerializedProperty name   = property.FindPropertyRelative(EnemyDropChoice.NAME);

            VisualElement goods = fields.Create(LABEL, source, name, false);
            goods.tooltip = TOOLTIP;

            root.Add(goods);
            root.Add(new PropertyField(property.FindPropertyRelative(EnemyDropChoice.COUNT)));
            root.Add(new PropertyField(property.FindPropertyRelative(EnemyDropChoice.PARTS)));

            return root;
        }
    }
}
