using System;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Ads
{
    /// <summary>
    /// One place for every ad in the game.
    /// <code>
    /// AdsManager.Instance.OnLevelCompleted(() => LoadNextLevel());
    /// AdsManager.Instance.ShowRewarded(earned => { if (earned) GiveCoins(50); });
    /// </code>
    /// Uses AdMob on devices when the plugin is installed, and fake editor ads everywhere else.
    /// Respects "Remove Ads": interstitials and banners stop, rewarded ads keep working
    /// (players choose to watch those).
    /// </summary>
    [AddComponentMenu("Mobile Toolkit/Ads Manager")]
    public sealed class AdsManager : MonoSingleton<AdsManager>
    {
        [SerializeField] private AdUnitIds _adUnitIds = new AdUnitIds();

        [Header("Interstitial pacing")]
        [SerializeField, Min(0)] private int _freeLevels = 3;
        [SerializeField, Min(1)] private int _everyNLevels = 2;
        [SerializeField, Min(0)] private float _cooldownSeconds = 60f;

        [Header("Banner")]
        [SerializeField] private bool _showBannerOnStart;

        private const string RemoveAdsKey = "umt_remove_ads";

        private IAdsService _service;
        private InterstitialPacer _pacer;

        /// <summary>The ad unit IDs used on this platform.</summary>
        public AdUnitIds AdUnitIds => _adUnitIds;

        public bool AdsRemoved => PlayerPrefs.GetInt(RemoveAdsKey, 0) == 1;
        public bool IsRewardedReady => _service != null && _service.IsRewardedReady;

        /// <summary>Raised when the player buys "Remove Ads".</summary>
        public event Action AdsRemovedChanged;

        protected override void OnSingletonAwake()
        {
            _pacer = new InterstitialPacer(_freeLevels, _everyNLevels, _cooldownSeconds);
            _service = CreateService();
            _service.Initialize(() =>
            {
                if (_showBannerOnStart && !AdsRemoved) _service.ShowBanner();
            });
        }

        /// <summary>Use a custom ad network (or a mock in tests). Call before anything else.</summary>
        public void SetService(IAdsService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        private IAdsService CreateService()
        {
#if UMT_ADMOB && !UNITY_EDITOR
            return new AdMobAdsService(_adUnitIds, this);
#else
            return new EditorAdsService();
#endif
        }

        /// <summary>
        /// Call when a level ends. Shows an interstitial only if the pacing rules allow it,
        /// then continues with <paramref name="onContinue"/> either way.
        /// </summary>
        public void OnLevelCompleted(Action onContinue)
        {
            _pacer.RegisterLevelCompleted();

            if (AdsRemoved || !_service.IsInterstitialReady || !_pacer.CanShow(Time.realtimeSinceStartup))
            {
                onContinue?.Invoke();
                return;
            }

            _pacer.RegisterAdShown(Time.realtimeSinceStartup);
            _service.ShowInterstitial(onContinue);
        }

        public void ShowRewarded(Action<bool> onFinished)
        {
            if (!_service.IsRewardedReady)
            {
                onFinished?.Invoke(false);
                return;
            }

            _service.ShowRewarded(earned =>
            {
                _pacer.RegisterRewardedShown(Time.realtimeSinceStartup);
                onFinished?.Invoke(earned);
            });
        }

        public void ShowBanner() { if (!AdsRemoved) _service.ShowBanner(); }
        public void HideBanner() => _service.HideBanner();

        /// <summary>Call after a successful "Remove Ads" purchase or restore.</summary>
        public void RemoveAds()
        {
            if (AdsRemoved) return;
            PlayerPrefs.SetInt(RemoveAdsKey, 1);
            PlayerPrefs.Save();
            _service.HideBanner();
            AdsRemovedChanged?.Invoke();
        }
    }
}
