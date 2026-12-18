#if UMT_ADMOB
using System;
using GoogleMobileAds.Api;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Ads
{
    /// <summary>
    /// Google AdMob implementation (Google Mobile Ads Unity plugin v8+).
    /// Compiled only when the plugin is installed (the UMT_ADMOB define).
    /// Ads reload themselves after showing, and retry with a growing delay after a failed load.
    /// </summary>
    public sealed class AdMobAdsService : IAdsService
    {
        private readonly AdUnitIds _ids;
        private readonly MonoBehaviour _host;

        private InterstitialAd _interstitial;
        private RewardedAd _rewarded;
        private BannerView _banner;
        private int _interstitialRetry;
        private int _rewardedRetry;

        public AdMobAdsService(AdUnitIds ids, MonoBehaviour coroutineHost)
        {
            _ids = ids;
            _host = coroutineHost;
        }

        public bool IsInitialized { get; private set; }
        public bool IsInterstitialReady => _interstitial != null && _interstitial.CanShowAd();
        public bool IsRewardedReady => _rewarded != null && _rewarded.CanShowAd();

        public void Initialize(Action onComplete)
        {
            // Callbacks come back on the main thread so Unity APIs are safe to use.
            MobileAds.RaiseAdEventsOnUnityMainThread = true;
            MobileAds.Initialize(_ =>
            {
                IsInitialized = true;
                LoadInterstitial();
                LoadRewarded();
                onComplete?.Invoke();
            });
        }

        public void LoadInterstitial()
        {
            _interstitial?.Destroy();
            _interstitial = null;

            InterstitialAd.Load(_ids.Interstitial, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null)
                {
                    Retry(ref _interstitialRetry, LoadInterstitial);
                    return;
                }

                _interstitialRetry = 0;
                _interstitial = ad;
            });
        }

        public void ShowInterstitial(Action onClosed)
        {
            if (!IsInterstitialReady)
            {
                onClosed?.Invoke();
                return;
            }

            InterstitialAd ad = _interstitial;
            ad.OnAdFullScreenContentClosed += () => { onClosed?.Invoke(); LoadInterstitial(); };
            ad.OnAdFullScreenContentFailed += _ => { onClosed?.Invoke(); LoadInterstitial(); };
            ad.Show();
        }

        public void LoadRewarded()
        {
            _rewarded?.Destroy();
            _rewarded = null;

            RewardedAd.Load(_ids.Rewarded, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null)
                {
                    Retry(ref _rewardedRetry, LoadRewarded);
                    return;
                }

                _rewardedRetry = 0;
                _rewarded = ad;
            });
        }

        public void ShowRewarded(Action<bool> onFinished)
        {
            if (!IsRewardedReady)
            {
                onFinished?.Invoke(false);
                return;
            }

            bool earned = false;
            RewardedAd ad = _rewarded;
            ad.OnAdFullScreenContentClosed += () => { onFinished?.Invoke(earned); LoadRewarded(); };
            ad.OnAdFullScreenContentFailed += _ => { onFinished?.Invoke(false); LoadRewarded(); };
            ad.Show(_ => earned = true);
        }

        public void ShowBanner()
        {
            if (_banner == null)
            {
                _banner = new BannerView(_ids.Banner, AdSize.Banner, AdPosition.Bottom);
                _banner.LoadAd(new AdRequest());
            }
            _banner.Show();
        }

        public void HideBanner() => _banner?.Hide();

        private void Retry(ref int attempt, Action load)
        {
            attempt++;
            // 2, 4, 8, 16, 32, then every 64 seconds.
            float delay = Mathf.Pow(2f, Mathf.Min(attempt, 6));
            _host.StartCoroutine(DelayedCall(delay, load));
        }

        private static System.Collections.IEnumerator DelayedCall(float seconds, Action call)
        {
            yield return new WaitForSecondsRealtime(seconds);
            call();
        }
    }
}
#endif
