namespace TheOneStudio.HyperCasual.Screen
{
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using GameFoundation.Scripts.Utilities.Extension;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.Player;
    using TheOneStudio.UITemplate.UITemplate.Blueprints;
    using TheOneStudio.UITemplate.UITemplate.Models;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class SpinSkinPopUpView : BaseView
    {
        //Buton
        public Button btnClose;
        public Button btnSpin;
        public Button btnGet;

        //luckynumber
        public RectTransform ViewPort;
        public RectTransform pagePrefab;

        [Header("-----PhaoHoa-----")] public ParticleSystem ParticleSystem1, ParticleSystem2;
    }

    [PopupInfo(nameof(SpinSkinPopUpView), isOverlay: true)]
    public class SpinSkinPopUpPresenter : UITemplateBasePopupPresenter<SpinSkinPopUpView>
    {
        private readonly UITemplateInventoryDataController inventoryDataController;
        private readonly UITemplateItemBlueprint           itemBlueprint;
        private readonly IGameAssets                       gameAssets;
        private readonly DiContainer                       diContainer;

        public SpinSkinPopUpPresenter(SignalBus signalBus,
            UITemplateInventoryDataController inventoryDataController,
            UITemplateItemBlueprint itemBlueprint,
            IGameAssets gameAssets,
            DiContainer diContainer) : base(signalBus)
        {
            this.inventoryDataController = inventoryDataController;
            this.itemBlueprint           = itemBlueprint;
            this.gameAssets              = gameAssets;
            this.diContainer             = diContainer;
        }

        #region LuckyNumber

        private Vector3 stepPage = new Vector3(-740, 0, 0);

        private int amountStep = 13;

        private Vector3 beginRectTransform = new Vector3();

        #endregion

        Sequence           sequence;
        UITemplateItemData pickedItem;

        protected async override void OnViewReady()
        {
            base.OnViewReady();
            this.View.btnClose.onClick.AddListener(this.ClosePopUp);
            this.View.btnSpin.onClick.AddListener(this.OnClickSpin);
            this.View.btnGet.onClick.AddListener(this.OnClickGet);
        }

        public async override UniTask BindData()
        {
            this.UpdateStatusButton(true);
            this.InitItem();

            this.SignalBus.Fire(new OnOpenPopUp());
            this.View.ViewPort.localPosition = this.beginRectTransform;
        }

        private async void InitItem()
        {
            this.GetRandomItem();

            this.beginRectTransform = this.View.ViewPort.localPosition;
            for (int i = 1; i < this.amountStep; i++)
            {
                var prefab = this.diContainer.InstantiatePrefab(this.View.pagePrefab, this.View.ViewPort);
                foreach (var child in prefab.GetComponentsInChildren<Image>())
                {
                    child.sprite = await this.gameAssets.LoadAssetAsync<Sprite>(this.itemBlueprint.PickRandom().Value.ImageAddress);
                }
            }

            var Prefab = this.diContainer.InstantiatePrefab(this.View.pagePrefab, this.View.ViewPort);
            var iamges = Prefab.GetComponentsInChildren<Image>();
            iamges[0].sprite = iamges[2].sprite
                = await this.gameAssets.LoadAssetAsync<Sprite>(this.itemBlueprint.PickRandom().Value.ImageAddress);

            iamges[1].sprite = await this.gameAssets.LoadAssetAsync<Sprite>(this.pickedItem.ItemBlueprintRecord.ImageAddress);
        }

        private void GetRandomItem() { this.pickedItem = this.inventoryDataController.GetAllItems().Where(x => x.CurrentStatus == UITemplateItemData.Status.Unlocked).PickRandomOrDefault(); }

        private UniTask PreloadItem()
        {
            var list     = this.inventoryDataController.GetAllItems().Select(x => x.ItemBlueprintRecord.ImageAddress).ToList();
            var LoadItem = this.gameAssets.PreloadAsync<Sprite>(StaticValue.SceneName.MainScene, list);

            return UniTask.WhenAll(LoadItem.Select(task => task.ToUniTask()));
        }

        private void UpdateStatusButton(bool isStart)
        {
            if (isStart)
            {
                this.View.btnSpin.gameObject.SetActive(true);
                this.View.btnGet.gameObject.SetActive(false);
            }
            else
            {
                this.View.ParticleSystem1.Play();
                this.View.ParticleSystem2.Play();
                this.View.btnSpin.gameObject.SetActive(false);
                this.View.btnGet.gameObject.SetActive(true);
            }
        }

        private void OnClickGet()
        {
            this.inventoryDataController.SetOwnedItemData(this.pickedItem, true);
            this.SignalBus.Fire(new ChangeSkinSignal());
            this.ClosePopUp();
        }

        private void OnClickSpin() { this.LuckyNumber(); }

        private void LuckyNumber()
        {
            Vector3 targetPos = this.stepPage * this.amountStep;
            this.sequence = DOTween.Sequence();
            this.sequence.Append(this.View.ViewPort.DOLocalMove(targetPos + this.beginRectTransform, 6f)
                    .SetEase(Ease.OutQuad))
                .OnComplete(() => UpdateStatusButton(false));
            ;
        }

        private void ClosePopUp() { this.CloseView(); }

        public override void Dispose()
        {
            base.Dispose();
            this.SignalBus.Fire(new OnClosePopUp());
            this.sequence.Kill();
        }
    }
}