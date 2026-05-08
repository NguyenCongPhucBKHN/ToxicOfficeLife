namespace TheOneStudio.HyperCasual.GamePlay.Element.SpreadGossip
{
    using System.Threading.Tasks;
    using DG.Tweening;
    using TheOneStudio.HyperCasual.GamePlay.Element.Abstract;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.Player;
    using UnityEngine;
    using UnityEngine.UI;

    public class HeallingGossip : TriggerPlayer
    
    {
        
        public FakeTalk fakeTalk;
        protected override void Awake()
        {
            base.Awake();
            this.GetCurrentTime();
            this.signalBus.Subscribe<UpgradeTimeSignal>(this.GetCurrentTime);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            this.signalBus.Unsubscribe<UpgradeTimeSignal>(this.GetCurrentTime);
        }

        public void GetCurrentTime()
        {
            this.TimeToFinish = this.userLocalDataController.CurrentTimeGossip;
        }

        public ScannerGossip scannerGossip;

        protected override float TimeToFinish { get; set; } = 12f;
        protected override void StartTrigger()
        {
            base.StartTrigger();
            this.fakeTalk.OnEnterCircle();
            this.playerController.timeGossip.ShowTimeGossip();
            this.scannerGossip.ScannerEnter();
            this.playerController.timeGossip.iconFill.DOFillAmount(1, this.TimeToFinish).OnComplete(this.OnCompleteTrigger);
        }
        
        protected override void ExitTrigger()
        {
            base.ExitTrigger();
            this.fakeTalk.OnExitCircle();
            this.playerController.timeGossip.HideTimeGossip();
            this.scannerGossip.ScannerExit();
            this.playerController.timeGossip.ResetTimeGossip(); 
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            this.GetComponent<SpriteRenderer>().enabled = true;
        }

        protected override void OnExit()
        {
            base.OnExit();
            this.GetComponent<SpriteRenderer>().enabled = false;
        }

        protected async override void OnCompleteTrigger()
        {
            base.OnCompleteTrigger();
            this.signalBus.Fire(new VFXPlayerFinishSignal());
            this.signalBus.Fire(new DisablePlayerSignal());
            this.signalBus.Fire(new GossipAcquiredSignal());
            await Task.Delay(2000);
            
            this.signalBus.Fire(new EnablePlayerSignal());
            this.signalBus.Fire(new OnOpenPopUpChatSignal());
        }
    }
}