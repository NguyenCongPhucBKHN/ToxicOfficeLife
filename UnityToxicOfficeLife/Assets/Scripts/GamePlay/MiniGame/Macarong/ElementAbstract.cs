namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using UnityEngine;
    using Zenject;

    public abstract class ElementAbstract : MonoBehaviour
    {
        [Inject] protected SignalBus          signalBus;
        [Inject] protected ScreenManager      screenManager;
        public             MacarongController MacarongController;
        protected          bool               isStart = false;

        public virtual string missionName { get; set; } = "";

        public virtual void StartMission()
        {
            this.MacarongController.playerController.arrowRotation.SetTargetFinal(transform);
        }

        public virtual void EndMission()
        {
            
        }
    }
}