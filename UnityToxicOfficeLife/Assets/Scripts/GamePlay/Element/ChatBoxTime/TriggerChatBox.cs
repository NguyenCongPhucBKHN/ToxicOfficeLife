namespace TheOneStudio.HyperCasual.GamePlay.Element.ChatBoxTime
{
    using DG.Tweening;
    using TheOneStudio.HyperCasual.GamePlay.Element.Abstract;
    using TheOneStudio.HyperCasual.Signal;
    using UnityEngine;

    public class TriggerChatBox : TriggerPlayer
    {
        #region Component

        public ChatIconCountDown chatIconCountDown;

        #endregion
    
        protected override void StartTrigger()
        {
            this.chatIconCountDown.iconFill.DOFillAmount(1,this.TimeToFinish).OnComplete(this.OnCompleteTrigger);
        }

        protected override void ExitTrigger() { this.chatIconCountDown.ResetTimeGossip(); }
        
        protected override void OnEnter()
        {
            base.OnEnter();
            this.chatIconCountDown.ShowTimeGossip();
        }
        
        protected override void OnExit()
        {
            base.OnExit();
            this.chatIconCountDown.HideTimeGossip();
        }

        protected override void OnCompleteTrigger()
        {
            base.OnCompleteTrigger();
            this.signalBus.Fire(new OnOpenPopUpChatSignal());
        }
    }
}