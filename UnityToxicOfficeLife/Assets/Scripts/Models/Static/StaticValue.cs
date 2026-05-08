using UnityEngine;

namespace TheOneStudio.HyperCasual.Models.Static
{
    public static class StaticValue
    {
        public static class SceneName
        {
            public static string MainScene => "1.MainScene";
        }

        public class GameElement
        {
            public static string LevelIdPrefix => "level_";
            public static string TutorialPopup => "TutorialPopup";

            //mouse 3   boot 7   huntingcat 10  Gate 12 Electricity 17 Gun 25  Teleport 28
        }

        public class GameVFX
        {
            public static string AttackVFX => "AttackVFX";
        }

        public static class RewardAdsPlacement
        {
            public static string SkipLevelReward          => "SkipLevelReward";
            public static string ShopAdsReward            => "ShopAdsReward";
            public static string ShopNotEnoughMoneyReward => "NotEnoughMoneyReward";
            public static string BonusReward              => "BonusReward";
            public static string SuggestItemClaim         => "SuggestItemClaim";
            public static string UpgradeSkill             => "UpgradeSkill";
        }

        public static class InterAdsPlacement
        {
            public static string RetryLevel         => "RetryLevel";
            public static string WinNextBtn         => "WinNextBtn";
            public static string ShopInterAds       => "ShopInterAds";
            public static string NextLvInterAds     => "NextLvInterAds";
            public static string UseItemInterAds    => "UseItemInterAds";
            public static string SelectShopCategory => "PickShopCategory";
            public static string BackToHome         => "BackToHome";
            public static string NoThanksInterAds   => "NoThanksInterAds";
        }

        public static class VFX
        {
            public static string  VfxConfetti              => "ConfettiDirectionalRainbow";
            public static Vector3 VfxLeftConfettiRotation  => new Vector3(-70, 90, -90);
            public static Vector3 VfxRightConfettiRotation => new Vector3(-70, 270, -90);
            public static Vector3 VfxScale                 => new Vector3(2, 2, 2);
        }
    }
}