namespace TheOneStudio.HyperCasual.Screen
{
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.UITemplate.UITemplate.Scripts.ThirdPartyServices;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class MiniGameScreenView : BaseView
    {
        [SerializeField] private Button btnReplay;
        [SerializeField] private Button btnSkip;

        public Button BtnReplay => this.btnReplay;
        public Button BtnSkip   => this.btnSkip;
    }

    [ScreenInfo(nameof(MiniGameScreenView))]
    public class MiniGameScreenPresenter : BaseScreenPresenter<MiniGameScreenView>
    {
        private readonly MiniGameManager            miniGameManager;
        private readonly ScreenManager              screenManager;
        private readonly UITemplateAdServiceWrapper adServiceWrapper;

        #region Inject

        

        #endregion
        public MiniGameScreenPresenter(SignalBus signalBus,
            MiniGameManager miniGameManager,
            ScreenManager screenManager,
            UITemplateAdServiceWrapper adServiceWrapper) : base(signalBus)
        {
            this.miniGameManager  = miniGameManager;
            this.screenManager    = screenManager;
            this.adServiceWrapper = adServiceWrapper;
        }
        
        public override async UniTask BindData() { }

        protected override void OnViewReady()
        {
            base.OnViewReady();
            this.View.BtnReplay.onClick.AddListener(this.OnReplayButtonClicked);
            this.View.BtnSkip.onClick.AddListener(this.OnSkipButtonClicked);
        }

        private void OnSkipButtonClicked()
        {
            this.CloseSpreadMiniGameScreen();
        }

        private void OnReplayButtonClicked()
        {
            this.miniGameManager.ReloadCurrenMiniGame();
        }
        
        protected void CloseSpreadMiniGameScreen()
        {
            this.screenManager.OpenScreen<SpreadWinPopUpPresenter>();
           
        }
    }
}