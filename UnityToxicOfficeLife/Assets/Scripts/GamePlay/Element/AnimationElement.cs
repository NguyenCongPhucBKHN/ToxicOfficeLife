namespace TheOneStudio.HyperCasual.GamePlay.Element
{
    using DG.Tweening;
    using UnityEngine;

    public class AnimationElement : MonoBehaviour
    {
        private void Awake()
        {
            Tweener tweener = transform.DOMoveY(transform.position.y + .1f, 1).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);

            tweener.Play();
        }
    }
}