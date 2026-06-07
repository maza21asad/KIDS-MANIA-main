using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Purchasing;

namespace PetCareGame.Monetization
{
    /// <summary>
    /// Builds the cash-shop UI from products in the local IAP Catalog,
    /// showing payout amount & currency icon.
    /// </summary>
    public class UICashShop : MonoBehaviour
    {
        [Header("Prefabs / Containers")]
        public CashShopEntry entryPrefab;
        public Transform container;

        private void Start()
        {           
            Build();
        }

        private void Build()
        {
            var store = CodelessIAPStoreListener.Instance.StoreController;
            if (store == null) { Debug.Log("Store not initialised yet."); return; }

            foreach (Product p in store.products.all.Where(pr => pr.definition.type == ProductType.Consumable))
            {
                // Use first currency payout as label (supports 1-currency packs)
                PayoutDefinition pay = p.definition.payouts.FirstOrDefault(x => x.type == PayoutType.Currency);
                if (pay == null) continue;

                var entry = Instantiate(entryPrefab, container);
                entry.Setup(
                    MonetizationManager.Instance.GetTranslatedTitle(p.definition.id),
                    p.metadata.localizedPriceString,
                    $"{pay.quantity} {pay.subtype}",
                    MonetizationManager.Instance.GetIconForProduct(p.definition.id),
                    () => MonetizationManager.Instance.Buy(p.definition.id));
            }
        }
    }
}