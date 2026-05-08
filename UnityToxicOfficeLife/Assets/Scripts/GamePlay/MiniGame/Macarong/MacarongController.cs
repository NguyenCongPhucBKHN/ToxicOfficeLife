namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System.Collections.Generic;
    using TheOneStudio.HyperCasual.GamePlay.PLayer;
    using TheOneStudio.HyperCasual.Signal.MacarongSignal;
    using TMPro;
    using UnityEngine;
    using Zenject;

    public class MacarongController : MonoBehaviour
    {
        public  PlayerController      playerController;
        public  EvilController        evilController;
        public  List<ElementAbstract> elements;
        public  int                   currentElementIndex = 0;
        public TextMeshProUGUI       textMission;

        #region Inject

        [Inject] protected SignalBus signalBus;

        #endregion

        private void Awake()
        {
            this.signalBus.Subscribe<OpenChatMacarongSignal>(this.OnLocked);
            this.signalBus.Subscribe<CloseChatMacarongSignal>(this.OnUnLock);
        }

        private void OnDestroy()
        {
            this.signalBus.Unsubscribe<OpenChatMacarongSignal>(this.OnLocked);
            this.signalBus.Unsubscribe<CloseChatMacarongSignal>(this.OnUnLock);
        }

        private void Start()
        {
            this.elements[this.currentElementIndex].StartMission();
            this.textMission.text = this.elements[this.currentElementIndex].missionName;
        }

        public void Pass()
        {
            this.evilController.Respawn();
            this.currentElementIndex++;
            this.elements[this.currentElementIndex].StartMission();
            this.textMission.text = this.elements[this.currentElementIndex].missionName;
        }

        protected void OnLocked()
        {
            this.playerController.joystick.ResetJoyStick();
            this.gameObject.SetActive(false);
        }

        protected void OnUnLock() { this.gameObject.SetActive(true); }
    }
}