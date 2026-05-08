namespace TheOneStudio.HyperCasual.Screen.Shop
{
    using System.Collections.Generic;
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Models;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class CollectionPopUpView : BaseView
    {
        [SerializeField] public CollectionGridAdapter adapter;
        public                  Button                btnClose;
    }

    [ScreenInfo(nameof(CollectionPopUpView))]
    public class CollectionPopUpPresenter : UITemplateBaseScreenPresenter<CollectionPopUpView>
    {
        #region Inject

        private readonly DiContainer                       diContainer;
        private readonly UITemplateInventoryDataController inventoryDataController;
        private readonly UITemplateAdServiceWrapper        adServiceWrapper;

        #endregion

        private List<CollectionItemModel> listShopItemModels = new();
        private string                    CurrentCategory    = CategoryItem.Character.ToString();

        public CollectionPopUpPresenter(SignalBus signalBus,
            DiContainer diContainer,
            UITemplateInventoryDataController inventoryDataController,
            UITemplateAdServiceWrapper adServiceWrapper) : base(signalBus)
        {
            this.diContainer             = diContainer;
            this.inventoryDataController = inventoryDataController;
            this.adServiceWrapper        = adServiceWrapper;
        }

        protected override void OnViewReady()
        {
            base.OnViewReady();
            this.View.btnClose.onClick.AddListener(this.ClosePopup);
        }

        public async override UniTask BindData()
        {
            await this.InitAdapter(this.CurrentCategory);
            this.SignalBus.Fire(new OnOpenPopUp());
            // this.ScrollItem();
        }

        private async UniTask InitAdapter(string category)
        {
            //Get list model for adapter
            this.GetListItem(category);

            //Init all item in list model
            await this.View.adapter.InitItemAdapter(this.listShopItemModels, this.diContainer);

            // Bind Data Mode Preview
            // this.InitMamaCatModel();
        }

        private void ScrollItem()
        {
            var usedItem      = this.listShopItemModels.FirstOrDefault(x => x.UITemplateItemInventoryData.Id == this.inventoryDataController.GetCurrentItemSelected(this.CurrentCategory));
            var usedItemIndex = this.listShopItemModels.IndexOf(usedItem);
            this.View.adapter.ScrollTo(usedItemIndex == 0 ? 1 : usedItemIndex);
        }

        private void GetListItem(string category)
        {
            this.listShopItemModels = (from record in this.inventoryDataController.GetAllItems()
                // where record.ItemBlueprintRecord.Category == category && record.CurrentStatus == UITemplateItemData.Status.Owned
                select new CollectionItemModel()
                {
                    UITemplateItemInventoryData = record,
                    Category                    = category,
                    OnShopItemChangedStatus     = this.OnCollectionItemChangedStatus,
                }).ToList();
        }

        public void OnCollectionItemChangedStatus() { this.View.adapter.Refresh(); }

        private void ClosePopup()
        {
            this.CloseView();
            this.SignalBus.Fire(new OnClosePopUp());
        }
    }
}