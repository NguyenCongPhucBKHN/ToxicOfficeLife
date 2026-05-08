namespace TheOneStudio.HyperCasual.StateMachines.Game.States
{
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game;
    using TheOneStudio.HyperCasual.StateMachines.Game.Interfaces;
    using Zenject;

    public class GamePlayState : IGameState
    {
        #region Inject

        private readonly SignalBus       signalBus;
        private readonly ScreenManager   screenManager;
        private readonly MiniGameManager miniGameManager;

        public GamePlayState(SignalBus signalBus,
            ScreenManager screenManager,
            MiniGameManager miniGameManager)
        {
            this.signalBus       = signalBus;
            this.screenManager   = screenManager;
            this.miniGameManager = miniGameManager;
        }

        #endregion

        public void Enter()
        {
            // this.signalBus.Fire(new RespawnPlayerSignal());
            this.signalBus.Fire(new OnClosePopUp());
            this.screenManager.OpenScreen<GameplayScreenPresenter>();
        }

        public void Exit() { }
    }
}