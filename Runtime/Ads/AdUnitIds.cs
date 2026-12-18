using System;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Ads
{
    /// <summary>
    /// Ad unit IDs per platform. The defaults are Google's official test IDs,
    /// so ads work safely during development. Replace them before release.
    /// </summary>
    [Serializable]
    public sealed class AdUnitIds
    {
        [Header("Android")]
        public string androidBanner = "ca-app-pub-3940256099942544/6300978111";
        public string androidInterstitial = "ca-app-pub-3940256099942544/1033173712";
        public string androidRewarded = "ca-app-pub-3940256099942544/5224354917";

        [Header("iOS")]
        public string iosBanner = "ca-app-pub-3940256099942544/2934735716";
        public string iosInterstitial = "ca-app-pub-3940256099942544/4411468910";
        public string iosRewarded = "ca-app-pub-3940256099942544/1712485313";

#if UNITY_IOS
        public string Banner => iosBanner;
        public string Interstitial => iosInterstitial;
        public string Rewarded => iosRewarded;
#else
        public string Banner => androidBanner;
        public string Interstitial => androidInterstitial;
        public string Rewarded => androidRewarded;
#endif
    }
}
