namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System;
    using Cysharp.Threading.Tasks;
    using TheOneStudio.HyperCasual.GamePlay.Element.Abstract;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.MacarongSignal;
    using UnityEngine;
    using UnityEngine.Serialization;
    using Zenject;

    public class Prision_2Element : ElementAbstract
    {
        [Inject] private SignalBus          signalBus;
        public           SliderRescues      sliderRescues;
        public           MacarongController macarongController;

        public override string missionName { get; set; } = "Hold the key and rescue Henry!";

        private void Awake()
        {
            this.GetComponent<Collider2D>().enabled =  false;
            this.sliderRescues.OnComplete           += this.EndMission;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                this.sliderRescues.StartFill();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                this.sliderRescues.ResetSlider();
        }

        public override void StartMission()
        {
            base.StartMission();
            this.GetComponent<Collider2D>().enabled = true;
        }

        public async override void EndMission()
        {
            this.GetComponent<Collider2D>().enabled = false;
            this.gameObject.SetActive(false);
            this.signalBus.Fire(new VFXPlayerFinishSignal());
            this.macarongController.evilController.Respawn();
            await UniTask.Delay(TimeSpan.FromSeconds(1.5f));
            this.signalBus.Fire(new OpenChatMacarongSignal());
            this.screenManager.OpenScreen<SpreadWinPopUpPresenter>();
        }
    }
}