using UnityEngine;

namespace PetCareGame
{
    public static class FeedingManager
    {
        /// <summary>
        /// Tries to feed the current pet with <paramref name="food"/>.
        /// Returns true if the food is accepted and consumed.
        /// </summary>
        public static bool TryFeed(FoodData food)
        {
            if (!food) return false;

            int hunger = PlayerSave.GetStat("Hunger", 0);
            if (hunger < 0) return false;        

            float chance = GetAcceptanceChance(food);
            bool accepted = Random.value <= chance;

            var anim = UIMainMenu.Instance.GetPetModel();
                                
            if (!accepted) { anim.PlayAngry(); return false; }
            int selectedPet = PlayerSave.GetPet();
            PetData _petData = GameInstance.Instance.GetPetDataById(selectedPet);

            PlayerSave.SetStat("Health", food.petStats.Health, _petData.petStats.Health);
            PlayerSave.SetStat("Energy", food.petStats.Energy, _petData.petStats.Energy);
            PlayerSave.SetStat("Hunger", food.petStats.Hunger, _petData.petStats.Hunger);
            PlayerSave.SetStat("Hygiene", food.petStats.Hygiene, _petData.petStats.Hygiene);
            PlayerSave.SetStat("Humor", food.petStats.Humor, _petData.petStats.Humor);
            PlayerSave.SetStat("BodyFat", food.petStats.BodyFat, _petData.petStats.BodyFat);
            PlayerSave.AddExp(food.expWhenEating);
            anim.PlayEating();
            return true;
        }

        /* ---------- helpers ---------- */

        private static float GetAcceptanceChance(FoodData f)
        {
            int petId = PlayerSave.GetPet();
            foreach (var p in f.preferences)
                if (p.petId == petId)
                    return p.preference switch
                    {
                        PreferenceLevel.Like => 1f,
                        PreferenceLevel.Neutral => 0.75f,
                        _ => 0.33f
                    };
            return 0.75f; 
        }
    }
}
