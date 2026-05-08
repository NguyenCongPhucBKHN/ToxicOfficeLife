namespace TheOneStudio.HyperCasual.GamePlay.Element.Abstract
{
    using System;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public abstract class IconCoolDown : MonoBehaviour
    {
        [Inject] protected SignalBus     signalBus;
        [Inject] protected ScreenManager screenManager;
        public             Image         iconFill;
        public             bool          isTrigger = false;


        public Image iconBG;
        protected virtual void Awake() { this.HideTimeGossip(); }

        public void ShowTimeGossip() { this.iconBG.gameObject.SetActive(true); }

        public void HideTimeGossip() { this.iconBG.gameObject.SetActive(false); }

        public void ResetTimeGossip()
        {
            this.iconFill.DOKill();
            this.iconFill.fillAmount = 0;
        }
    }
}