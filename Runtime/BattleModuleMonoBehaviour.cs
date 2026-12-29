using RPGFramework.Battle.Loaders;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core;
using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Battle
{
    [RequireComponent(typeof(PanelRenderer))]
    internal sealed class BattleModuleMonoBehaviour : MonoBehaviour, IModuleBindings
    {
        void IModuleBindings.Bind(IDIContainer sceneContainer)
        {
            sceneContainer.BindSingletonIfNotRegistered<IBattleArenaDatabaseLoader, BattleArenaDatabaseLoader>();
            sceneContainer.BindSingletonIfNotRegistered<IBattleArenaLoader, BattleArenaLoader>();
            sceneContainer.BindSingletonIfNotRegistered<IBattleArenaPresentation, BattleArenaPresentation>();
            sceneContainer.BindSingletonIfNotRegistered<IEnemySpoils, EnemySpoils>();
            sceneContainer.BindSingletonIfNotRegistered<IBattleModule, BattleModule>();
        }
    }
}
