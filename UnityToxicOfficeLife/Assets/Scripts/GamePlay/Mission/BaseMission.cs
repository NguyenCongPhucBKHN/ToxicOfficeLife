namespace TheOneStudio.HyperCasual.GamePlay.Mission
{
    using System;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.AssetLibrary;
    using Spine.Unity;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Signal;
    using UnityEngine;
    using Zenject;

    public abstract class BaseMission : MonoBehaviour, IMission
    {
         public int missionId = default;
         public int childMissionId = default;

        public Action OnEnter;
        public Action OnExit;

        [Inject] protected SignalBus signalBus;
        [Inject] protected UserLocalDataController userLocalDataController;
        [Inject] protected IGameAssets gameAssets;

        protected virtual async void Awake()
        {
            var result            = this.userLocalDataController.GetSkeletonDataById(this.missionId, this.childMissionId);
            var skeletonDataAsset = this.GetComponentInChildren<SkeletonAnimation>();
            skeletonDataAsset.skeletonDataAsset = await this.gameAssets.LoadAssetAsync<SkeletonDataAsset>(result);
            skeletonDataAsset.Initialize(true);
        }

        public virtual void StartMision()
        {
            this.signalBus.Fire(new SaveDataChapterSignal(missionId, childMissionId));
            this.signalBus.Fire(new ShowMissionGamePlaySignal());
            this.signalBus.Fire(new SavePosSpawnerSignal(this.missionId, this.childMissionId));
            this.signalBus.Fire(new AddTargetArrowSignal(this.transform));
            this.OnEnter?.Invoke();
        }
        
        
        public virtual void EndMision()
        {
            this.signalBus.Fire(new UnSaveDataChapterSignal(missionId, childMissionId));
            this.signalBus.Fire(new RemoveTargetArrowSignal(this.transform));
            this.OnExit?.Invoke();
        }
    }
}