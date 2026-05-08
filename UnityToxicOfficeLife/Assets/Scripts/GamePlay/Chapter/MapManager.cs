namespace TheOneStudio.HyperCasual.GamePlay.Chapter
{
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Blueprints;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using UnityEngine;
    using Zenject;

    public class MapManager
    {
        #region Inject

        private readonly IGameAssets             gameAssets;
        private readonly DiContainer             diContainer;
        private readonly SignalBus               signalBus;
        private readonly UserLocalDataController userLocalDataController;
        private readonly ScreenManager           screenManager;

        public MapManager(
            IGameAssets gameAssets,
            DiContainer diContainer,
            SignalBus signalBus,
            UserLocalDataController userLocalDataController,
            ScreenManager screenManager)
        {
            this.gameAssets              = gameAssets;
            this.diContainer             = diContainer;
            this.signalBus               = signalBus;
            this.userLocalDataController = userLocalDataController;
            this.screenManager           = screenManager;
        }

        #endregion

        public GameObject CurrenChapter { get; private set; }

        public async void LoadCrurrentMap()
        {
            this.DestroyCurrenChapter();
            // Load current map
            var chapterAddress = this.userLocalDataController.CurrenChapterAddress();
            var levelPrefab    = await this.gameAssets.LoadAssetAsync<GameObject>(chapterAddress);
            this.CurrenChapter = this.diContainer.InstantiatePrefab(levelPrefab);
            
            this.signalBus.Fire(new RespawnPlayerSignal());
        }

        private void DestroyCurrenChapter()
        {
            if (this.CurrenChapter == null) return;
            Object.Destroy(this.CurrenChapter);
        }

        public UniTask PreLoadNextChapter()
        {
            this.DestroyCurrenChapter();
            var chapterAddress = this.userLocalDataController.CurrenChapterAddress();

            var chapter = this.gameAssets.PreloadAsync<GameObject>(StaticValue.SceneName.MainScene, chapterAddress);

            return UniTask.WhenAll(chapter.Select(task => task.ToUniTask()));
        }

        // WelCome in  play Game

        protected GameObject welcomeGame;

        public UniTask PreLoadWelcomeGame()
        {
            var spreadMinigame = this.gameAssets.PreloadAsync<GameObject>(StaticValue.SceneName.MainScene, "SpreadMiniGame_0");

            return UniTask.WhenAll(spreadMinigame.Select(task => task.ToUniTask()));
        }

        public async UniTask LoadWelcomeGame()
        {
            var spreadMinigame = await this.gameAssets.LoadAssetAsync<GameObject>("SpreadMiniGame_0");
            this.welcomeGame = this.diContainer.InstantiatePrefab(spreadMinigame);
        }

        public void ReloadWelcomeGame()
        {
            this.DestroyWelcomeGame();
            this.LoadWelcomeGame();
        }

        public async void DestroyWelcomeGame()
        {
            if (this.welcomeGame == null) return;
            Object.Destroy(this.welcomeGame);
        }
    }
}