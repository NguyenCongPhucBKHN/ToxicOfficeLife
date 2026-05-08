namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using Cysharp.Threading.Tasks;
    using EasyDialogue;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.Utilities.LogService;
    using Spine.Unity;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.MacarongSignal;
    using UnityEngine;
    using Zenject;

    [PopupInfo(nameof(DialoguePopUpView), isOverlay: true)]
    public class DialogueOptionPresenter : DialoguePopUpPresenter
    {
        public DialogueOptionPresenter(SignalBus signalBus, ILogService logger, UserLocalDataController userLocalDataController, IGameAssets gameAssets) : base(signalBus, logger, userLocalDataController, gameAssets)
        {
            
        }

        public override async UniTask BindData(DialogueModel popupModel)
        {
            this.dialogueModel = popupModel;
            this.dialogueModel.OnBinData?.Invoke();
            this.OnOptionSelected();
        }
        
        
        protected virtual async void OnOptionSelected()
        {
            if (this.dialogueModel.isFail)
            {
                this.View.FailImage.SetActive(true);
                this.View.buttonResponseImage.sprite = await this.gameAssets.LoadAssetAsync<Sprite>("RestartButton");
            }
            else
            {
                this.View.FailImage.SetActive(false);
                this.View.buttonResponseImage.sprite = await this.gameAssets.LoadAssetAsync<Sprite>("ChatButton");
            }
            
            this.View.DialogueManager.graphToPlay = await this.gameAssets.LoadAssetAsync<EasyDialogueGraph>(this.dialogueModel.OptionSelected.First);
            this.View.DialogueManager.StartConversation();
            
            this.View.SkeletonGraphic.skeletonDataAsset = await this.gameAssets.LoadAssetAsync<SkeletonDataAsset>(this.dialogueModel.OptionSelected.Second);
            this.View.SkeletonGraphic.Initialize(true);
        }

        

        protected override void CheckAfterCloseDialogue()
        {
            this.dialogueModel.OnColoseViewOptionSelected?.Invoke();
        }

        public override async void Dispose()
        {
            base.Dispose();
            this.View.FailImage.SetActive(false);
            this.View.buttonResponseImage.sprite = await this.gameAssets.LoadAssetAsync<Sprite>("ChatButton");
        }
    }
}