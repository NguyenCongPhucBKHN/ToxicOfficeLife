namespace TheOneStudio.HyperCasual.Screen
{
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.Presenter;
    using GameFoundation.Scripts.UIModule.ScreenFlow.BaseScreen.View;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Scenes.Utils;
    using UnityEngine.UI;
    using Zenject;

    public class FailOnMapPopUpView : BaseView
    {
        public Button btnRestart;
    }
    
    [PopupInfo(nameof(FailOnMapPopUpView), isOverlay: true)]
    public class FailOnMapPopUpPresenter : UITemplateBasePopupPresenter<FailOnMapPopUpView>
    {

            
        public FailOnMapPopUpPresenter(SignalBus signalBus) : base(signalBus)
        {
        }

        protected override void OnViewReady()
        {
            base.OnViewReady();
            this.View.btnRestart.onClick.AddListener(this.RestartOnMap);
        }

        private void RestartOnMap()
        {
            this.CloseView();
        }

        public async override UniTask BindData()
        {
            this.SignalBus.Fire(new OnOpenPopUp());
            this.SignalBus.Fire(new RespawnPlayerSignal());
        }

        public override void Dispose()
        {
            base.Dispose();
            this.SignalBus.Fire(new OnClosePopUp());
        }
    }
}