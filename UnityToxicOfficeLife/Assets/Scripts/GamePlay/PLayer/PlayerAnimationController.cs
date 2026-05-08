namespace TheOneStudio.HyperCasual.GamePlay.PLayer
{
    using System;
    using Spine.Unity;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Signal.Player;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using UnityEngine;
    using Zenject;

    public class PlayerAnimationController : MonoBehaviour
    {
        private const string IdleAnimationName = "Idle";
        private const string TalkAnimationName = "Talk";

        public SkeletonAnimation SkeletonAnimation  => this.GetComponentInChildren<SkeletonAnimation>();
        
        [Inject] private SignalBus                         signalBus;
        [Inject] private UITemplateInventoryDataController inventoryDataController;
        
        private void Awake()
        {
            
            this.ChangeSkin();
            this.signalBus.Subscribe<ChangeSkinSignal>(this.ChangeSkin);
        }

        private void OnDestroy()
        {
            this.signalBus.Unsubscribe<ChangeSkinSignal>(this.ChangeSkin);
        }

        public void SetIdleAnimation() { SetAnimationState(IdleAnimationName); }

        public void SetTalkAnimation() { SetAnimationState(TalkAnimationName); }

        public void ChangeSkin()
        {
            var skinAddress = this.inventoryDataController.GetCurrentItemSelected(CategoryItem.Character.ToString());
            this.SkeletonAnimation.initialSkinName = char.ToUpper(skinAddress[0]) + skinAddress.Substring(1);
            this.SkeletonAnimation.Initialize(true);
        }

        private void SetAnimationState(string anim) { this.SkeletonAnimation.state.SetAnimation(0, anim, true); }
    }
}