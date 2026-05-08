namespace TheOneStudio.HyperCasual.Screen.IAP
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using GameFoundation.Scripts.AssetLibrary;
    using GameFoundation.Scripts.Utilities.Extension;
    using TheOneStudio.UITemplate.UITemplate.Blueprints;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class ShopIAPModel
    {
        public GameObject          Source   { get; set; }
        public string              Id       { get; set; }
        public List<ShopIAPRecord> ListItem { get; set; }
    }
    
    public class ShopIAPItem : MonoBehaviour
    {
        [field: SerializeField] private string   id;
        [field: SerializeField] private TMP_Text textCost;
        [field: SerializeField] private TMP_Text textTitle;
        [field: SerializeField] private List<Image> imageReward;
        [field: SerializeField] private List<TMP_Text> textValue;
        [field: SerializeField] private Button   buttonBuy;
        [field: SerializeField] private GameObject source;
        
        [Inject] private UITemplateShopPackBlueprint shopPackBlueprint;
        [Inject] private IGameAssets                 gameAssets;
        
        public Action<ShopIAPModel> OnClick { get; set; }
        
        private ShopIAPModel model;
        private void Awake()
        {
            this.GetCurrentContainer().Inject(this);
            this.buttonBuy.onClick.AddListener(() => this.OnClick.Invoke(this.model));
            this.Init();
        }

        public void Init()
        {
            var shopPackRecord = this.shopPackBlueprint.GetPack().Find(item => item.Id == this.id);
            if (shopPackRecord == null)
            {
                Debug.LogError($"NNP Debug: shopPackRecord is null with id {this.id}, please check again your id");
                return;
            }
            
            // Update ui
            this.textCost.text = shopPackRecord.DefaultPrice;
            this.textTitle.text = shopPackRecord.Name;
            for (var i = 0; i < shopPackRecord.RewardIdToRewardDatas.Count; i++)
            {
                this.textValue[i].text = shopPackRecord.RewardIdToRewardDatas.ElementAt(i).Value.RewardValue.ToString();
                if (shopPackRecord.RewardIdToRewardDatas.ElementAt(i).Value.RewardIcon != "")
                {
                    this.imageReward[i].sprite = this.gameAssets.LoadAssetAsync<Sprite>(shopPackRecord.RewardIdToRewardDatas.ElementAt(i).Value.RewardIcon).Result;;
                }
            }

            var listReward = new List<ShopIAPRecord>();
            for (var i = 0; i < ListExtensions.Count(shopPackRecord.RewardIdToRewardDatas); i++)
            {
                listReward.Add(new ShopIAPRecord()
                {
                    Count    = shopPackRecord.RewardIdToRewardDatas.ElementAt(i).Value.RewardValue,
                    TypeItem = (ETypeItem) Enum.Parse(typeof(ETypeItem), shopPackRecord.RewardIdToRewardDatas.ElementAt(i).Value.RewardValue.ToString()),
                });
            }

            this.model = new ShopIAPModel()
            {
                Source = this.source,
                Id = this.id,
                ListItem = listReward,
            };
        }
        
    }
    
    [System.Serializable]
    public class ShopIAPRecord
    {
        public ETypeItem TypeItem { get; set; }
        public int Count { get; set; }
    }

    public enum ETypeItem
    {
        RemoveAds,
        Coin,
        Ticket,
        Diamond,
        Star,
    }
}