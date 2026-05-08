namespace TheOneStudio.HyperCasual.GamePlay.Element.SpreadGossip
{
    using System;
    using System.Collections;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using Spine.Unity;
    using TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using UnityEngine;
    using Zenject;

    public class ScannerGossip : MonoBehaviour
    {
        #region Component

        public SkeletonAnimation skeletonAnimation;

        #endregion
        
        #region PRIVATE

        private float scanDuration = 6f; // Duration for one full scan
        private float showDuration = 2f; // Duration for show
        
        #endregion

        #region Inject

        [Inject] private ScreenManager screenManager;
        [Inject] private SignalBus     SignalBus;

        #endregion
        
        private Sequence sequence;
        
        private void Awake() { this.ResetAtribute(); }

        public void ScannerEnter()
        {
            this.sequence = DOTween.Sequence();
            this.ResetAtribute();

            sequence.Append(transform.DOScale(Vector3.one, this.showDuration));
            sequence.Append(transform.DORotate(new Vector3(0, 0, 360), this.scanDuration, RotateMode.FastBeyond360));
            sequence.Append(transform.DOScale(Vector3.zero, this.scanDuration));
            this.sequence.SetLoops(-1);
        }

        public void ScannerExit()
        {
            this.sequence.Kill();
            this.sequence   = DOTween.Sequence();
            sequence.Append(transform.DOScale(Vector3.zero, this.showDuration));
        }

        protected void ResetAtribute()
        {
            transform.localScale = Vector3.zero;
            transform.rotation   = Quaternion.Euler(0f, 0f, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            
            var skeletonData = this.skeletonAnimation.SkeletonDataAsset.name;
            if (other.gameObject.CompareTag("Player"))
                this.screenManager.OpenScreen<DialogueOptionPresenter, DialogueModel>(new DialogueModel(null)
                {
                    OptionSelected             = new DialogueModel.Pair<string, string>("GossipFail", skeletonData),
                    OnColoseViewOptionSelected = this.OnClose, 
                    OnBinData                  = this.BindData,
                    isFail                     = true
                });
        }
        
        public void BindData()
        {
            this.SignalBus.Fire(new OnOpenPopUp());
            this.SignalBus.Fire(new RespawnPlayerSignal());
        }
        
        public void OnClose()
        {
            this.SignalBus.Fire(new OnClosePopUp());
        }
    }
}