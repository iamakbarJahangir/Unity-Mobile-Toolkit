using System;
using System.Collections.Generic;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.IAP
{
    /// <summary>
    /// A fake store for the editor and for builds without Unity IAP.
    /// Every purchase succeeds instantly, so you can test the shop UI and rewards.
    /// </summary>
    public sealed class EditorIAPService : IIAPService
    {
        private readonly Dictionary<string, ProductKind> _products = new Dictionary<string, ProductKind>();
        private readonly HashSet<string> _owned = new HashSet<string>();

        public bool IsInitialized { get; private set; }
        public event Action<string> ProductGranted;

        public void Initialize(IReadOnlyList<ProductDefinitionData> products, Action<bool> onComplete)
        {
            _products.Clear();
            foreach (ProductDefinitionData p in products) _products[p.id] = p.kind;
            IsInitialized = true;
            onComplete?.Invoke(true);
        }

        public string GetPrice(string productId) => _products.ContainsKey(productId) ? "$0.99" : string.Empty;

        public bool IsOwned(string productId) => _owned.Contains(productId);

        public void Purchase(string productId, Action<PurchaseResult> onComplete)
        {
            if (!_products.TryGetValue(productId, out ProductKind kind))
            {
                onComplete?.Invoke(PurchaseResult.UnknownProduct);
                return;
            }

            if (kind == ProductKind.NonConsumable) _owned.Add(productId);
            Debug.Log($"[IAP] Bought '{productId}' (editor).");
            ProductGranted?.Invoke(productId);
            onComplete?.Invoke(PurchaseResult.Success);
        }

        public void RestorePurchases(Action<bool> onComplete) => onComplete?.Invoke(true);
    }
}
