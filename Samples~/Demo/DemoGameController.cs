using AkbarJahangir.MobileToolkit.Ads;
using AkbarJahangir.MobileToolkit.Audio;
using AkbarJahangir.MobileToolkit.IAP;
using AkbarJahangir.MobileToolkit.Levels;
using AkbarJahangir.MobileToolkit.Pooling;
using AkbarJahangir.MobileToolkit.Save;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Samples
{
    /// <summary>
    /// Shows how the toolkit systems work together in a typical level-based mobile game.
    /// Add AdsManager, IAPManager, AudioManager and PrefabPool to a bootstrap scene,
    /// then hook these methods up to your UI buttons.
    /// </summary>
    public sealed class DemoGameController : MonoBehaviour
    {
        [SerializeField] private GameObject _coinPrefab;
        [SerializeField] private AudioClip _winSound;
        [SerializeField] private AudioClip _music;

        private const string ProgressKey = "level_progress";
        private const string CoinsKey = "coins";

        private SaveSystem _save;
        private LevelProgress _progress;
        private int _currentLevel;

        private void Start()
        {
            _save = new SaveSystem();
            _progress = _save.Load(ProgressKey, new LevelProgress());
            _currentLevel = _progress.highestUnlocked;

            AudioManager.Instance.PlayMusic(_music);
            IAPManager.Instance.ProductGranted += OnProductGranted;
        }

        private void OnDestroy()
        {
            if (IAPManager.HasInstance) IAPManager.Instance.ProductGranted -= OnProductGranted;
        }

        /// <summary>Call when the player solves the level.</summary>
        public void WinLevel(int stars)
        {
            _progress.CompleteLevel(_currentLevel, stars);
            _save.Save(ProgressKey, _progress);

            AudioManager.Instance.PlaySfx(_winSound, pitchVariation: 0.05f);
            AudioManager.Instance.Haptic();

            // Burst of pooled coins instead of Instantiate/Destroy.
            for (int i = 0; i < 10; i++)
            {
                Vector3 pos = transform.position + Random.insideUnitSphere;
                GameObject coin = PrefabPool.Instance.Spawn(_coinPrefab, pos, Quaternion.identity);
                StartCoroutine(DespawnLater(coin, 1.5f));
            }

            // Interstitial only if the pacing rules allow it, then load the next level.
            AdsManager.Instance.OnLevelCompleted(() => _currentLevel++);
        }

        /// <summary>"Watch an ad for 50 coins" button.</summary>
        public void WatchAdForCoins()
        {
            AdsManager.Instance.ShowRewarded(earned =>
            {
                if (earned) AddCoins(50);
            });
        }

        /// <summary>"Remove Ads" button in the shop.</summary>
        public void BuyRemoveAds()
        {
            IAPManager.Instance.Purchase("remove_ads", result => Debug.Log($"Remove ads: {result}"));
        }

        private void OnProductGranted(string productId)
        {
            if (productId == "coins_100") AddCoins(100);
        }

        private void AddCoins(int amount)
        {
            int coins = _save.Load(CoinsKey, new CoinData()).value + amount;
            _save.Save(CoinsKey, new CoinData { value = coins });
        }

        private System.Collections.IEnumerator DespawnLater(GameObject go, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            PrefabPool.Instance.Despawn(go);
        }

        [System.Serializable]
        private sealed class CoinData { public int value; }
    }
}
