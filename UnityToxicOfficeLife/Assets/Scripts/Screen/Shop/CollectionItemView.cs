namespace TheOneStudio.HyperCasual.Screen.Shop
{
    using System;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.MVP;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal.Player;
    using TheOneStudio.UITemplate.UITemplate.Models;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Main.Collection.Base;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class CollectionItemView : TViewMono
    {
        [SerializeField] public GameObject      SelectedFrame;
        [SerializeField] public Button          useBtn;
        [SerializeField] public Image           Thumbnail;
        
        public Button UseBtn => this.useBtn;
    }
    
    public class CollectionItemModel : BaseItemCollectionModel
    {
        public Action OnShopItemChangedStatus { get; set; }
    }
    
    public class CollectionItemPresenter : BaseUIItemPresenter<CollectionItemView, CollectionItemModel>
    {
        private readonly UITemplateInventoryDataController inventoryDataController;
        private readonly UITemplateAdServiceWrapper        adServiceWrapper;
        private readonly SignalBus                         signalBus;

        #region Inject
        
        

        #endregion
        
        private CollectionItemModel itemModel;
        
        
        public CollectionItemPresenter(IGameAssets gameAssets,
            UITemplateAdServiceWrapper adServiceWrapper,
            SignalBus signalBus,
            UITemplateInventoryDataController inventoryDataController) : base(gameAssets)
        {
            this.inventoryDataController = inventoryDataController;
            this.adServiceWrapper        = adServiceWrapper;
            this.signalBus               = signalBus;
        }

        public override void OnViewReady()
        {
            base.OnViewReady();
            
        }

        public override void BindData(CollectionItemModel param)
        {
            this.View.UseBtn.onClick.AddListener(this.OnClickUseBtn);
            
            this.itemModel = param;
            this.SetUpImage();
        }
        
       public async void SetUpImage()
        {
            var imageLoad = await this.GameAssets.LoadAssetAsync<Sprite>(this.itemModel.UITemplateItemInventoryData.ItemBlueprintRecord.ImageAddress);
            this.View.Thumbnail.sprite         = imageLoad;
            this.View.Thumbnail.preserveAspect = true;
            this.View.Thumbnail.type           = Image.Type.Simple;

            if (this.inventoryDataController.GetCurrentItemSelected(
                    this.itemModel.UITemplateItemInventoryData.ItemBlueprintRecord.Category) == 
                    this.itemModel.UITemplateItemInventoryData.Id)
            {
                this.View.SelectedFrame.SetActive(true);
            }
            else
            {
                this.View.SelectedFrame.SetActive(false);
            }
        }
       
        private void OnClickUseBtn()
        {
            this.adServiceWrapper.ShowInterstitialAd(StaticValue.InterAdsPlacement.UseItemInterAds, UseItem);

            void UseItem(bool a)
            {
                Debug.LogError(this.itemModel.UITemplateItemInventoryData.Id);
                this.inventoryDataController.UpdateCurrentSelectedItem(this.itemModel.UITemplateItemInventoryData.ItemBlueprintRecord.Category,
                    this.itemModel.UITemplateItemInventoryData.Id);
                this.itemModel.OnShopItemChangedStatus();
                
                this.signalBus.Fire(new ChangeSkinSignal());
            }
            
            
        }

        public override void Dispose()
        {
            base.Dispose();
            this.View.UseBtn.onClick.RemoveListener(this.OnClickUseBtn);
        }
    }
}