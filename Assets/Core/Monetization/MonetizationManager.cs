using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace PetCareGame.Monetization
{
    /// <summary>
    /// Handles in-app purchases (IAP) consumables and applies rewards based on product payouts.
    /// Works without UGS Economy – data comes from the local IAP Catalog.
    /// </summary>
    public sealed class MonetizationManager : MonoBehaviour, IDetailedStoreListener
    {
        /// <summary>
        /// Singleton instance of MonetizationManager.
        /// </summary>
        public static MonetizationManager Instance { get; private set; }

        [Header("IAP Product Visual Data")]
        [Tooltip("List of IAP product metadata like icon and translations.")]
        public List<IAPItem> iapVisualData = new();

        [Header("Testing")]
        [Tooltip("If TRUE, always use fake shop on Editor, Standalone and WebGL builds.")]
        public bool useFakeShopOnPC = true;

        private IStoreController store;
        private string pendingFakeProductId;

        /// <summary>
        /// Returns true if running in Editor.
        /// </summary>
        public bool IsTestMode =>
#if UNITY_EDITOR
            true;
#else
            false;
#endif

        /// <summary>
        /// Returns true if running in a production build (not Editor).
        /// </summary>
        public bool IsProduction =>
#if UNITY_EDITOR
            false;
#else
            true;
#endif

        private async void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Initialize Unity Gaming Services
            if (!Unity.Services.Core.UnityServices.State.Equals(
                    Unity.Services.Core.ServicesInitializationState.Initialized))
            {
                try
                {
                    await Unity.Services.Core.UnityServices.InitializeAsync();
                    Debug.Log("[UGS] Unity Gaming Services initialized.");
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"[UGS] Initialization failed: {e.Message}");
                    return;
                }
            }

            var builder = ConfigurationBuilder.Instance(
                StandardPurchasingModule.Instance());

            foreach (var product in ProductCatalog
                .LoadDefaultCatalog()
                .allProducts
                .Where(p => p.type == ProductType.Consumable))
            {
                builder.AddProduct(product.id, ProductType.Consumable);
            }

            UnityPurchasing.Initialize(this, builder);
        }

        #region IDetailedStoreListener

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            store = controller;
            Debug.Log("[IAP] Store initialized successfully.");
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            Debug.LogError($"[IAP] Initialization failed: {error}");
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            Debug.LogError($"[IAP] Initialization failed: {error} - {message}");
        }

        public void OnPurchaseFailed(PurchaseFailureDescription description)
        {
            //Debug.LogWarning(
            //    $"[IAP] Purchase failed: {description.productId} - {description.reason}");
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            Debug.LogWarning(
                $"[IAP] Purchase failed: {product.definition.id} - {failureReason}");
        }

        public void OnPurchaseFailed(Product product,
                                     PurchaseFailureDescription failureDescription)
        {
            Debug.LogWarning(
                $"[IAP] Purchase failed: {product.definition.id} - " +
                $"{failureDescription.reason} - {failureDescription.message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
        {
            foreach (PayoutDefinition payout in
                     purchaseEvent.purchasedProduct.definition.payouts)
            {
                if (payout.type == PayoutType.Currency)
                    PlayerSave.AddCoin(payout.data, (int)payout.quantity);
            }
            Debug.Log(
                $"[IAP] Purchase processed: " +
                $"{purchaseEvent.purchasedProduct.definition.id}");
            return PurchaseProcessingResult.Complete;
        }

        #endregion

        #region Public API

        /// <summary>
        /// Initiates the purchase flow for a given product ID.
        /// If useFakeShopOnPC is true and running in Editor, Standalone or WebGL,
        /// opens a fake purchase window instead.
        /// </summary>
        /// <param name="productId">The ID of the product to be purchased.</param>
        public void Buy(string productId)
        {
            if (store == null)
            {
                Debug.LogWarning("[IAP] Store not ready.");
                return;
            }

            bool isStandalone = Application.platform == RuntimePlatform.WindowsPlayer ||
                                Application.platform == RuntimePlatform.OSXPlayer ||
                                Application.platform == RuntimePlatform.LinuxPlayer;

            bool isWebGL = Application.platform == RuntimePlatform.WebGLPlayer;

            if (useFakeShopOnPC && (Application.isEditor || isStandalone || isWebGL))
            {
                Debug.Log($"[IAP-Fake] Preparing fake purchase window for {productId}.");
                OpenFakePurchaseWindow(productId);
                return;
            }

            store.InitiatePurchase(productId);
        }

        private void OpenFakePurchaseWindow(string productId)
        {
            pendingFakeProductId = productId;

            UIFakePurchaseConfirm.Show(
                GetTranslatedTitle(productId),
                GetIconForProduct(productId),
                ConfirmFakePurchase,
                CancelFakePurchase);
        }

        private void ConfirmFakePurchase()
        {
            if (!string.IsNullOrEmpty(pendingFakeProductId))
            {
                SimulatePurchase(pendingFakeProductId);
                pendingFakeProductId = null;
            }
        }

        private void CancelFakePurchase()
        {
            Debug.Log("[IAP-Fake] Purchase cancelled by user.");
            pendingFakeProductId = null;
        }

        private void SimulatePurchase(string productId)
        {
            var product = ProductCatalog
                .LoadDefaultCatalog()
                .allProducts
                .FirstOrDefault(p => p.id == productId);

            if (product != null)
            {
                foreach (var payout in product.Payouts)
                {
                    if (payout.type == ProductCatalogPayout
                        .ProductCatalogPayoutType.Currency)
                    {
                        PlayerSave.AddCoin(payout.data, (int)payout.quantity);
                    }
                    else
                    {
                        Debug.Log(
                            $"[IAP-Fake] Unhandled payout type: {payout.type} " +
                            $"for product {productId}");
                    }
                }

                Debug.Log($"[IAP-Fake] Simulated purchase processed: {productId}");
            }
            else
            {
                Debug.LogWarning(
                    $"[IAP-Fake] Product not found in catalog: {productId}");
            }
        }

        #endregion

        #region Helpers

        public Sprite GetIconForProduct(string productId)
        {
            var entry = iapVisualData.Find(i => i.productId == productId);
            return entry.productIcon;
        }

        public string GetTranslatedTitle(string productId)
        {
            var entry = iapVisualData.Find(i => i.productId == productId);
            string lang = LanguageManager.LanguageManager
                          .Instance.GetCurrentLanguage();
            return GameInstance.Instance.GetTranslatedString(
                entry.titleTranslated, productId, lang);
        }

        #endregion
    }

    [System.Serializable]
    public struct IAPItem
    {
        [Header("Product id in IAP Catalog")]
        public string productId;
        public Sprite productIcon;
        public NameTranslatedByLanguage[] titleTranslated;
    }
}
