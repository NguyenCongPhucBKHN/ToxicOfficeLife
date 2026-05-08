namespace TheOneStudio.HyperCasual.StateMachines.Game.States
{
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.StateMachines.Game;
    using TheOneStudio.HyperCasual.StateMachines.Game.Interfaces;
    using Zenject;

    public class EndChapterState : IGameState
    {
        private readonly ScreenManager           screenManager;
        private readonly SignalBus               signalBus;
        private readonly UserLocalDataController userLocalDataController;
        private readonly MapManager              mapManager;

        public EndChapterState(ScreenManager screenManager,
            SignalBus signalBus,
            UserLocalDataController userLocalDataController,
            MapManager mapManager)
        {
            this.screenManager           = screenManager;
            this.signalBus               = signalBus;
            this.userLocalDataController = userLocalDataController;
            this.mapManager              = mapManager;
        }
        public void Enter()
        {
            this.mapManager.PreLoadNextChapter();
            this.screenManager.OpenScreen<EndChapterScreenPresenter>();
        }
        
        public void Exit()
        {
        }
    }
}