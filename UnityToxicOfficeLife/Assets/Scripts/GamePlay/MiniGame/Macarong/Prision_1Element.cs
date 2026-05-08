namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal.MacarongSignal;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class Prision_1Element : ElementAbstract
    {
        public TextMeshProUGUI text;
        public GameObject      image;

        public Image  iconFill;
        public Action Complete;

        public override string missionName { get; set; } = "Find Henry!";

        protected void Awake()
        {
            this.GetComponent<Collider2D>().enabled =  false;
            this.Complete                           += this.EndMission;

        }

        public override void StartMission()
        {
            base.StartMission();
            this.GetComponent<Collider2D>().enabled = true;
            this.ShowIcon();
            
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                this.iconFill.DOFillAmount(1, 4f).OnComplete(this.OnComplete);
            }
        }
        
        
        protected void OnTriggerExit2D(Collider2D other)
        {
            this.ResetFill();
        }

        protected void OnComplete()
        {
            this.screenManager.OpenScreen<DialogueOptionPresenter, DialogueModel>(new DialogueModel(null)
            {
                OptionSelected             = new DialogueModel.Pair<string, string>("MacarongDialogue", "henry_SkeletonData"),
                OnColoseViewOptionSelected = this.Complete, 
                OnBinData = this.OpenChatMacarong,
                isFail = false
            });
        }
        
        protected void OpenChatMacarong()
        {
            this.signalBus.Fire(new OpenChatMacarongSignal());
        }
        
        protected void ResetFill()
        {
            this.iconFill.DOKill();
            this.iconFill.fillAmount = 0;
        }

        public override void EndMission()
        {
            this.signalBus.Fire(new CloseChatMacarongSignal());
            this.ResetFill();
            this.GetComponent<Collider2D>().enabled = false;
            this.MacarongController.Pass();
            this.HideIcon();
        }
        
        private void ShowIcon()
        {
            this.image.gameObject.SetActive(true);
            this.text.gameObject.SetActive(true);
        }
        
        private void HideIcon()
        {   
            this.image.gameObject.SetActive(false);
            this.text.gameObject.SetActive(false);
        }
    }
}