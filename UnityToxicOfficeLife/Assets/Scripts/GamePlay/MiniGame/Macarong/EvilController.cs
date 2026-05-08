namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.PLayer;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal.MacarongSignal;
    using UnityEngine;
    using Zenject;

    public class EvilController : MonoBehaviour
    {
        [Inject] private ScreenManager   screenManager;
        [Inject] private MiniGameManager miniGameManager;
        [Inject] private SignalBus       signalBus;

        public PlayerController PlayerController;
        public Transform        startPoint;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // GameOver
                this.screenManager.OpenScreen<DialogueOptionPresenter, DialogueModel>(new DialogueModel(null)
                {
                    OptionSelected             = new DialogueModel.Pair<string, string>("RestartVampire", "Macarong_SkeletonData"),
                    OnColoseViewOptionSelected = this.Complete,
                    OnBinData                  = this.BindData,
                    isFail                     = true
                });
            }
        }

        protected void BindData() { this.signalBus.Fire(new OpenChatMacarongSignal()); }

        private void Complete() { this.miniGameManager.ReloadCurrenMiniGame(); }

        public void Respawn() { transform.position = this.startPoint.position; }
    }
}