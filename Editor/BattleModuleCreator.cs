using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Battle.Editor
{
    internal static class BattleModuleCreator
    {
        // The frame a carried countdown is placed in, the same as the field's.
        private const string LAYOUT = "Packages/com.rpgframework.core/Runtime/Dialogue/UXML/Root.uxml";

        [MenuItem("GameObject/RPG Framework/Battle/Battle Module", false, 10)]
        private static void Create(MenuCommand command)
        {
            GameObject       module    = new GameObject("Battle Module", typeof(BattleModuleMonoBehaviour));
            IModuleUIBuilder uiBuilder = new ModuleUIBuilder();

            uiBuilder.Build(module, LAYOUT);
            GameObjectUtility.SetParentAndAlign(module, command.context as GameObject);
            Undo.RegisterCreatedObjectUndo(module, "Create Battle Module");
            Selection.activeObject = module;
        }
    }
}
