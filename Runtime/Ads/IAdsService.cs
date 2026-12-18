using System;

namespace AkbarJahangir.MobileToolkit.Ads
{
    /// <summary>
    /// What the game needs from an ad network. The game only talks to this interface,
    /// so you can switch AdMob for another network (or a fake one in the editor)
    /// without touching gameplay code.
    /// </summary>
    public interface IAdsService
    {
        bool IsInitialized { get; }
        bool IsInterstitialReady { get; }
        bool IsRewardedReady { get; }

        void Initialize(Action onComplete);

        void LoadInterstitial();
        /// <param name="onClosed">Called when the ad closes, or right away if it could not be shown.</param>
        void ShowInterstitial(Action onClosed);

        void LoadRewarded();
        /// <param name="onFinished">True if the player earned the reward.</param>
        void ShowRewarded(Action<bool> onFinished);

        void ShowBanner();
        void HideBanner();
    }
}
