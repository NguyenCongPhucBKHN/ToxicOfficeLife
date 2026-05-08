namespace TheOneStudio.HyperCasual.GamePlay.Tutorial.Minigame
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DG.Tweening;
    using TheOneStudio.HyperCasual.GamePlay.MiniGame.ConnectSpread;
    using UnityEngine;

    public class SpreadTut : MonoBehaviour
    {
        public  Transform       posParent;
        private List<Transform> listPos = new List<Transform>();

        private Tweener tween;

        //info
        private Transform currentPoint;
        private Transform nextPoint;
        
        //Component
        [SerializeField] private ChatElement chatElement;
        [SerializeField] private Transform   hand;
        
        private void Awake()
        {
            this.LoadComponent();
            this.currentPoint = this.listPos[0];
            this.nextPoint    = this.listPos[1];
            this.MoveHand();
            
            this.chatElement.OnFinish += this.EndDrag;
        }
        
        private void OnDestroy()
        {
            this.chatElement.OnFinish -= this.EndDrag;
        }
        
        private void LoadComponent()
        {
            this.listPos = this.posParent.GetComponentsInChildren<Transform>().ToList();
        }
        
        protected void MoveHand()
        {
            this.tween.Kill();
            this.hand.transform.position = this.currentPoint.position;
            this.tween = this.hand.transform.DOMove(this.nextPoint.position, 1.5f)
                .SetEase(Ease.Linear)
                .SetLoops(-1);
            this.tween.Play();
        }

        protected void EndDrag(ObjectToSpread objectToSpread)
        {
            this.RemoveElementAt(0);
            if (this.listPos.Count == 0)
            {
                //xong tutorial
                this.gameObject.SetActive(false);
                return;
            }
            this.currentPoint = this.listPos?[0];
            this.nextPoint = this.listPos?.Count > 1 ? this.listPos[1] : null;
            this.MoveHand();
        }

        protected void RemoveElementAt(int index) { this.listPos.RemoveAt(index); }
    }
}