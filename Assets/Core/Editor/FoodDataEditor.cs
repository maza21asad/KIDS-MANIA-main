using UnityEditor;
using UnityEngine;

namespace PetCareGame.Editor
{
    /// <summary>
    /// Custom Inspector for <see cref="FoodData"/> with organized layout and inline preview.
    /// </summary>
    [CustomEditor(typeof(FoodData))]
    public class FoodDataEditor : UnityEditor.Editor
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

            DrawBox("Food Item Info", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("foodId"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("foodIcon"), GUILayout.Height(64));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("foodName"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("foodDescription"));
            });

            DrawBox("Currency & Price", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("currencyId"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("price"));
            });

            DrawBox("EXP", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("expWhenEating"));
            });

            DrawBox("Stats Granted", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("petStats"), true);
            });

            DrawBox("Pet Preferences", () =>
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("preferences"), true);
            });

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawBox(string title, System.Action content)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(title, headerStyle);
            EditorGUILayout.Space(2);
            content.Invoke();
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(6);
        }
    }
}
