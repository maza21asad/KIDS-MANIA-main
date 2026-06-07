using PetCareGame;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    public class CurrencyDisplay : MonoBehaviour
    {
        [Header("Currency Settings")]
        public string currencyID;
        public TextMeshProUGUI currencyAmount;
        public Image currencyIcon;

        [Header("Recharge UI (only used if isRechargeable is true)")]
        public bool isRechargeable;
        public TextMeshProUGUI rechargeAmount;
        public TextMeshProUGUI nextRechargeTime;

        private CurrencyData _currencyData;

        private float timeLeftForNextCharge = 0f;
        private bool isAtMax = false;

        private void OnEnable()
        {
            PlayerSave.OnCurrencyChanged += UpdateCurrencyDisplay;
            ForceUpdateCurrency();
        }

        private void OnDisable()
        {
            PlayerSave.OnCurrencyChanged -= UpdateCurrencyDisplay;
        }

        private void Start()
        {
            StartCoroutine(InitializeCurrencyDisplay());
        }

        private IEnumerator InitializeCurrencyDisplay()
        {
            while (GameInstance.Instance == null)
                yield return null;

            foreach (CurrencyData item in GameInstance.Instance.currencyData)
            {
                if (item != null && item.coinID == currencyID)
                {
                    _currencyData = item;
                    break;
                }
            }

            if (_currencyData != null && currencyIcon != null)
                currencyIcon.sprite = _currencyData.icon;

            ForceUpdateCurrency();

            if (isRechargeable && _currencyData != null && _currencyData.isRechargeableCurrency)
            {
                float chunkDuration = GetSecondsByScale(_currencyData.rechargeableTime, _currencyData.rechargeableTimeScale);
                int current = PlayerSave.GetCoin(currencyID);

                if (_currencyData.useMaxAmount && current >= _currencyData.maxAmount && !_currencyData.canExceedMaxValue)
                {
                    timeLeftForNextCharge = 0;
                    isAtMax = true;
                }
                else
                {
                    timeLeftForNextCharge = chunkDuration;
                    isAtMax = false;
                }
            }

            UpdateRechargeUI(true);
        }

        private void Update()
        {
            if (!isRechargeable || _currencyData == null || !_currencyData.isRechargeableCurrency)
                return;


            if (isAtMax) return;
            timeLeftForNextCharge -= Time.deltaTime;
            if (timeLeftForNextCharge <= 0f)
            {

                bool reachedMax = RechargeablesManager.Singleton.ApplyAllPendingCharges(_currencyData);

                ForceUpdateCurrency();

                if (reachedMax)
                {
                    isAtMax = true;
                    timeLeftForNextCharge = 0f;
                }
                else
                {
                    float chunkDuration = GetSecondsByScale(_currencyData.rechargeableTime, _currencyData.rechargeableTimeScale);
                    timeLeftForNextCharge = chunkDuration;
                }
            }

            UpdateRechargeUI();
        }

        public void ForceUpdateCurrency()
        {
            UpdateCurrencyDisplay(currencyID, PlayerSave.GetCoin(currencyID));
        }

        private void UpdateCurrencyDisplay(string changedCurrency, int amount)
        {
            if (changedCurrency == currencyID && currencyAmount != null)
                currencyAmount.text = amount.ToString();
        }

        private void UpdateRechargeUI(bool forceShow = false)
        {
            if (_currencyData == null || !_currencyData.isRechargeableCurrency || !isRechargeable)
            {
                if (rechargeAmount) rechargeAmount.gameObject.SetActive(false);
                if (nextRechargeTime) nextRechargeTime.gameObject.SetActive(false);
                return;
            }

            if (rechargeAmount) rechargeAmount.gameObject.SetActive(true);
            if (nextRechargeTime) nextRechargeTime.gameObject.SetActive(true);

            int current = PlayerSave.GetCoin(currencyID);

            if (_currencyData.useMaxAmount && current >= _currencyData.maxAmount && !_currencyData.canExceedMaxValue)
            {
                if (rechargeAmount) rechargeAmount.text = "";
                if (nextRechargeTime) nextRechargeTime.text = "";
                return;
            }
            else
            {

                if (rechargeAmount) rechargeAmount.text = $"+{_currencyData.rechargeAmount}";
            }

            if (nextRechargeTime)
            {
                if (timeLeftForNextCharge <= 0)
                    nextRechargeTime.text = "0s";
                else
                    nextRechargeTime.text = $"{Mathf.CeilToInt(timeLeftForNextCharge)}s";
            }
        }

        private float GetSecondsByScale(float timeValue, TimeScaleType scale)
        {
            switch (scale)
            {
                case TimeScaleType.Seconds: return timeValue;
                case TimeScaleType.Minutes: return timeValue * 60f;
                case TimeScaleType.Hours: return timeValue * 3600f;
                default: return timeValue;
            }
        }
    }
}
