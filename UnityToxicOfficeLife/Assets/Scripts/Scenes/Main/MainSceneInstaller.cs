namespace TheOneStudio.HyperCasual.Scenes.Main
{
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using SoftBody2D.Base.Drag;
    using SoftBody2D.Base.Signal;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.Tutorial.Data;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.MacarongSignal;
    using TheOneStudio.HyperCasual.Signal.Player;
    using TheOneStudio.HyperCasual.StateMachines.Game;
    using UnityEngine;
    using Zenject;

    public class MainSceneInstaller : BaseSceneInstaller
    {
        [SerializeField] private DragHandleView dragHandleView;
        public override void InstallBindings()
        {
            base.InstallBindings();
            DragInstaller.Install(this.Container, this.dragHandleView);
            GameStateMachineInstaller.Install(this.Container);
            this.Container.Bind<MapManager>().AsSingle().NonLazy();
            this.Container.Bind<DataChapterManager>().AsSingle().NonLazy();
            this.Container.Bind<UserLocalDataController>().AsSingle().NonLazy();
            this.Container.Bind<TutorialLocalDataController>().AsSingle().NonLazy();
            this.Container.Bind<MiniGameManager>().AsSingle().NonLazy();
            
            this.DeclareSignal();
            
        }

        private void DeclareSignal()
        {
            this.Container.DeclareSignal<OpenChatMacarongSignal>();
            this.Container.DeclareSignal<CloseChatMacarongSignal>();
            this.Container.DeclareSignal<ChangeSkinSignal>();
            this.Container.DeclareSignal<UpgradeTimeSignal>();
            this.Container.DeclareSignal<UpgradeSpeedSignal>();
            this.Container.DeclareSignal<EnablePlayerSignal>();
            this.Container.DeclareSignal<DisablePlayerSignal>();
            this.Container.DeclareSignal<ShowMissionGamePlaySignal>();
            this.Container.DeclareSignal<TakeCoinSignal>();
            this.Container.DeclareSignal<SavePosSpawnerSignal>();
            this.Container.DeclareSignal<RespawnPlayerSignal>();
            this.Container.DeclareSignal<AddTargetArrowSignal>();
            this.Container.DeclareSignal<RemoveTargetArrowSignal>();
            this.Container.DeclareSignal<ChangeGameStateSignal>();
            this.Container.DeclareSignal<OnOpenPopUpChatSignal>();
            this.Container.DeclareSignal<OnCloseCurrentMissionSignal>();
            this.Container.DeclareSignal<OpenMiniGameSignal>();
            this.Container.DeclareSignal<OnClosePopUp>();
            this.Container.DeclareSignal<OnOpenPopUp>();
            this.Container.DeclareSignal<SaveDataChapterSignal>();
            this.Container.DeclareSignal<UnSaveDataChapterSignal>();
            this.Container.DeclareSignal<VFXPlayerFinishSignal>();
            this.Container.DeclareSignal<GossipAcquiredSignal>();
        }

        protected void BindMinigameConnectWire()
        {
            this.Container.BindInterfacesAndSelfTo<DragHandleController>().AsSingle().NonLazy();
            this.Container.Bind<DragHandleView>().FromInstance(this.dragHandleView).AsSingle().NonLazy();
            this.Container.DeclareSignal<OnConnectRbSignal>();
        }
    }
}