using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Battle.Databases;
using RPGFramework.Battle.Loaders;
using RPGFramework.Battle.Providers;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Constants;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Core;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Battle
{
    internal sealed class BattleModule : IBattleModule, IUpdatable
    {
        // The states a battle raises an enemy's codex entry to.
        private const byte MET    = 1;
        private const byte BEATEN = 2;

        private readonly ICoreModule               m_CoreModule;
        private readonly IDIResolver               m_DIResolver;
        private readonly IInputRouter              m_InputRouter;
        private readonly IBattleArgsStore          m_BattleArgsStore;
        private readonly IBattleCompleteStateStore m_BattleCompleteStateStore;
        private readonly IBattleModule             m_BattleModule;
        private readonly VisualElement             m_UIContainer;
        private readonly IMusicPlayer              m_MusicPlayer;
        private readonly ISfxPlayer                m_SfxPlayer;
        private readonly IBattleAudioProvider      m_AudioProvider;
        private readonly IBattleArenaLoader        m_ArenaLoader;
        private readonly IBattleEncounterDatabase  m_EncounterDatabase;
        private readonly IBattleEnemyGroupDatabase m_EnemyGroupDatabase;
        private readonly ICodexDatabaseLoader      m_CodexDatabaseLoader;
        private readonly ICodexStateStore          m_CodexStateStore;
        private readonly ICountdownStore           m_CountdownStore;
        private readonly IBattleModeStore          m_BattleModeStore;
        private readonly CountdownLabel            m_Countdown;
        private readonly IModuleScene              m_ModuleScene;

        private InputAdapter               m_InputAdapter;
        private BattleArgs                 m_BattleArgs;
        private BattleEnemyGroupDefinition m_EnemyGroup;
        private BattleFlags                m_Flags;
        private bool                       m_CarriesCountdown;

        public BattleModule(ICoreModule               coreModule,
                            IDIResolver               diResolver,
                            IInputRouter              inputRouter,
                            IBattleArgsStore          battleArgsStore,
                            IBattleCompleteStateStore battleCompleteStateStore,
                            IMusicPlayer              musicPlayer,
                            ISfxPlayer                sfxPlayer,
                            IBattleAudioProvider      battleAudioProvider,
                            IBattleArenaLoader        arenaLoader,
                            IBattleEncounterDatabase  encounterDatabase,
                            IBattleEnemyGroupDatabase enemyGroupDatabase,
                            ICodexDatabaseLoader      codexDatabaseLoader,
                            ICodexStateStore          codexStateStore,
                            ICountdownStore           countdownStore,
                            IBattleModeStore          battleModeStore,
                            IModuleScene              moduleScene)
        {
            m_CoreModule               = coreModule;
            m_DIResolver               = diResolver;
            m_InputRouter              = inputRouter;
            m_BattleArgsStore          = battleArgsStore;
            m_BattleCompleteStateStore = battleCompleteStateStore;
            m_MusicPlayer              = musicPlayer;
            m_SfxPlayer                = sfxPlayer;
            m_AudioProvider            = battleAudioProvider;
            m_ArenaLoader              = arenaLoader;
            m_EncounterDatabase        = encounterDatabase;
            m_EnemyGroupDatabase       = enemyGroupDatabase;
            m_CodexDatabaseLoader      = codexDatabaseLoader;
            m_CodexStateStore          = codexStateStore;
            m_CountdownStore           = countdownStore;
            m_BattleModeStore          = battleModeStore;
            m_Countdown                = new CountdownLabel(countdownStore);
            m_ModuleScene              = moduleScene;
            m_BattleModule             = this;

            UIDocument uIDocument = m_ModuleScene.Find<UIDocument>();
            m_UIContainer = uIDocument.rootVisualElement;
        }

        async Task IModule.OnEnterAsync(byte entry)
        {
            m_InputAdapter = m_ModuleScene.Find<InputAdapter>();
            m_DIResolver.InjectInto(m_InputAdapter);

            m_BattleCompleteStateStore.Set(BattleCompleteState.BATTLE_STILL_ACTIVE);

            m_BattleArgs = m_BattleArgsStore.Args;

            BattleEncounterDefinition encounter = m_EncounterDatabase.Get(m_BattleArgs.Encounter);

            m_EnemyGroup = m_EnemyGroupDatabase.Get(encounter.EnemyGroup);
            m_Flags      = m_BattleArgs.Flags | encounter.Flags;

            await RaiseCodexEntriesAsync(MET);

            m_CarriesCountdown = m_CountdownStore.IsShown &&
                                 (HasFlag(BattleFlags.INHERIT_COUNTDOWN_TIMER) || (m_BattleModeStore.Mode & BattleFlags.INHERIT_COUNTDOWN_TIMER) != 0);

            if (m_CarriesCountdown)
            {
                m_UIContainer.Add(m_Countdown);
                m_Countdown.Tick(0f);

                UpdateManager.RegisterUpdatable(this);
            }

            // TODO: how to handle both a 3d arena and a 2d background?
            GameObject arenaGameObject = await m_ArenaLoader.LoadAsync(m_BattleArgs.Arena);

            // TODO:
            // get asset bundle holding player(s) from battle actors db
            // for each enemy of m_EnemyGroup
            //     get asset bundle holding enemy from battle actors db
            // load and init players
            // load and init enemies
            // resolve appropriate battle flags (back attack, preemptive etc)
        }

        void IModule.OnRevealed()
        {
            // TODO:
            // await any background intro (camera movement etc)
            // await any character reveals (could be fade in + sfx)
            // await any character reveals (could come from their init script)

            m_InputAdapter.Enable();

            // TODO:
            // start battle state machine

            RunPlaceholderAsync().FireAndForget();
        }

        private async Task RunPlaceholderAsync()
        {
            // TODO: temporary, for testing, remove: won after three seconds, lost if Cancel is pressed first, or out of time
            // if a countdown it carries runs out first
            TemporaryResultInputContext resultInput = new TemporaryResultInputContext();
            m_InputRouter.Push(resultInput);

            float waited = 0f;

            while (waited < 3f && !resultInput.CancelPressed && !HasRunOutOfTime())
            {
                await Awaitable.NextFrameAsync();
                waited += Time.deltaTime;
            }

            m_InputRouter.Pop(resultInput);

            BattleCompleteState result = resultInput.CancelPressed ? BattleCompleteState.DEFEAT
                                       : HasRunOutOfTime()         ? BattleCompleteState.OUT_OF_TIME
                                                                   : BattleCompleteState.VICTORY;

            if (result == BattleCompleteState.VICTORY)
            {
                await RaiseCodexEntriesAsync(BEATEN);
            }

            SetBattleComplete(result);
        }

        // Each entry of the codex named like an enemy of the group, as a bestiary's are, raised to the state; the codex is
        // read for it and let go, held through no battle.
        private async Task RaiseCodexEntriesAsync(byte state)
        {
            using (ICodexDatabase codex = await m_CodexDatabaseLoader.LoadAsync())
            {
                IReadOnlyList<CodexEntryDefinition> entries = codex.Entries;

                for (int i = 0; i < entries.Count; i++)
                {
                    if (m_EnemyGroup.Holds(entries[i].Entry))
                    {
                        m_CodexStateStore.Raise(entries[i], state);
                    }
                }
            }
        }

        private bool HasFlag(BattleFlags flag)
        {
            return (m_Flags & flag) == flag;
        }

        private bool HasRunOutOfTime()
        {
            return m_CarriesCountdown && m_CountdownStore.Seconds == 0;
        }

        void IUpdatable.Update()
        {
            m_Countdown.Tick(Time.unscaledDeltaTime);
        }

        async Task IModule.OnExitAsync()
        {
            m_InputAdapter.Disable();
            m_Countdown.RemoveFromHierarchy();

            UpdateManager.UnregisterUpdatable(this);

            await m_ArenaLoader.UnloadAsync();
        }

        Task IModule.OnSuspendAsync()
        {
            m_InputAdapter.Disable();

            return Task.CompletedTask;
        }

        Task IModule.OnResumeAsync()
        {
            return Task.CompletedTask;
        }

        private void SetBattleComplete(BattleCompleteState state)
        {
            // potentially sequence the default flow and just early return if the flag is set
            // i.e. play victory (if victory disabled, early return), go to spoils (if spoils disabled, early return etc)

            // TODO:
            // write hp/status effects to save map
            // add spoils to inventory

            m_BattleCompleteStateStore.Set(state);

            if (state == BattleCompleteState.DEFEAT || state == BattleCompleteState.OUT_OF_TIME)
            {
                LeaveBattleModuleAsync().FireAndForget();
                return;
            }

            if (state == BattleCompleteState.ESCAPE)
            {
                TransitionToSpoilsScreenAsync().FireAndForget();
                return;
            }

            // at this point we're at state == BattleCompleteState.VICTORY

            if (!HasFlag(BattleFlags.DISABLE_VICTORY_FANFARE))
            {
                VictorySequenceAsync().FireAndForget();
                return;
            }

            if (!HasFlag(BattleFlags.DISABLE_ITEM_AND_EXP_GAIN))
            {
                TransitionToSpoilsScreenAsync().FireAndForget();
                return;
            }

            LeaveBattleModuleAsync().FireAndForget();
        }

        private async Task VictorySequenceAsync()
        {
            Debug.Log("VictorySequenceAsync");

            await m_MusicPlayer.StopAsync();

            // TODO: use correct victory music ID
            ulong winId = m_AudioProvider.VictoryMusicId;
            await m_MusicPlayer.PlayAsync(winId);

            // TODO: await any victory dances/ui popup etc
            await Awaitable.WaitForSecondsAsync(4f);

            if (!HasFlag(BattleFlags.DISABLE_ITEM_AND_EXP_GAIN))
            {
                await TransitionToSpoilsScreenAsync();
                return;
            }

            await LeaveBattleModuleAsync();
        }

        private Task TransitionToSpoilsScreenAsync()
        {
            // TODO:
            // show UI
            // wait for input to next screen(s)
            // repeat until no more screens

            Debug.Log("TransitionToSpoilsScreenAsync");
            return LeaveBattleModuleAsync();
        }

        private Task LeaveBattleModuleAsync()
        {
            return m_CoreModule.RequestModuleChangeAsync(BattleOutcomes.FINISHED);
        }
    }

    // TODO: temporary, for testing, remove with the placeholder result above.
    internal sealed class TemporaryResultInputContext : IInputContext
    {
        internal bool CancelPressed { get; private set; }

        bool IInputContext.Handle(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                CancelPressed = true;
            }

            return true;
        }

        bool IInputContext.TakesMovement => true;
    }
}