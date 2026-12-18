using System;
using System.Collections.Generic;
using AkbarJahangir.MobileToolkit.Ads;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.IAP
{
    /// <summary>
    /// The game's shop. List your products in the Inspector, then:
    /// <code>
    /// IAPManager.Instance.Purchase("coins_100", result => { ... });
    /// priceLabel.text = IAPManager.Instance.GetPrice("remove_ads");
    /// </code>
    /// The product set as <see cref="_removeAdsProductId"/> turns ads off automatically.
    /// </summary>
    [AddComponentMenu("Mobile Toolkit/IAP Manager")]
    public sealed class IAPManager : MonoSingleton<IAPManager>
    {
        [SerializeField] private List<ProductDefinitionData> _products = new List<ProductDefinitionData>
        {
            new ProductDefinitionData("remove_ads", ProductKind.NonConsumable),
            new ProductDefinitionData("coins_100", ProductKind.Consumable)
        };

        [SerializeField] private string _removeAdsProductId = "remove_ads";

        private IIAPService _service;

        public bool IsInitialized => _service != null && _service.IsInitialized;

        /// <summary>Raised for every granted product. Give coins, unlock levels, etc. here.</summary>
        public event Action<string> ProductGranted;

        protected override void OnSingletonAwake()
        {
#if UMT_IAP && !UNITY_EDITOR
            _service = new UnityIAPService();
#else
            _service = new EditorIAPService();
#endif
            _service.ProductGranted += HandleGranted;
            _service.Initialize(_products, ok =>
            {
                if (ok && _service.IsOwned(_removeAdsProductId)) HandleGranted(_removeAdsProductId);
            });
        }

        public string GetPrice(string productId) => _service.GetPrice(productId);
        public bool IsOwned(string productId) => _service.IsOwned(productId);
        public void Purchase(string productId, Action<PurchaseResult> onComplete) => _service.Purchase(productId, onComplete);
        public void RestorePurchases(Action<bool> onComplete) => _service.RestorePurchases(onComplete);

        private void HandleGranted(string productId)
        {
            if (productId == _removeAdsProductId && AdsManager.HasInstance)
            {
                AdsManager.Instance.RemoveAds();
            }
            ProductGranted?.Invoke(productId);
        }
    }
}
