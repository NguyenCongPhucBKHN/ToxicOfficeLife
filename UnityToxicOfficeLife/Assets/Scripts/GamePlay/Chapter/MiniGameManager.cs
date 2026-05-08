namespace TheOneStudio.HyperCasual.GamePlay.Chapter
{
    using System.Threading.Tasks;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game.States;
    using UnityEngine;
    using Zenject;

    public class MiniGameManager
    {
        private readonly SignalBus               signalBus;
        private readonly ScreenManager           screenManager;
        private readonly DiContainer             diContainer;
        private readonly UserLocalDataController userLocalDataController;
        private readonly IGameAssets             gameAssets;

        public MiniGameManager(SignalBus signalBus,
            ScreenManager screenManager,
            DiContainer diContainer,
            UserLocalDataController userLocalDataController,
            IGameAssets gameAssets)
        {
            this.signalBus               = signalBus;
            this.screenManager           = screenManager;
            this.diContainer             = diContainer;
            this.userLocalDataController = userLocalDataController;
            this.gameAssets              = gameAssets;

            this.signalBus.Subscribe<OpenMiniGameSignal>(this.OpenMiniGame);
        }

        public GameObject CurrenMiniGame { get; set; }
        
        public int CurrentMissionId { get; set; }
        
        public int CurrentChildMissionId { get; set; }

        public BaseMission CurrenMission { get; set; }

        protected async void OpenMiniGame(OpenMiniGameSignal signal)
        {
            this.CurrenMission     = signal.mission;
            this.CurrentMissionId   = signal.mission.missionId;
            this.CurrentChildMissionId = signal.mission.childMissionId;
            await this.PreloadMinigame();
            var miniGamePrefab = await this.gameAssets.LoadAssetAsync<GameObject>(this.userLocalDataController.GetCurrentMiniGameAddress(this.CurrentMissionId,this.CurrentChildMissionId));
            this.CurrenMiniGame = this.diContainer.InstantiatePrefab(miniGamePrefab);
            this.signalBus.Fire(new ChangeGameStateSignal(typeof(MiniGameState)));
        }

        protected UniTask PreloadMinigame()
        {
            var minigamePrefab = this.gameAssets.PreloadAsync<GameObject>(StaticValue.SceneName.MainScene,this.userLocalDataController.GetCurrentMiniGameAddress(this.CurrentChildMissionId));
            return UniTask.WhenAll(minigamePrefab.Select(task => task.ToUniTask()));
        }

        public async void ReloadCurrenMiniGame()
        {
            await this.DestroyCurrenMiniGame();
            await Task.Delay(100);
            var MiniGamePrefab = await this.gameAssets.LoadAssetAsync<GameObject>(this.userLocalDataController.GetCurrentMiniGameAddress(this.CurrentChildMissionId));
            this.CurrenMiniGame = this.diContainer.InstantiatePrefab(MiniGamePrefab);
        }

        public void FinishMiniGame()
        {
            if (CurrenMission == null) return;
            this.DestroyCurrenMiniGame();
            this.signalBus.Fire(new OnCloseCurrentMissionSignal(this.CurrenMission));
        }

        public UniTask DestroyCurrenMiniGame()
        {
            if (this.CurrenMiniGame == null) return UniTask.CompletedTask;
            GameObject.Destroy(this.CurrenMiniGame);

            return UniTask.WhenAll();
        }
    }
}