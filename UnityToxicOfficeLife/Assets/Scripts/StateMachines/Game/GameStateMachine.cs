namespace TheOneStudio.HyperCasual.StateMachines.Game
{
    using System.Collections.Generic;
    using System.Linq;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.Utilities.LogService;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.Tutorial.Data;
    using TheOneStudio.HyperCasual.Others.StateMachine.Interface;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game.Interfaces;
    using TheOneStudio.HyperCasual.StateMachines.Game.States;
    using TheOneStudio.UITemplate.UITemplate.Others.StateMachine.Controller;
    using Zenject;

    public class GameStateMachine : StateMachine, IInitializable
    {
        private readonly MapManager        mapManager;
        private readonly TutorialLocalData tutorialLocalData;
        private readonly IGameAssets       gameAssets;
        private readonly SignalBus         signalBus;
        public GameStateMachine(
            MapManager mapManager,
            TutorialLocalData tutorialLocalData,
            List<IGameState> listState,
            IGameAssets gameAssets,
            ILogService logService,
            SignalBus signalBus
        )
            : base(listState.Select(state => state as IState).ToList(), logService, signalBus)
        {
            this.signalBus         = signalBus;
            this.mapManager        = mapManager;
            this.tutorialLocalData = tutorialLocalData;
            this.gameAssets        = gameAssets;
        }

        public async void Initialize()
        {
            this.signalBus.Subscribe<ChangeGameStateSignal>(OnStateChanged);

            if (this.tutorialLocalData.IsWelcomeScreenShown)
            {
                await this.mapManager.PreLoadWelcomeGame();
                this.signalBus.Fire(new ChangeGameStateSignal(typeof(WelComeState)));
            }
            else
            {
                await this.mapManager.PreLoadNextChapter();
                this.signalBus.Fire(new ChangeGameStateSignal(typeof(GamePlayState)));
                this.mapManager.LoadCrurrentMap();
            }
            
            
        }

        

        private void OnStateChanged(ChangeGameStateSignal obj)
        {
            if (this.CurrentState != null)
            {
                if (this.CurrentState.GetType() == obj.NextState)
                {
                    this.LogService.Error($"Can't reopen to current state: {this.CurrentState}");
                    return;
                }
            }

            this.TransitionTo(obj.NextState);
        }
    }
}