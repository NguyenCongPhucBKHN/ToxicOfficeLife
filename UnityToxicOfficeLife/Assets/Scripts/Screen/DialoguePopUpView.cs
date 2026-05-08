namespace TheOneStudio.HyperCasual.Screen
{
    using System;
    using Cysharp.Threading.Tasks;
    using EasyDialogue;
    using EasyDialogue.Samples;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using GameFoundation.Scripts.Utilities.LogService;
    using Spine.Unity;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class DialoguePopUpView : BaseView
    {
        [SerializeField] private DialogueManager dialogueManager;
        public                   SkeletonGraphic SkeletonGraphic;

        public GameObject FailImage;
        public Image buttonResponseImage;

        public DialogueManager DialogueManager => this.dialogueManager;
    }

    public class DialogueModel
    {
        public BaseMission currentMission;
        
        public Pair<string, string> OptionSelected;
        public Action               OnColoseViewOptionSelected;
        public Action               OnBinData;
        public bool                 isFail;

        public DialogueModel(BaseMission currentMission) { this.currentMission = currentMission; }
        
        public class Pair<T1, T2>
        {
            public T1 First  { get; set; }
            public T2 Second { get; set; }

            public Pair(T1 first, T2 second)
            {
                First  = first;
                Second = second;
            }
        }
    }

    [PopupInfo(nameof(DialoguePopUpView), isOverlay: true)]
    public class DialoguePopUpPresenter : UITemplateBasePopupPresenter<DialoguePopUpView, DialogueModel>
    {
        protected readonly UserLocalDataController userLocalDataController;
        protected readonly IGameAssets             gameAssets;

        public DialoguePopUpPresenter(SignalBus signalBus,
            ILogService logger,
            UserLocalDataController userLocalDataController,
            IGameAssets gameAssets)
            : base(signalBus, logger)
        {
            this.userLocalDataController = userLocalDataController;
            this.gameAssets              = gameAssets;
        }

        protected DialogueModel dialogueModel;

        protected override void OnViewReady()
        {   
            base.OnViewReady();
            this.View.DialogueManager.OnCompleteDialogue += this.FinishDialogue;
            this.View.DialogueManager.OnCloseDialogue    += this.CloseDialogue;
        }

        public override async UniTask BindData(DialogueModel popupModel)
        {
            this.SignalBus.Fire(new OnOpenPopUp());

            this.dialogueModel = popupModel;

            this.StartGraphicActor();
            
            this.StartConversion();
            
        }
        
        protected async virtual void StartConversion()
        {
            var result = this.userLocalDataController.CurrentGraphDialogue(this.dialogueModel.currentMission.childMissionId);
            this.View.DialogueManager.graphToPlay = await this.gameAssets.LoadAssetAsync<EasyDialogueGraph>(result);

            this.View.DialogueManager.StartConversation();
        }

        protected async virtual void StartGraphicActor()
        {
            var skeletonData = this.userLocalDataController.GetSkeletonDataById(this.dialogueModel.currentMission.missionId, this.dialogueModel.currentMission.childMissionId);
            this.View.SkeletonGraphic.skeletonDataAsset = await this.gameAssets.LoadAssetAsync<SkeletonDataAsset>(skeletonData); 
            this.View.SkeletonGraphic.Initialize(true);
        }

        public override void Dispose()
        {
            base.Dispose();
            this.dialogueModel.OptionSelected = null;
        }

        protected virtual void FinishDialogue(bool isComplete)
        {
            if (isComplete) this.View.SkeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
            else this.View.SkeletonGraphic.AnimationState.SetAnimation(0, "Talk", true);
        }

        protected virtual async void CloseDialogue()
        {
            await this.CloseViewAsync();
            this.CheckAfterCloseDialogue();
        }

        protected virtual void CheckAfterCloseDialogue()
        {
            var childId = this.dialogueModel.currentMission.childMissionId;

            // Check if the mission has a mini game
            if (this.userLocalDataController.IsMissionHaveMiniGame(childId))
            {
                this.SignalBus.Fire(new OpenMiniGameSignal(this.dialogueModel.currentMission));
            }
            else
            {
                // if not then close the current mission
                this.SignalBus.Fire(new OnCloseCurrentMissionSignal(this.dialogueModel.currentMission));
                this.SignalBus.Fire(new OnClosePopUp());
            }
        }
    }
}