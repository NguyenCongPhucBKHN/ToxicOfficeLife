namespace TheOneStudio.HyperCasual.GamePlay.Element.Spin
{
    using System.Linq;
    using DG.Tweening;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.UITemplate.UITemplate.Models;
    using TheOneStudio.UITemplate.UITemplate.Models.Controllers;
    using UnityEngine;
    using Zenject;

    public class SpinSkinElement : MonoBehaviour
    {
        [Inject]         SignalBus                         signalBus;
        [Inject] private ScreenManager                     screenManager;
        [Inject] private UITemplateInventoryDataController inventoryDataController;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(other.CompareTag("Player"))
            {
                this.gameObject.SetActive(false);
                var listItems = this.inventoryDataController.GetAllItems()
                    .Where(x => x.CurrentStatus == UITemplateItemData.Status.Unlocked);
                
                if(listItems == null || listItems.Count() == 0)
                {
                    return;
                }
                this.screenManager.OpenScreen<SpinSkinPopUpPresenter>();
            }
        }
    }
}