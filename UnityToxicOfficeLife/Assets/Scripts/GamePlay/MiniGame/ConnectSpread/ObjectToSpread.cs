namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.ConnectSpread
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.Utilities.Extension;
    using TheOneStudio.HyperCasual.Models.Static;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class ObjectToSpread : MonoBehaviour
    {
        Sequence sequence;

        public int          statNeedWow = 1;
        public List<Image>  list;
        public Stack<Image> userList = new Stack<Image>();

        public NameCharacter nameCharacter;

        private string         nameAct => this.nameCharacter.ToString();
        private SpriteRenderer spriteRenderer;

        #region Inject

        [Inject] private IGameAssets gameAssets;

        #endregion

        private void OnInit()
        {
            if(this.statNeedWow <= 1) return;
            for (int i = 0; i < this.statNeedWow; i++)
            {
                this.list[i].gameObject.SetActive(true);
                this.userList.Push(this.list[i]);
            }
        }

        

        private async void Awake()
        {
            this.OnInit();
            this.spriteRenderer        = this.GetComponent<SpriteRenderer>();
            this.spriteRenderer.sprite = await this.gameAssets.LoadAssetAsync<Sprite>(this.nameAct);
        }

        public void DecreaseStat()
        {
            if (this.statNeedWow < 0) return;
            this.statNeedWow--;
            if (userList.Count > 0 && this.userList != null)
            {
                var gameObj = this.userList.Peek();
               gameObj.gameObject.SetActive(false);
                this.userList.Pop();
            }
        }

        public bool IsWow() { return this.statNeedWow == 0; }

        public void StartAnimation()
        {
            this.sequence = DOTween.Sequence();
            this.sequence.Append(this.transform.DOScale(Vector3.one * 1.13f, .8f)).SetEase(Ease.Linear);
            this.sequence.Append(this.transform.DOScale(Vector3.one, .8f)).SetEase(Ease.Linear);
            this.sequence.SetLoops(-1);
        }

        public void OnKill() { this.sequence.Kill(); }

        public async void ChangeWow() { this.spriteRenderer.sprite = await this.gameAssets.LoadAssetAsync<Sprite>(this.nameAct + "_wow"); }
    }
}