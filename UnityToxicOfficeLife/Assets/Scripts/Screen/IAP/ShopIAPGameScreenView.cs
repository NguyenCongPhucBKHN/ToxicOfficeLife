namespace TheOneStudio.HyperCasual.Screen.IAP
{
    using System.Collections.Generic;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using TheOneStudio.UITemplate.UITemplate.Services;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class ShopIAPGameScreenView : BaseView
    {
        public List<UITemplateCurrencyView> currencyViews;
        
        [Header("Iap Item")]
        public List<ShopIAPItem> iapItems;
        public Button buttonClose;
    }
    
    [ScreenInfo(nameof(ShopIAPGameScreenView))]
    public class ShopIAPScreenPresenter : UITemplateBaseScreenPresenter<ShopIAPGameScreenView>
    {
        private readonly DiContainer           diContainer;
        private readonly UITemplateIapServices iapServices;

        public ShopIAPScreenPresenter(SignalBus signalBus, DiContainer diContainer, UITemplateIapServices iapServices) : base(signalBus)
        {
            this.diContainer = diContainer;
            this.iapServices = iapServices;
        }

        protected override void OnViewReady()
        {
            base.OnViewReady();
            this.View.buttonClose.onClick.AddListener(this.OnCloseClick);
            this.View.iapItems.ForEach(item => item.OnClick = this.OnBuyItem);
            this.View.currencyViews.ForEach(item => this.diContainer.Inject(item));
        }

        private void OnCloseClick()
        {
            this.SignalBus.Fire(new OnClosePopUp());
            this.CloseView();
        }

        public override UniTask BindData()
        {
            this.SignalBus.Fire(new OnOpenPopUp());
            return UniTask.CompletedTask;
        }
        
        public void OnBuyItem(ShopIAPModel iapItemModel)
        {
            this.iapServices.BuyProduct(
                source: iapItemModel.Source,
                productId: iapItemModel.Id,
                onComplete: s =>
                {
                    Debug.Log($"NNP Debug: Buy {iapItemModel.Id} success");
                    iapItemModel.ListItem.ForEach(item =>
                    {
                        
                    });
                },
                onFail: s =>
                {
                    Debug.Log($"NNP Debug: Buy {iapItemModel.Id} fail :((");
                }); 
        }
    }
}
