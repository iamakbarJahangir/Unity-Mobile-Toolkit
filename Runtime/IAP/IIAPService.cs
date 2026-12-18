using System;
using System.Collections.Generic;

namespace AkbarJahangir.MobileToolkit.IAP
{
    public enum ProductKind
    {
        /// <summary>Can be bought again and again (coin packs, hints).</summary>
        Consumable,
        /// <summary>Bought once and kept forever (remove ads, unlock all levels).</summary>
        NonConsumable
    }

    [Serializable]
    public sealed class ProductDefinitionData
    {
        public string id;
        public ProductKind kind;

        public ProductDefinitionData() { }

        public ProductDefinitionData(string id, ProductKind kind)
        {
            this.id = id;
            this.kind = kind;
        }
    }

    public enum PurchaseResult
    {
        Success,
        Cancelled,
        Failed,
        NotInitialized,
        UnknownProduct
    }

    /// <summary>What the game needs from a store. Gameplay code never talks to Unity IAP directly.</summary>
    public interface IIAPService
    {
        bool IsInitialized { get; }

        void Initialize(IReadOnlyList<ProductDefinitionData> products, Action<bool> onComplete);

        /// <summary>Localized price text, e.g. "$0.99" or "Rs 280". Empty if unknown.</summary>
        string GetPrice(string productId);

        bool IsOwned(string productId);

        void Purchase(string productId, Action<PurchaseResult> onComplete);

        /// <summary>Restores non-consumables (required by Apple, handy on Android after reinstall).</summary>
        void RestorePurchases(Action<bool> onComplete);

        /// <summary>Raised for every completed purchase, including restored and pending ones.</summary>
        event Action<string> ProductGranted;
    }
}
