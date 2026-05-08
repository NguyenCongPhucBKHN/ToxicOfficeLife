namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.ConnectSpread
{
    using System;
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.AssetLibrary;
    using TheOneStudio.HyperCasual.Models.Static;
    using UnityEngine;
    using Zenject;

    public class Obstacle : MonoBehaviour
    {
        public Transform[] targetPoints;
        public float       moveDuration = 1f;
        
        private SpriteRenderer spriteRenderer;
        public  NameCharacter  nameCharacter;

        private string nameAct => this.nameCharacter.ToString();
        
        #region Inject

        [Inject] private IGameAssets gameAssets;

        #endregion

        private Tweener tweener;
        
        private async void Awake()
        {
            this.spriteRenderer        = this.GetComponent<SpriteRenderer>();
            this.spriteRenderer.sprite = await this.gameAssets.LoadAssetAsync<Sprite>(this.nameAct);
        }
        
        private void Start() { this.MoveObject(); }

        void MoveObject()
        {
            this.transform.position = this.targetPoints.First().position;
            var lisPoint = this.targetPoints.Select(point => point.position).ToArray();
            this.tweener = this.transform.DOPath(lisPoint, moveDuration, PathType.Linear, PathMode.TopDown2D)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);
        }
        
        public void PlayTween()
        {
            this.tweener.Play();
        }
        
        public void RestartTween()
        {
            this.tweener.Restart();
        }
        
        public void PauseTween()
        {
            this.tweener.Pause();
        }
        
        public void KillTween()
        {
            this.tweener.Kill();
        }
    }
}