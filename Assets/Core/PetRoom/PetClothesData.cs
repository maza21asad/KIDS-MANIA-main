using UnityEngine;
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PetCareGame
{
    /// <summary>
    /// Defines a single clothing item for pets, including visual data and optional color override.
    /// </summary>
    [CreateAssetMenu(fileName = "New Pet Clothes", menuName = "PetCareGame/Pet Clothes Data")]
    public class PetClothesData : ScriptableObject
    {
        [Header("Item Info")]
        [Tooltip("Unique identifier for this clothing item.")]
        public string itemId;

        [Tooltip("Icon that represents this item in the UI.")]
        public Sprite itemIcon;

        [Tooltip("Localized display name of the item.")]
        public NameTranslatedByLanguage[] itemName;

        [Tooltip("Localized description of the item.")]
        public DescriptionTranslatedByLanguage[] itemDescription;

        [Header("Item shop info")]
        public string currencyId = "GO";
        public int itemPrice;

        [Header("Appearance Options")]
        [Tooltip("Enable to change the pet's base color when this item is equipped.")]
        public bool overridePetColor;

        [Tooltip("The new color applied to the pet if override is enabled.")]
        public Color overrideColor;


        [Header("Item Slot Type")]
        public clothBuyType clothBuyType;
        [Tooltip("The clothing slot this item belongs to (e.g., Hat, Shirt, Shoes).")]
        public string clothSlotType;
    }

    public enum clothBuyType
    {
        Normal,
        Premium
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(PetClothesData))]
    public class PetClothesDataEditor : Editor
    {
        private GUIStyle headerStyle;

        private void OnEnable()
        {
            headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold
            };
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawBox("Item Info", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("itemId"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("itemIcon"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("itemName"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("itemDescription"));
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField("Item Price", headerStyle);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("currencyId"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("itemPrice"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("clothBuyType"));
            });

            DrawBox("Appearance Options", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("overridePetColor"), new GUIContent("Override Pet Color"));
                if (serializedObject.FindProperty("overridePetColor").boolValue)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("overrideColor"));
                }
            });

            DrawBox("Clothing Slot", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("clothSlotType"));
            });

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawBox(string title, Action content)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(title, headerStyle);
            EditorGUILayout.Space(2);
            content.Invoke();
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(6);
        }
    }
#endif
}
