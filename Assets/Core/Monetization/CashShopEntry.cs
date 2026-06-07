using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame.Monetization
{
    public class CashShopEntry : MonoBehaviour
    {
        public Image icon;
        public TextMeshProUGUI title;
        public TextMeshProUGUI price;
        public TextMeshProUGUI payoutLabel;
        public Button buyButton;

        public void Setup(string t, string pr, string payout, Sprite icn, UnityEngine.Events.UnityAction cb)
        {
            title.text = t;
            price.text = pr;
            payoutLabel.text = payout;
            icon.sprite = icn;
            buyButton.onClick.AddListener(cb);
        }
    }
}