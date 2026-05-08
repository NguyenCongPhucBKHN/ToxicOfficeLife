namespace TheOneStudio.HyperCasual.Screen
{
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using GameFoundation.Scripts.Utilities;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.Tutorial.Data;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Screen.IAP;
    using TheOneStudio.HyperCasual.Screen.Shop;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game;
    using TheOneStudio.UITemplate.UITemplate.Blueprints;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class GamePlayScreenView : BaseView
    {
        [Header("-------Button-------")]
        [SerializeField] private Button btnCollection;
        [SerializeField] private Button btnShop;
        [SerializeField] private Button btnUpgrade;
        [SerializeField] private Button btnSkip;
        
        [Header("-------Mission Name-------")]
        [SerializeField] private Transform nameMission;
        [SerializeField] private TextMeshProUGUI nameMissionText;
        
        [Header("-------GossipAcquired-------")]
        [SerializeField] private Transform gossipAcquired;
        
        [Header("-------CheatCREATVE-------")]
        [SerializeField] private Button                 cheatBtn;
        [SerializeField] private UITemplateCurrencyView currencyView;
        [SerializeField] public  TMP_InputField         InputField;
        [SerializeField] private TextMeshProUGUI        levelText;
        
        
        [Header("-------Position Animation-------")]
        public Transform startAnimation, endAnimation;
        public Transform coineSpawner;
        

        public Button                 BtnCollection => this.btnCollection;
        public Button                 BtnShop       => this.btnShop;
        public Button                 BtnUpgrade    => this.btnUpgrade;
        public Button                 BtnSkip       => this.btnSkip;
        public Transform              NameMission   => this.nameMission;
        public TextMeshProUGUI        NameMissionText => this.nameMissionText;
        
        public Transform              GossipAcquired => this.gossipAcquired;
        public UITemplateCurrencyView CurrencyView  => this.currencyView;
        public TextMeshProUGUI        LevelText     => this.levelText;
    }

    [ScreenInfo(nameof(GamePlayScreenView))]
    public class GameplayScreenPresenter : BaseScreenPresenter<GamePlayScreenView>
    {
        #region Inject

        private readonly UITemplateAdServiceWrapper adService;
        private readonly UserLocalData              userLocalData;
        private readonly DataChapterManager         dataChapterManager;
        private readonly GameStateMachine           gameStateMachine;
        private readonly TutorialLocalData          tutorialLocalData;
        private readonly IAudioService              audioService;

        private readonly UITemplateLevelDataController     levelDataController;
        private readonly UITemplateInventoryDataController inventoryDataController;
        private readonly UITemplateItemBlueprint           itemBlueprint;
        private readonly ScreenManager                     screenManager;
        private readonly DiContainer                       diContainer;

        #endregion

        public GameplayScreenPresenter(SignalBus signalBus,
            UITemplateLevelDataController levelDataController,
            UITemplateInventoryDataController inventoryDataController,
            UITemplateItemBlueprint itemBlueprint,
            UITemplateAdServiceWrapper adService,
            UserLocalData userLocalData,
            DataChapterManager dataChapterManager,
            GameStateMachine gameStateMachine,
            TutorialLocalData tutorialLocalData,
            UITemplateInventoryDataController inventoryDataController1,
            IAudioService audioService,
            DiContainer diContainer,
            ScreenManager screenManager) : base(signalBus)

        {
            this.levelDataController     = levelDataController;
            this.inventoryDataController = inventoryDataController;
            this.itemBlueprint           = itemBlueprint;
            this.screenManager           = screenManager;
            this.adService               = adService;
            this.userLocalData           = userLocalData;
            this.dataChapterManager      = dataChapterManager;
            this.gameStateMachine        = gameStateMachine;
            this.tutorialLocalData       = tutorialLocalData;
            this.audioService            = audioService;
            this.diContainer             = diContainer;
        }

        protected override void OnViewReady()
        {
            this.diContainer.Inject(this.View.CurrencyView);
            this.SubcribeSignal();
            
            this.View.BtnCollection.onClick.AddListener(this.OpenCollection);
            this.View.BtnUpgrade.onClick.AddListener(() => this.screenManager.OpenScreen<UpgradePopUpPresenter>());
            this.View.BtnShop.onClick.AddListener(() => this.screenManager.OpenScreen<ShopIAPScreenPresenter>());
        }

        protected void SubcribeSignal()
        {
            this.SignalBus.Subscribe<TakeCoinSignal>(this.TakeCoin);
            this.SignalBus.Subscribe<ShowMissionGamePlaySignal>(this.AnimationForMissionName);
            this.SignalBus.Subscribe<GossipAcquiredSignal>(this.ShowGossipAcquired);
        }
        
        private void OpenCollection() { this.screenManager.OpenScreen<CollectionPopUpPresenter>(); }

        public override async UniTask BindData()
        {
        }
        

        public void AnimationForMissionName()
        {
            this.GetDataMissionName();
            this.View.NameMission.transform.position = this.View.startAnimation.position;
            this.View.NameMission.transform.localScale = Vector3.zero;
            var sequence = DOTween.Sequence();
            sequence.Append(this.View.NameMission.DOScale(Vector3.one, 1.5f).SetEase(Ease.OutQuad));
            sequence.Join(this.View.NameMission.DOMove(this.View.endAnimation.position, 2f).SetEase(Ease.InBack));
            
        }
        
        
        
        protected void GetDataMissionName()
        {
            this.View.NameMissionText.text = this.dataChapterManager.FormatNameMission();
        }
        
        public void ShowGossipAcquired()
        {
            this.View.GossipAcquired.transform.localScale = new Vector3(1,0,1) ;
            
            Tweener tweener = this.View.GossipAcquired.transform.DOScaleY(1, 2f).SetEase(Ease.OutCubic);
            tweener.Play();
            tweener.OnComplete(() => this.View.GossipAcquired.transform.localScale = new Vector3(1, 0, 1));
        }
        
        private async void OnClickSkipLevel()
        {
#if CREATIVE
            this.View.BtnSkip.interactable = false;
            FixBug();
            async void FixBug()
            {
                await UniTask.Delay(3000);
                this.View.BtnSkip.interactable = true;
            }
#endif
            if (!this.adService.IsRewardedAdReady(StaticValue.RewardAdsPlacement.SkipLevelReward))
            {
                // this.screenManager.OpenScreen<NoAdsLeftPopupPresenter>();
                return;
            }

            this.adService.ShowRewardedAd(StaticValue.RewardAdsPlacement.SkipLevelReward, OnSkipRewarded);

            void OnSkipRewarded()
            {
                this.SetTextLevel();
            }
        }
        
        private void TakeCoin()
        {
            this.inventoryDataController.AddCurrency(10, startAnimationRect: this.View.coineSpawner as RectTransform, minAnimAmount:1, maxAnimAmount:1);
        }

        private void PlayFxWin()
        {
            // this.vfxManager.SpawnVFX(StaticValue.VFX.VfxConfetti, this.View.leftVfx.position, rotation: Quaternion.Euler(StaticValue.VFX.VfxLeftConfettiRotation), scale: StaticValue.VFX.VfxScale);
            // this.vfxManager.SpawnVFX(StaticValue.VFX.VfxConfetti, this.View.rightVfx.position, rotation: Quaternion.Euler(StaticValue.VFX.VfxRightConfettiRotation), scale: StaticValue.VFX.VfxScale);
        }

        private void SetTextLevel() { this.View.LevelText.text = "Level " + this.levelDataController.GetCurrentLevelData.Level; }
    }
}