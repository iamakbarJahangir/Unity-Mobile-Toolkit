using System;

namespace AkbarJahangir.MobileToolkit.Ads
{
    /// <summary>
    /// Decides when an interstitial ad is allowed, so players are not flooded with ads.
    /// Rules (all must pass):
    /// <list type="bullet">
    /// <item>no ads before the first few levels (onboarding),</item>
    /// <item>at most one ad every N levels,</item>
    /// <item>a cooldown in seconds between ads.</item>
    /// </list>
    /// Pure C#, so it is fully covered by unit tests.
    /// </summary>
    public sealed class InterstitialPacer
    {
        private readonly int _freeLevels;
        private readonly int _everyNLevels;
        private readonly double _cooldownSeconds;

        private int _levelsSinceLastAd;
        private double _lastAdTime = double.NegativeInfinity;

        /// <param name="freeLevels">Levels the player can finish before the first ad.</param>
        /// <param name="everyNLevels">Show at most one ad per this many completed levels.</param>
        /// <param name="cooldownSeconds">Minimum time between two ads.</param>
        public InterstitialPacer(int freeLevels = 3, int everyNLevels = 2, double cooldownSeconds = 60)
        {
            if (freeLevels < 0) throw new ArgumentOutOfRangeException(nameof(freeLevels));
            if (everyNLevels < 1) throw new ArgumentOutOfRangeException(nameof(everyNLevels));
            if (cooldownSeconds < 0) throw new ArgumentOutOfRangeException(nameof(cooldownSeconds));

            _freeLevels = freeLevels;
            _everyNLevels = everyNLevels;
            _cooldownSeconds = cooldownSeconds;
        }

        public int TotalLevelsCompleted { get; private set; }

        /// <summary>Call every time the player finishes a level.</summary>
        public void RegisterLevelCompleted()
        {
            TotalLevelsCompleted++;
            _levelsSinceLastAd++;
        }

        /// <summary>True if an interstitial may be shown at <paramref name="now"/> (in seconds).</summary>
        public bool CanShow(double now)
        {
            if (TotalLevelsCompleted <= _freeLevels) return false;
            if (_levelsSinceLastAd < _everyNLevels) return false;
            if (now - _lastAdTime < _cooldownSeconds) return false;
            return true;
        }

        /// <summary>Call after an interstitial was actually shown.</summary>
        public void RegisterAdShown(double now)
        {
            _levelsSinceLastAd = 0;
            _lastAdTime = now;
        }

        /// <summary>A rewarded ad also counts as an ad, so the player gets a break afterwards.</summary>
        public void RegisterRewardedShown(double now) => RegisterAdShown(now);
    }
}
