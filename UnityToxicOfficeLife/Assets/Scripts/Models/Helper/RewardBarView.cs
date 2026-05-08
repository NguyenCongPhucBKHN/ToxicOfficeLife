namespace TheOneStudio.HyperCasual.Models.Helper
{
    using System.Collections.Generic;
    using DG.Tweening;
    using TMPro;
    using UnityEngine;

    public class RewardBarView : MonoBehaviour
    {
        [SerializeField] public  TextMeshProUGUI     rewardToShowMoney;
        [SerializeField] public  TextMeshProUGUI     rewardToShowClaim;
        [SerializeField] private List<BoxCollider2D> ListRewardGameObjects;

        private int     rewardValue;
        private Tweener tweener;
        public  int     GetReward => this.rewardValue;

        void Start()
        {
            this.tweener = this.transform.DOLocalMoveX(373, 1)
                .SetEase(Ease.InOutCubic)
                .SetLoops(-1, LoopType.Yoyo);
            DOTween.timeScale = 1;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            {
                var multiplier = other.gameObject.name;
                this.rewardValue            = int.Parse(multiplier);
                this.rewardToShowMoney.text = "+" + (int.Parse(multiplier) * 10);
                this.rewardToShowClaim.text = "x" + int.Parse(multiplier);
            }
        }

        public void StartSlider() { this.tweener.Play(); }

        public void StopSlider() { this.tweener.Pause(); }

        public void RestartSlider() { this.tweener.Restart(); }

        public void EnableReward()
        {
            foreach (var rewardGameObject in this.ListRewardGameObjects)
            {
                rewardGameObject.enabled = true;
            }
        }

        public void DisableReward()
        {
            foreach (var rewardGameObject in this.ListRewardGameObjects)
            {
                rewardGameObject.enabled = false;
            }
        }
    }
}