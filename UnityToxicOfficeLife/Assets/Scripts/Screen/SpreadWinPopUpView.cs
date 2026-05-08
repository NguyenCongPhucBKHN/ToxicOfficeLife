namespace TheOneStudio.HyperCasual.Screen
{
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.Tutorial.Data;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Models.Helper;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game.States;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class SpreadWinPopUpView : BaseView
    {
        public RewardBarView RewardBarView;

        public UITemplateCurrencyView currencyView;
        public Button                 btnAds;
        public Button                 btnContinue;
    }

    [PopupInfo(nameof(SpreadWinPopUpView), isOverlay: true)]
    public class SpreadWinPopUpPresenter : UITemplateBasePopupPresenter<SpreadWinPopUpView>
    {
        private readonly MiniGameManager                   miniGameManager;
        private readonly MapManager                        mapManager;
        private readonly TutorialLocalData                 tutorialLocalData;
        private readonly TutorialLocalDataController       tutorialLocalDataController;
        private readonly UITemplateAdServiceWrapper        adServiceWrapper;
        private readonly DiContainer                       diContainer;
        private readonly UITemplateInventoryDataController inventoryDataController;
        private readonly UserLocalDataController           userLocalDataController;

        public SpreadWinPopUpPresenter(SignalBus signalBus,
            MiniGameManager miniGameManager,
            MapManager mapManager,
            TutorialLocalData tutorialLocalData,
            TutorialLocalDataController tutorialLocalDataController,
            UITemplateAdServiceWrapper adServiceWrapper,
            DiContainer diContainer,
            UITemplateInventoryDataController inventoryDataController,
            UserLocalDataController userLocalDataController) : base(signalBus)
        {
            this.miniGameManager             = miniGameManager;
            this.mapManager                  = mapManager;
            this.tutorialLocalData           = tutorialLocalData;
            this.tutorialLocalDataController = tutorialLocalDataController;
            this.adServiceWrapper            = adServiceWrapper;
            this.diContainer                 = diContainer;
            this.inventoryDataController     = inventoryDataController;
            this.userLocalDataController     = userLocalDataController;
        }

        public async override UniTask BindData()
        {
            Debug.LogError("loi ne");
            this.View.RewardBarView.EnableReward();
            this.EnableButton();
        }

        protected override void OnViewReady()
        {
            base.OnViewReady();
            this.View.btnContinue.onClick.AddListener(this.ClosePopup);
            this.View.btnAds.onClick.AddListener(this.ShowAds);
            this.Inject();
        }

        protected void Inject() { this.diContainer.Inject(this.View.currencyView); }

        private void ShowAds()
        {
            this.adServiceWrapper.ShowRewardedAd(StaticValue.RewardAdsPlacement.BonusReward,
                async () =>
                {
                    this.View.RewardBarView.DisableReward();
                    this.DisableButton();
                    var reward = this.View.RewardBarView.GetReward;
                    this.inventoryDataController.AddCurrency(reward, startAnimationRect: this.View.btnAds.GetComponent<RectTransform>());

                    await UniTask.Delay(2000);
                    this.Complete();
                });
        }


        protected async void EnableButton()
        {
            this.View.btnAds.interactable       = true;   
            this.View.btnContinue.interactable  = true;
        }
        protected void DisableButton()
        {
            this.View.btnAds.interactable       = false;
            this.View.btnContinue.interactable  = false;
        }
        
        private void ClosePopup() { this.adServiceWrapper.ShowInterstitialAd(StaticValue.InterAdsPlacement.NoThanksInterAds, Complete); }

        public async void Complete(bool isFinish = true)
        {
            await this.CloseViewAsync();
            this.View.RewardBarView.DisableReward();
            if (this.tutorialLocalData.IsWelcomeScreenShown)
            {
                this.tutorialLocalDataController.PassWelComeScreen();
                this.mapManager.LoadCrurrentMap();
                this.SignalBus.Fire(new ChangeGameStateSignal(typeof(GamePlayState)));
            }
            else
            {
                this.miniGameManager.FinishMiniGame();
            }
        }
    }
}