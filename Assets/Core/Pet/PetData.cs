using System;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// ScriptableObject that stores all data related to a specific pet, including stats, visuals, and identifiers.
    /// </summary>
    [CreateAssetMenu(fileName = "New Pet Data", menuName = "PetCareGame/Pet Data")]
    public partial class PetData : ScriptableObject
    {
        [Tooltip("Unique identifier for the pet.")]
        public int petId;

        [Tooltip("Icon representing the pet in the UI.")]
        public Sprite petIcon;

        public Vector3 scale;

        [Tooltip("Display name of the pet.")]
        public NameTranslatedByLanguage[] petName;

        [Tooltip("Short description about the pet.")]
        public DescriptionTranslatedByLanguage[] petDescription;

        [Header("Pet Stats")]
        [Tooltip("Initial and base stats of the pet.")]
        public PetStats petStats;

        [Tooltip("Reference to the visual model or prefab used to represent the pet in the game.")]
        public PetModel petModel;
    }

    /// <summary>
    /// Struct representing the core attributes of a pet, affecting its behavior and state.
    /// </summary>
    [Serializable]
    public struct PetStats
    {
        [Tooltip("The pet's current and maximum health.")]
        public int Health;

        [Tooltip("The pet's energy level, used for actions and play.")]
        public int Energy;

        [Tooltip("Represents how hungry the pet is. 0 means full, higher values mean hunger.")]
        public int Hunger;

        [Tooltip("How clean the pet is. Lower values mean it needs a bath.")]
        public int Hygiene;

        [Tooltip("The pet's mood level, affecting its willingness to interact.")]
        public int Humor;

        public int BodyFat;
    }
}
