namespace TheOneStudio.HyperCasual.GamePlay.Element.Abstract
{
    using System;
    using Cysharp.Threading.Tasks.Triggers;
    using DG.Tweening;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.GamePlay.PLayer;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Signal;
    using UnityEngine;
    using UnityEngine.Serialization;
    using UnityEngine.UI;
    using Zenject;

    public abstract class TriggerPlayer : MonoBehaviour
    {
        #region Private

        protected         bool  isStarting = false;
        protected virtual float TimeToFinish { get; set; } = 1f;

        #endregion

        #region Component

        protected PlayerController playerController;

        #endregion

        #region Inject

        [Inject] protected SignalBus               signalBus;
        [Inject] protected   UserLocalDataController userLocalDataController;

        #endregion

        public BaseMission BaseMission;

        protected virtual void Awake()
        {
            this.BaseMission.OnEnter += this.OnEnter;
            this.BaseMission.OnExit  += this.OnExit;
        }

        protected virtual void OnDestroy()
        {
            this.BaseMission.OnEnter -= this.OnEnter;
            this.BaseMission.OnExit  -= this.OnExit;
        }

        protected virtual void OnEnter() { this.isStarting = true; }

        protected virtual void OnExit() { this.isStarting = false; }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!this.isStarting) return;

            if (other.CompareTag("Player"))
            {
                this.playerController                        = other.GetComponent<PlayerController>();
                this.playerController.CurrentMissionInteract = this.BaseMission;
                this.StartTrigger();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!this.isStarting) return;

            if (other.CompareTag("Player"))
            {
                this.ExitTrigger();
            }
        }

        protected virtual void StartTrigger() { }

        protected virtual void ExitTrigger() { }

        protected virtual void OnCompleteTrigger() { }
    }
}