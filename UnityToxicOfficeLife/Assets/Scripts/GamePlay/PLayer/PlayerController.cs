namespace TheOneStudio.HyperCasual.GamePlay.PLayer
{
    using Joystick_Pack.Scripts.Joysticks;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.GamePlay.Tutorial.Data;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.Signal.Player;
    using UnityEngine;
    using Zenject;

    public class PlayerController : MonoBehaviour
    {
        #region Inject

        [Inject] private SignalBus         signalBus;
        [Inject] private TutorialLocalData tutorialLocalData;
        [Inject] private TutorialLocalDataController tutorialLocalDataController;

        #endregion

        public ArrowRotation             arrowRotation;
        public PlayerMovement            playerMovement;
        public VariableJoystick          joystick;
        public TimeGossip                timeGossip;
        public PlayerAnimationController playerAnimationController;
        public ParticleSystem            particleSystem;
        public GameObject                tutorialJoystick;

        public BaseMission CurrentMissionInteract;

        private Collider2D collider2D;

        private void Awake()
        {
            this.collider2D = this.GetComponent<Collider2D>();

            this.signalBus.Subscribe<VFXPlayerFinishSignal>(this.PlayParticle);
            this.signalBus.Subscribe<DisablePlayerSignal>(this.DisablePlayer);
            this.signalBus.Subscribe<EnablePlayerSignal>(this.EnablePlayer);
            
            this.joystick.OnTouch += this.HideTut;
            this.CheckShowTutorialJoystick();
        }

        public void HideTut()
        {
            if(!this.tutorialJoystick) return;
            
            this.tutorialLocalDataController.PassTutorialJoystick();
            this.tutorialJoystick.SetActive(false);
        }
        
        public void CheckShowTutorialJoystick()
        {
            if(!this.tutorialJoystick) return;
            
            if (this.tutorialLocalData.IsTutorialJoystickShown)
            {
                this.tutorialJoystick.SetActive(true);
            }
            else
            {
                this.tutorialJoystick.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            this.signalBus.Unsubscribe<VFXPlayerFinishSignal>(this.PlayParticle);
            this.signalBus.Unsubscribe<DisablePlayerSignal>(this.DisablePlayer);
            this.signalBus.Unsubscribe<EnablePlayerSignal>(this.EnablePlayer);
        }

        protected void DisablePlayer() { this.collider2D.enabled = false; }

        protected void EnablePlayer() { this.collider2D.enabled = true; }

        private void PlayParticle() { this.particleSystem.Play(); }
        
        
    }
}