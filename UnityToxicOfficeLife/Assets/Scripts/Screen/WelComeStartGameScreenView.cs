namespace TheOneStudio.HyperCasual.Screen
{
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class WelComeStartGameScreenView : BaseView
    {
        [SerializeField] private Button btnReplay;
        [SerializeField] private Button btnSkip;

        public Button BtnReplay => this.btnReplay;
        public Button BtnSkip   => this.btnSkip;
    }
    
    [ScreenInfo(nameof(WelComeStartGameScreenView))]
    public class WelComeStartGameScreenPresenter : BaseScreenPresenter<WelComeStartGameScreenView>
    {
        private readonly      ScreenManager screenManager;
        private readonly      MapManager    mapManager;

        public WelComeStartGameScreenPresenter(SignalBus signalBus,
            ScreenManager screenManager,
            MapManager mapManager ) : base(signalBus)
        {
            this.screenManager = screenManager;
            this.mapManager    = mapManager;
        }

        public override async UniTask BindData()
        {
            this.mapManager.PreLoadNextChapter();
        }
        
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
            this.mapManager.ReloadWelcomeGame();
        }
        
        protected void CloseSpreadMiniGameScreen()
        {
            this.screenManager.OpenScreen<SpreadWinPopUpPresenter>();
           
        }
    }
}