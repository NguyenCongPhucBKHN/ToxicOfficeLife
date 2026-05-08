namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System;
    using DG.Tweening;
    using UnityEngine;
    using UnityEngine.UI;

    public class SliderRescues : MonoBehaviour
    {
        public  Action  OnComplete;
        public  Slider  Slider;
        private Tweener tween;

        public void StartFill()
        {
            this.gameObject.SetActive(true);
            this.tween = DOTween.To(
                    getter: () => this.Slider.value,
                    setter: value =>
                    {
                        this.Slider.value = value;
                    },
                    endValue: 1,
                    duration: 5f
                ).SetUpdate(true)
                .OnComplete(this.Complete);
        }

        public void Complete() { this.OnComplete?.Invoke(); }

        public void ResetSlider()
        {
            this.tween.Kill();
            this.Slider.value = 0;
        }
    }
}