namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.ConnectSpread
{
    using System;
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.GamePlay.Chapter;
    using TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Screen;
    using TMPro;
    using UnityEngine;
    using Zenject;

    public class ChatElement : MonoBehaviour
    {
        [Inject] private ScreenManager   screenManager;
        [Inject] private MiniGameManager miniGameManager;

        private   Vector3     VecDown = new Vector3(0, -.8f, 0);
        public    Action<int> OnComplete;
        protected int         CurrentStep = 0;

        public Action<ObjectToSpread> OnFinish;


        private bool onMove;
        private bool isGameOver;

        private void Awake() { this.OnFinish += this.IncreaseStep; }

        private void OnDestroy() { this.OnFinish -= this.IncreaseStep; }

        private async void OnTriggerEnter2D(Collider2D other)
        {
            if(!this.onMove) return;
            if(this.isGameOver) return;
            if (other.CompareTag("Obstacle"))
            {
                other.GetComponent<Obstacle>().KillTween();
                this.sequence.Kill();
                this.isGameOver = true;
                
                await UniTask.Delay(1000);
                var actor        = other.GetComponent<Obstacle>().nameCharacter.ToString();
                var skeletonData = actor + "_SkeletonData";
                this.screenManager.OpenScreen<DialogueOptionPresenter, DialogueModel>(new DialogueModel(null)
                {
                    OptionSelected             = new DialogueModel.Pair<string, string>("SpreadFail", skeletonData),
                    OnColoseViewOptionSelected = this.Complete,
                    isFail                     = true
                });
                
            }
        }

        protected void Complete() { this.miniGameManager.ReloadCurrenMiniGame(); }

        Sequence sequence;

        public void MoveDirectionTo(Vector3 newPos, ObjectToSpread objectToSpread)
        {
            this.onMove             =  true;
            this.sequence           =  DOTween.Sequence();
            this.transform.position -= this.VecDown;
            this.sequence.Append(this.transform.DOMove(newPos, .3f)).SetEase(Ease.InOutCubic).OnComplete(OnComplete);

            void OnComplete() { this.OnFinish?.Invoke(objectToSpread); }
        }

        protected void IncreaseStep(ObjectToSpread objectToSpread)
        {
            this.onMove = false;
            this.transform.position += this.VecDown;
            this.CurrentStep++;
            objectToSpread.DecreaseStat();
            if (objectToSpread.IsWow())
            {
                //Change Status Wow
                objectToSpread.ChangeWow();
            }

            objectToSpread.StartAnimation();
            this.OnComplete?.Invoke(this.CurrentStep);
        }

        public void Kill() { this.sequence.Kill(); }
    }
}