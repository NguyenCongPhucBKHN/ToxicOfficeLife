namespace TheOneStudio.HyperCasual.StateMachines.Game.States
{
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.StateMachines.Game.Interfaces;
    using UnityEngine;
    using Zenject;

    public class MiniGameState : IGameState
    {
        private readonly ScreenManager           screenManager;
        private readonly IGameAssets             gameAssets;
        private readonly UserLocalDataController userLocalDataController;
        private readonly DiContainer             diContainer;
        
        public MiniGameState(
            ScreenManager screenManager,
            IGameAssets gameAssets,
            UserLocalDataController userLocalDataController,
            DiContainer diContainer)
        {
            this.screenManager           = screenManager;
            this.gameAssets              = gameAssets;
            this.userLocalDataController = userLocalDataController;
            this.diContainer             = diContainer;
        }
        
        public async void Enter()
        {
            this.screenManager.OpenScreen<MiniGameScreenPresenter>();
        }

        public void Exit() {  }
    }
}