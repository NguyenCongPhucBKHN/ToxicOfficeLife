namespace TheOneStudio.HyperCasual.Scenes.Loading
{
    using System.Collections.Generic;
    using System.Linq;
    using BlueprintFlow.BlueprintControlFlow;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.Utilities.ObjectPool;
    using Spine;
    using Spine.Unity;
    using TheOneStudio.HyperCasual.Blueprints;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Loading;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using TheOneStudio.UITemplate.UITemplate.UserData;
    using UnityEngine;
    using Zenject;

    [ScreenInfo("LoadingScreenView")]
    public class LoadingScenePresenter : UITemplateLoadingScreenPresenter
    {
        public  ChapterBlueprint  ChapterBlueprint;
        private DialogueBlueprint dialogueBlueprint;
        
        protected LoadingScenePresenter(SignalBus signalBus,
            UITemplateAdServiceWrapper adService,
            DialogueBlueprint dialogueBlueprint,
            ChapterBlueprint chapterBlueprint,
            BlueprintReaderManager blueprintManager,
            UserDataManager userDataManager,
            IGameAssets gameAssets,
            ObjectPoolManager objectPoolManager,
            UITemplateAdServiceWrapper uiTemplateAdServiceWrapper) : base(signalBus, adService, blueprintManager, userDataManager, gameAssets, objectPoolManager,
            uiTemplateAdServiceWrapper)
        {
            this.ChapterBlueprint  = chapterBlueprint;
            this.dialogueBlueprint = dialogueBlueprint;
        }

        protected override async UniTask Preload()
        {
            await this.PreloadScreen();
            await this.PreloadSprite();
            await this.PreloadMinigame();
            await this.PreLoadSkeleton();
        }

        protected UniTask PreloadMinigame()
        {
            var list = this.ChapterBlueprint.Values.SelectMany(value => value.MissionRecords.Values
                .SelectMany(value => value.ChildRecords.Values.Select(value => value.MiniGame))).Where(x => x != "-1").ToArray();
                

            
            var needToLoad = this.gameAssets.PreloadAsync<GameObject>(StaticValue.SceneName.MainScene, list);
            return UniTask.WhenAll(needToLoad.Select(task => task.ToUniTask()));
        }
        
        protected UniTask PreloadSprite()
        {
            var list       = new List<string>(){"RestartButton", "ChatButton"};
            var needToLoad = this.gameAssets.PreloadAsync<Sprite>(StaticValue.SceneName.MainScene, list.ToArray());
            return UniTask.WhenAll(needToLoad.Select(task => task.ToUniTask()));
        }
        
        protected UniTask PreLoadSkeleton()
        {
            var list = this.dialogueBlueprint.Values.Select(value => value.SkeletonData).ToList();
            var needToLoad = this.gameAssets.PreloadAsync<SkeletonDataAsset>(StaticValue.SceneName.MainScene, list.ToArray());
            return  UniTask.WhenAll(needToLoad.Select(task => task.ToUniTask()));
        }

        protected UniTask PreloadScreen()
        {
            List<string> list = new List<string>(){"WelComeStartGameScreenView","SpreadWinPopUpView", "GamePlayScreenView", "MiniGameScreenView"};
            
            var needToLoad =this.gameAssets.PreloadAsync<GameObject>(StaticValue.SceneName.MainScene, list.ToArray());
            return UniTask.WhenAll(needToLoad.Select(task => task.ToUniTask()));
        }
    }
}