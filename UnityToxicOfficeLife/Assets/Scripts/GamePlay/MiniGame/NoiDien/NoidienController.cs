namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.NoiDien
{
    using System;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using SoftBody2D.Base.Drag;
    using TheOneStudio.HyperCasual.Screen;
    using UnityEngine;
    using Zenject;

    public class NoidienController : MonoBehaviour
    {
        #region Inject

        [Inject] private ScreenManager        screenManager;
        [Inject] private SignalBus            signalBus;
        [Inject] private DragHandleController dragHandleController;

        #endregion

        public  Action OnComplete;
        public  int    NumberToWin;
        private int    CurrentNumber = 0;

        private void Awake()
        {
            this.CurrentNumber = 0;
            this.dragHandleController.OnInit();
            this.OnComplete += this.CheckForWin;
        }

        private void OnDestroy() { this.OnComplete -= this.CheckForWin; }

        protected async void CheckForWin()
        {
            this.CurrentNumber++;
            if (this.CurrentNumber == this.NumberToWin)
            {
                Debug.LogError("Win");
                await UniTask.Delay(1000);
                this.screenManager.OpenScreen<SpreadWinPopUpPresenter>();
            }
        }
    }
}