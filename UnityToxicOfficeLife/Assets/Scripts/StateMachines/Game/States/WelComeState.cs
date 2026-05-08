namespace TheOneStudio.HyperCasual.StateMachines.Game.States
{
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game.Interfaces;
    using Zenject;

    public class WelComeState : IGameState
    {
        #region Inject

        private readonly SignalBus     signalBus;
        private readonly IGameAssets   gameAssets;
        private readonly ScreenManager screenManager;
        private readonly MapManager    mapManager;

        public WelComeState(SignalBus signalBus,
            IGameAssets gameAssets,
            ScreenManager screenManager,
            MapManager mapManager)
        {
            this.signalBus     = signalBus;
            this.gameAssets    = gameAssets;
            this.screenManager = screenManager;
            this.mapManager    = mapManager;
        }

        #endregion

        public void Enter()
        {
            this.screenManager.OpenScreen<DialogueOptionPresenter, DialogueModel>(new DialogueModel(null)
            {
                OptionSelected             = new DialogueModel.Pair<string, string>("Welcome", "henry_SkeletonData"),
                OnColoseViewOptionSelected = this.Complete,
                isFail = false
            });
        }

        protected async void Complete()
        {
            this.mapManager.LoadWelcomeGame();
            this.screenManager.OpenScreen<WelComeStartGameScreenPresenter>();
        }

        public void Exit()
        {
            this.mapManager.DestroyWelcomeGame();
        }
    }
}