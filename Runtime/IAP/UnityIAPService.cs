#if UMT_IAP
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace AkbarJahangir.MobileToolkit.IAP
{
    /// <summary>
    /// Unity IAP implementation (In-App Purchasing package 4.x).
    /// Compiled only when the package is installed (the UMT_IAP define).
    /// </summary>
    public sealed class UnityIAPService : IIAPService, IDetailedStoreListener
    {
        private IStoreController _controller;
        private IExtensionProvider _extensions;
        private Action<bool> _initCallback;
        private string _pendingProductId;
        private Action<PurchaseResult> _pendingCallback;

        public bool IsInitialized => _controller != null;
        public event Action<string> ProductGranted;

        public void Initialize(IReadOnlyList<ProductDefinitionData> products, Action<bool> onComplete)
        {
            if (IsInitialized)
            {
                onComplete?.Invoke(true);
                return;
            }

            _initCallback = onComplete;
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            foreach (ProductDefinitionData p in products)
            {
                builder.AddProduct(p.id, p.kind == ProductKind.Consumable ? ProductType.Consumable : ProductType.NonConsumable);
            }
            UnityPurchasing.Initialize(this, builder);
        }

        public string GetPrice(string productId)
        {
            Product product = _controller?.products.WithID(productId);
            return product != null ? product.metadata.localizedPriceString : string.Empty;
        }

        public bool IsOwned(string productId)
        {
            Product product = _controller?.products.WithID(productId);
            return product != null && product.definition.type == ProductType.NonConsumable && product.hasReceipt;
        }

        public void Purchase(string productId, Action<PurchaseResult> onComplete)
        {
            if (!IsInitialized)
            {
                onComplete?.Invoke(PurchaseResult.NotInitialized);
                return;
            }

            Product product = _controller.products.WithID(productId);
            if (product == null || !product.availableToPurchase)
            {
                onComplete?.Invoke(PurchaseResult.UnknownProduct);
                return;
            }

            _pendingProductId = productId;
            _pendingCallback = onComplete;
            _controller.InitiatePurchase(product);
        }

        public void RestorePurchases(Action<bool> onComplete)
        {
            if (!IsInitialized)
            {
                onComplete?.Invoke(false);
                return;
            }

#if UNITY_IOS
            _extensions.GetExtension<IAppleExtensions>().RestoreTransactions((success, _) => onComplete?.Invoke(success));
#else
            // Google Play restores owned products automatically during initialization.
            onComplete?.Invoke(true);
#endif
        }

        // ---- IDetailedStoreListener ----

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _controller = controller;
            _extensions = extensions;
            _initCallback?.Invoke(true);
            _initCallback = null;
        }

        public void OnInitializeFailed(InitializationFailureReason error) => OnInitializeFailed(error, null);

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            Debug.LogWarning($"[IAP] Initialization failed: {error} {message}");
            _initCallback?.Invoke(false);
            _initCallback = null;
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            string id = args.purchasedProduct.definition.id;
            ProductGranted?.Invoke(id);
            CompletePending(id, PurchaseResult.Success);
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failure)
        {
            PurchaseResult result = failure.reason == PurchaseFailureReason.UserCancelled ? PurchaseResult.Cancelled : PurchaseResult.Failed;
            CompletePending(product.definition.id, result);
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
        {
            PurchaseResult result = reason == PurchaseFailureReason.UserCancelled ? PurchaseResult.Cancelled : PurchaseResult.Failed;
            CompletePending(product.definition.id, result);
        }

        private void CompletePending(string productId, PurchaseResult result)
        {
            if (_pendingCallback == null || _pendingProductId != productId) return;
            Action<PurchaseResult> callback = _pendingCallback;
            _pendingCallback = null;
            _pendingProductId = null;
            callback(result);
        }
    }
}
#endif
