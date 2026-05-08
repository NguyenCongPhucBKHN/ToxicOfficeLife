namespace TheOneStudio.HyperCasual.GamePlay.Element.Coin
{
    using System;
    using DG.Tweening;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using UnityEngine;
    using Zenject;

    public class CoinElement : MonoBehaviour
    {
        [Inject] SignalBus signalBus;
        

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(other.CompareTag("Player"))
            {
                this.gameObject.SetActive(false);
                this.signalBus.Fire(new TakeCoinSignal());
            }
        }
    }
}