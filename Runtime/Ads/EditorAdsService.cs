using System;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Ads
{
    /// <summary>
    /// A fake ad network for the Unity editor and for builds without an ad SDK.
    /// Every ad "shows" instantly and logs to the console, so you can test the full ad flow.
    /// </summary>
    public sealed class EditorAdsService : IAdsService
    {
        private readonly bool _grantRewards;

        public EditorAdsService(bool grantRewards = true) { _grantRewards = grantRewards; }

        public bool IsInitialized { get; private set; }
        public bool IsInterstitialReady => IsInitialized;
        public bool IsRewardedReady => IsInitialized;

        public void Initialize(Action onComplete)
        {
            IsInitialized = true;
            Debug.Log("[Ads] Editor ads ready (no real ads are shown).");
            onComplete?.Invoke();
        }

        public void LoadInterstitial() { }
        public void LoadRewarded() { }

        public void ShowInterstitial(Action onClosed)
        {
            Debug.Log("[Ads] Interstitial shown (editor).");
            onClosed?.Invoke();
        }

        public void ShowRewarded(Action<bool> onFinished)
        {
            Debug.Log($"[Ads] Rewarded shown (editor), reward granted: {_grantRewards}.");
            onFinished?.Invoke(_grantRewards);
        }

        public void ShowBanner() => Debug.Log("[Ads] Banner shown (editor).");
        public void HideBanner() => Debug.Log("[Ads] Banner hidden (editor).");
    }
}
