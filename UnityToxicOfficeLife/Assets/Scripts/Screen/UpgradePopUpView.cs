namespace TheOneStudio.HyperCasual.Screen
{
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.Player;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using TMPro;
    using UnityEngine;
    using UnityEngine.Serialization;
    using UnityEngine.UI;
    using Zenject;

    public class UpgradePopUpView : BaseView
    {
        [FormerlySerializedAs("BtnContinue")] [Header("--------ButtonMain--------")]
        public Button BtnClose;
        public Button BtnUpgradeSpeed;
        public Button BtnUpgradeTimegossip;
        
        
        [Header("---------Level--------")]
        public TextMeshProUGUI textLevelSpeed;
        public TextMeshProUGUI textLevelTimeGossip;
        
        [Header("-------Price and Ads button-----")]
        [Header("     ")]
        [Header("Speed")]
        public TextMeshProUGUI priceTextSpeed;
        public Button btnAdsSpeed;
        [Header("Time Gossip")]
        public TextMeshProUGUI priceTextTimeGossip;
        public Button btnAdsTimeGossip;
        
        [Header("--------Currency------")]
        public UITemplateCurrencyView CurrencyView;

    }
    
    [PopupInfo(nameof(UpgradePopUpView), isOverlay: true)]
    public class UpgradePopUpPresenter : UITemplateBasePopupPresenter<UpgradePopUpView>
    {
        private readonly UITemplateInventoryDataController inventoryDataController;
        private readonly UserLocalDataController           userLocalDataController;
        private readonly DiContainer                       diContainer;
        private readonly UITemplateAdServiceWrapper        adServiceWrapper;

        public UpgradePopUpPresenter(SignalBus signalBus,
            UITemplateInventoryDataController inventoryDataController,
            UserLocalDataController userLocalDataController,
            DiContainer diContainer,
            UITemplateAdServiceWrapper adServiceWrapper
            ) : base(signalBus)
        {
            this.inventoryDataController = inventoryDataController;
            this.userLocalDataController = userLocalDataController;
            this.diContainer             = diContainer;
            this.adServiceWrapper        = adServiceWrapper;
        }

         protected override void OnViewReady()
        {
            this.diContainer.Inject(this.View.CurrencyView);
            //Add listener
            base.OnViewReady();
            this.View.BtnClose.onClick.AddListener(this.OnClosePopUp);
            this.View.BtnUpgradeSpeed.onClick.AddListener(this.OnUpgradeSpeedButtonClicked);
            this.View.BtnUpgradeTimegossip.onClick.AddListener(this.OnUpgradeTimegossipButtonClicked);
            
            this.View.btnAdsSpeed.onClick.AddListener(this.OnAdsUpgradeSpeed);
            this.View.btnAdsTimeGossip.onClick.AddListener(this.OnAdsUpgradeTimeGossip);
        }

        public async override UniTask BindData()
        {
            this.SignalBus.Fire(new OnOpenPopUp());
            this.InitStatus();
        }
        
        private void OnUpgradeTimegossipButtonClicked()
        {
            if (this.inventoryDataController.GetCurrencyValue() < this.userLocalDataController.CurrentPriceTimeGossip) return;
            this.inventoryDataController.AddCurrency(-this.userLocalDataController.CurrentPriceTimeGossip);
            
            this.UpgradeSkill(CategorySkill.TimeGossip);
        }

        private void OnUpgradeSpeedButtonClicked()
        {
            if (this.inventoryDataController.GetCurrencyValue() < this.userLocalDataController.CurrentPriceSpeed) return;
            this.inventoryDataController.AddCurrency(-this.userLocalDataController.CurrentPriceSpeed);
            
            
            this.UpgradeSkill(CategorySkill.Speed);
        }
        
        public void UpgradeSkill(CategorySkill categorySkill)
        {
            switch (categorySkill)
            {
                case CategorySkill.Speed:
                    this.userLocalDataController.PassSpeedLevel();
                    this.SignalBus.Fire(new UpgradeSpeedSignal());
                    this.SetTextLevelSpeed();
                    this.UpdatePriceBoth();
                    
                    break;
                case CategorySkill.TimeGossip:
                    this.userLocalDataController.PassTimeGossipLevel();
                    this.SignalBus.Fire(new UpgradeTimeSignal());
                    this.SetTextLevelTimeGossip();
                    this.UpdatePriceBoth();
                    
                    break;
            }
            
            this.UpdateStatusButtonForMaxLevel();
        }
            
        private void InitStatus()
        {
            this.SetTextLevelSpeed();
            this.SetTextLevelTimeGossip();
            this.UpdatePriceBoth();
            this.UpdateStatusButtonForMaxLevel();
        }

        private void UpdatePriceBoth()
        {
            this.UpdatePriceSpeed();
            this.UpdatePriceTimeGossip();
        }
        
        private void UpdateStatusButtonForMaxLevel()
        {
            if (this.userLocalDataController.IsMaxeLevelSpeed())
            {
                this.View.btnAdsSpeed.gameObject.SetActive(false);
                this.View.priceTextSpeed.gameObject.SetActive(false);
                this.View.BtnUpgradeSpeed.interactable = false;
            }
            
            if(this.userLocalDataController.IsMaxeLevelTimeGossip())
            {
                this.View.btnAdsTimeGossip.gameObject.SetActive(false);
                this.View.priceTextTimeGossip.gameObject.SetActive(false);
                this.View.BtnUpgradeTimegossip.interactable = false;
            }
        }
        
        private void SetTextLevelSpeed()
        {
            Tweener tweener = this.View.textLevelSpeed.transform.DOPunchScale(Vector3.one * 0.1f, 0.5f, 10, 1);
            this.View.textLevelSpeed.text = "Lvl." + this.userLocalDataController.CurrentLevelSpeed.ToString();
            tweener.Play();
        }
        
        private void SetTextLevelTimeGossip()
        {
            Tweener tweener = this.View.textLevelTimeGossip.transform.DOPunchScale(Vector3.one * 0.1f, 0.5f, 10, 1);
            this.View.textLevelTimeGossip.text = "Lvl." + this.userLocalDataController.CurrentLevelTimeGossip.ToString();
            tweener.Play();
        }
        
        private void UpdatePriceSpeed()
        {
            var currentPrice = this.userLocalDataController.CurrentPriceSpeed;
            this.View.priceTextSpeed.text = currentPrice.ToString();

            if (this.inventoryDataController.GetCurrencyValue() < currentPrice)
            {
                this.View.priceTextSpeed.transform.gameObject.SetActive(false);
                this.View.btnAdsSpeed.gameObject.SetActive(true);
            }
            else
            {
                this.View.priceTextSpeed.transform.gameObject.SetActive(true);
                this.View.btnAdsSpeed.gameObject.SetActive(false);
            }
        }
        
        private void UpdatePriceTimeGossip()
        {
            var currentPrice = this.userLocalDataController.CurrentPriceTimeGossip;
            this.View.priceTextTimeGossip.text = currentPrice.ToString();

            if (this.inventoryDataController.GetCurrencyValue() < currentPrice)
            {
                this.View.priceTextTimeGossip.transform.gameObject.SetActive(false);
                this.View.btnAdsTimeGossip.gameObject.SetActive(true);
            }
            else
            {
                this.View.priceTextTimeGossip.transform.gameObject.SetActive(true);
                this.View.btnAdsTimeGossip.gameObject.SetActive(false);
            }
        }

        private void OnAdsUpgradeSpeed()
        {
            this.adServiceWrapper.ShowRewardedAd(StaticValue.RewardAdsPlacement.UpgradeSkill, () =>
            {
                this.UpgradeSkill(CategorySkill.Speed);
            });
        }
        
        private void OnAdsUpgradeTimeGossip()
        {
            this.adServiceWrapper.ShowRewardedAd(StaticValue.RewardAdsPlacement.UpgradeSkill, () =>
            {
                this.UpgradeSkill(CategorySkill.TimeGossip);
            });
        }

        private void OnClosePopUp()
        {
            this.SignalBus.Fire(new OnClosePopUp());
            this.CloseView();
        }
        
    }
}