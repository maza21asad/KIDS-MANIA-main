using System.Collections.Generic;
using UnityEngine;
using PetCareGame.Persistence;
using System;

namespace PetCareGame
{
    /// <summary>
    /// High‑level API for persistent player data. All calls are routed
    /// through an <see cref="ILocalSaveProvider"/> that handles encryption.
    /// </summary>
    public static class PlayerSave
    {
        private static ILocalSaveProvider provider = new PlayerPrefsSaveProvider();

        /* ---------- Fixed Keys / Prefixes ---------- */
        private const string NickKey = "PLAYER_NICK";
        private const string PetKey = "PLAYER_PET";
        private const string LevelKey = "PLAYER_LVL";
        private const string ExpKey = "PLAYER_EXP";
        private const string StatPrefix = "STAT_";
        private const string ItemsKey = "ITEMS_JSON";
        private const string SelectedFoodKey = "SELECTED_FOOD";
        private const string SelectedClothesKey = "SELECTED_CLOTHES_";
        private const string PetColorKey = "PET_COLOR";
        private const string CoinPrefix = "COIN_";
        private const string ScorePrefix = "SCORE_";
        private const string LastStatUpdateKey = "PET_LAST_STAT_UPDATE";

        #region Generic Wrappers -----------------------------------------------

        public static void SetInt(string key, int value) { provider.SetInt(key, value); provider.Save(); }
        public static int GetInt(string key, int def = 0) => provider.GetInt(key, def);

        public static void SetFloat(string key, float value) { provider.SetFloat(key, value); provider.Save(); }
        public static float GetFloat(string key, float def = 0f) => provider.GetFloat(key, def);

        public static void SetString(string key, string value) { provider.SetString(key, value); provider.Save(); }
        public static string GetString(string key, string def = "") => provider.GetString(key, def);

        public static void ResetAccount() => provider.ResetAccount();

        public static event Action<string, int> OnCurrencyChanged;

        public static event Action<string, int> OnStatsChanged;

        public static event Action OnExpChanged;

        private static Dictionary<string, int> itemCache = new();
        #endregion

        #region Profile (Nick / Level / Exp) -----------------------------------

        public static void SetNickname(string nick) => SetString(NickKey, nick);
        public static string GetNickname() => GetString(NickKey, "");

        public static void SetPet(int petId) => SetInt(PetKey, petId);
        public static int GetPet() => GetInt(PetKey, 0);

        public static void SetLevel(int lvl) => SetInt(LevelKey, lvl);
        public static int GetLevel() => GetInt(LevelKey, 1);

        public static void SetCurrentExp(int exp) => SetInt(ExpKey, exp);
        public static int GetCurrentExp() => GetInt(ExpKey, 0);

        public static void AddExp(int amount)
        {
            if (amount <= 0 || GameInstance.Instance == null)
                return;

            int[] expTable = GameInstance.Instance.expPerLevel;
            int level = GetLevel();
            int exp = GetCurrentExp();
            int maxLevel = Mathf.Clamp(GameInstance.Instance.maxLevel, 1, expTable.Length);
            exp += amount;

            while (level < maxLevel)
            {
                int required = expTable[level - 1];

                if (exp >= required)
                {
                    exp -= required;
                    level++;
                }
                else
                {
                    break; 
                }
            }

            if (level >= maxLevel)
            {
                level = maxLevel;
                exp = 0;
            }

            SetLevel(level);
            SetCurrentExp(exp);
            OnExpChanged?.Invoke();
        }


        #endregion

        #region Stats (dynamic) -------------------------------------------------

        public static void SetStat(string statName, int value, int maxValue)
        {
            int current = GetStat(statName);
            int newVal = Mathf.Clamp(current + value, 0, maxValue);
            SetInt(StatPrefix + statName, newVal);
            OnStatsChanged?.Invoke(statName, newVal);
        }

        public static int GetStat(string statName, int def = 0)
        {
            return GetInt(StatPrefix + statName, def);
        }

        #endregion

        #region Coins -----------------------------------------------------------
        public static void AddCoin(string coinId, int amount)
        {
            if (amount <= 0) return;

            int current = GetCoin(coinId);
            int newVal = Mathf.Max(0, current + amount);
            if (newVal == current) return; 

            SetInt(CoinPrefix + coinId, newVal);
            OnCurrencyChanged?.Invoke(coinId, newVal);
        }



        public static void RemoveCoin(string coinId, int amount)
        {
            int newVal = Mathf.Max(0, GetCoin(coinId) - amount);
            SetInt(CoinPrefix + coinId, newVal);
            OnCurrencyChanged?.Invoke(coinId, newVal);
        }

        public static int GetCoin(string coinId) =>
            GetInt(CoinPrefix + coinId, 0);

        #endregion

        #region Scores ----------------------------------------------------------

        public static void SetBestScore(string mode, int score)
        {
            if (score > GetBestScore(mode))
                SetInt(ScorePrefix + mode, score);
        }

        public static int GetBestScore(string mode) =>
            GetInt(ScorePrefix + mode, 0);

        #endregion

        #region Items -----------------------------------------------------------

        #region Items (with quantity) -------------------------------------------

        public static void AddItems(Dictionary<string, int> itemsToAdd)
        {
            LoadItemsToCache();

            foreach (var kvp in itemsToAdd)
            {
                if (itemCache.ContainsKey(kvp.Key))
                    itemCache[kvp.Key] += kvp.Value;
                else
                    itemCache[kvp.Key] = kvp.Value;
            }

            SaveItemCache();
        }

        public static void RemoveItems(Dictionary<string, int> itemsToRemove)
        {
            LoadItemsToCache();

            foreach (var kvp in itemsToRemove)
            {
                if (itemCache.ContainsKey(kvp.Key))
                {
                    itemCache[kvp.Key] -= kvp.Value;
                    if (itemCache[kvp.Key] <= 0)
                        itemCache.Remove(kvp.Key);
                }
            }

            SaveItemCache();
        }

        public static int GetItemCount(string itemId)
        {
            LoadItemsToCache();
            return itemCache.TryGetValue(itemId, out int qty) ? qty : 0;
        }

        public static Dictionary<string, int> GetAllItems()
        {
            LoadItemsToCache();
            return new Dictionary<string, int>(itemCache);
        }

        private static void LoadItemsToCache()
        {
            if (itemCache.Count > 0) return;

            string json = GetString(ItemsKey, "");
            itemCache.Clear();

            if (string.IsNullOrEmpty(json)) return;

            try
            {
                ItemListWrapper wrapper = JsonUtility.FromJson<ItemListWrapper>(json);
                foreach (var entry in wrapper.items)
                {
                    if (!string.IsNullOrEmpty(entry.id))
                        itemCache[entry.id] = entry.amount;
                }
            }
            catch
            {
                itemCache.Clear();
            }
        }

        private static void SaveItemCache()
        {
            ItemListWrapper wrapper = new();
            foreach (var pair in itemCache)
            {
                wrapper.items.Add(new ItemEntry { id = pair.Key, amount = pair.Value });
            }

            string json = JsonUtility.ToJson(wrapper);
            SetString(ItemsKey, json);
        }

        private static ItemDictWrapper LoadItemDict()
        {
            string json = GetString(ItemsKey, "");
            if (string.IsNullOrEmpty(json)) return new ItemDictWrapper();
            try
            {
                return JsonUtility.FromJson<ItemDictWrapper>(json);
            }
            catch
            {
                return new ItemDictWrapper();
            }
        }

        private static void SaveItemDict(ItemDictWrapper data)
        {
            string json = JsonUtility.ToJson(data);
            SetString(ItemsKey, json);
        }

        #endregion

        #region Selected Food ---------------------------------------------------------

        /// <summary>Sets the selected food ID if player owns at least one.</summary>
        public static void SetSelectedFood(string foodId)
        {
            if (GetItemCount(foodId) > 0)
                SetString(SelectedFoodKey, foodId);
            else
                Debug.LogWarning($"Tried to select food '{foodId}' but quantity is 0.");
        }

        /// <summary>Gets the currently selected food ID.</summary>
        public static string GetSelectedFood()
        {
            return GetString(SelectedFoodKey, "");
        }

        /// <summary>Clears the selected food.</summary>
        public static void ClearSelectedFood()
        {
            SetString(SelectedFoodKey, "");
        }

        #endregion

        #region Selected Clothes ---------------------------------------------------------

        public static void SetSelectedClothes(string slotType, string ClothId)
        {
            SetString(SelectedClothesKey + slotType, ClothId);
        }

        public static string GetSelectedClothes(string slotType)
        {
            return GetString(SelectedClothesKey + slotType, "");
        }

        public static void ClearSelectedClothes(string slotType)
        {
            SetString(SelectedClothesKey + slotType, "");
        }

        public static void SetPetColor(Color color)
        {
            string colorHex = ColorUtility.ToHtmlStringRGBA(color);
            SetString(PetColorKey, colorHex);
        }

        public static Color GetPetColor()
        {
            Color fallback = Color.white;
            string hex = GetString(PetColorKey, "");
            if (ColorUtility.TryParseHtmlString("#" + hex, out Color result))
                return result;
            return fallback;
        }

        public static void ClearPetColor()
        {
            SetString(PetColorKey, "");
        }
        #endregion

        #region Stat Decay System ---------------------------------------------------------
        /// <summary>Saves an UTC timestamp so offline decay can be rebuilt later.</summary>
        public static void SaveLastTimestamp(DateTime utcTime)
        {
            SetString(LastStatUpdateKey, utcTime.Ticks.ToString());
        }

        public static string GetLastTimestamp()
        {
           return GetString(LastStatUpdateKey, "0");
        }

        #endregion

        [System.Serializable] private class ItemsWrapper { public List<string> items; }
        [System.Serializable]
        private class ItemDictWrapper
        {
            public Dictionary<string, int> items = new();
        }
        #endregion
        [System.Serializable]
        private class ItemEntry
        {
            public string id;
            public int amount;
        }

        [System.Serializable]
        private class ItemListWrapper
        {
            public List<ItemEntry> items = new();
        }

        #region Provider Swap ---------------------------------------------------

        /// <summary>Replaces the storage backend (e.g., cloud provider).</summary>
        public static void SetProvider(ILocalSaveProvider custom) => provider = custom;

        #endregion
    }
}
