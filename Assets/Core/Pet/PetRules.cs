using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PetCareGame
{
    /// <summary>
    /// Defines the rules that control pet behavior, stat decay, and mood conditions.
    /// </summary>
    [CreateAssetMenu(menuName = "PetCareGame/Rules/Pet Rules", fileName = "PetRules")]
    public partial class PetRules : ScriptableObject
    {
        [Header("Stat Decay Rules")]
        [Tooltip("How often stats should decay (in seconds).")]
        public float statUpdateInterval = 60f;
        public TimeScaleType timeScaleType;

        [Tooltip("Rules that define how each stat is modified over time.")]
        public List<StatRule> statDecay = new();

        [Header("Mood Conditions")]
        [Tooltip("Conditions that define when the pet changes mood based on stat values.")]
        public List<MoodRule> moodConditions = new();

        /// <summary>
        /// Converts the stat update interval to seconds, based on the selected time scale.
        /// </summary>
        public float GetIntervalInSeconds()
        {
            float value = statUpdateInterval;
            return timeScaleType switch
            {
                TimeScaleType.Seconds => value,
                TimeScaleType.Minutes => value * 60f,
                TimeScaleType.Hours => value * 3600f,
                _ => value
            };
        }

    }

    [Serializable]
    public class StatRule
    {
        [Tooltip("Stat name to affect (e.g. Hunger, Hygiene, Energy, etc).")]
        public string statId;

        [Tooltip("Amount to add or subtract on each interval (use negative to reduce).")]
        public int changeAmount;
    }

    [Serializable]
    public class MoodRule
    {
        [Tooltip("The name of the mood (e.g. Sad, Happy, Tired, etc).")]
        public string moodId;

        [Tooltip("Priority of this mood when multiple are valid. Higher = more important.")]
        public int priority = 0;

        [Tooltip("Stat conditions that must be met to trigger this mood.")]
        public List<MoodStatCondition> conditions = new();

        [Tooltip("Whether all conditions must be true (AND) or any one (OR).")]
        public bool useAndLogic = true;
    }


    [Serializable]
    public class MoodStatCondition
    {
        [Tooltip("The stat that determines this condition.")]
        public string statId;

        [Tooltip("Mood is triggered when stat is below this % (0–1).")]
        [Range(0f, 1f)]
        public float threshold;

        [Tooltip("If true, condition is triggered when stat is ABOVE threshold.")]
        public bool invert = false;
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(PetRules))]
    public class PetRulesEditor : Editor
    {
        private SerializedProperty intervalProp, scaleTypeProp;
        private SerializedProperty statDecayProp, moodConditionsProp;

        private GUIStyle headerStyle;

        private void OnEnable()
        {
            intervalProp = serializedObject.FindProperty("statUpdateInterval");
            scaleTypeProp = serializedObject.FindProperty("timeScaleType");
            statDecayProp = serializedObject.FindProperty("statDecay");
            moodConditionsProp = serializedObject.FindProperty("moodConditions");

            headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold
            };
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.Space(5);
            DrawBox("Stat Decay Rules", () =>
            {
                EditorGUILayout.PropertyField(intervalProp, new GUIContent("Update Interval"));
                EditorGUILayout.PropertyField(scaleTypeProp, new GUIContent("Time Scale"));

                EditorGUILayout.Space(3);
                for (int i = 0; i < statDecayProp.arraySize; i++)
                {
                    var rule = statDecayProp.GetArrayElementAtIndex(i);
                    var statId = rule.FindPropertyRelative("statId");
                    var amount = rule.FindPropertyRelative("changeAmount");

                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Stat Rule #" + (i + 1), headerStyle);
                    if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    {
                        statDecayProp.DeleteArrayElementAtIndex(i);
                        break;
                    }
                    EditorGUILayout.EndHorizontal();

                    EditorGUILayout.PropertyField(statId);
                    EditorGUILayout.PropertyField(amount);
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space(2);
                }

                if (GUILayout.Button("+ Add Stat Rule", GUILayout.Height(25)))
                    statDecayProp.arraySize++;
            });

            EditorGUILayout.Space(10);

            DrawBox("Mood Conditions", () =>
            {
                for (int i = 0; i < moodConditionsProp.arraySize; i++)
                {
                    var mood = moodConditionsProp.GetArrayElementAtIndex(i);
                    var moodId = mood.FindPropertyRelative("moodId");
                    var priority = mood.FindPropertyRelative("priority");
                    var logic = mood.FindPropertyRelative("useAndLogic");
                    var conditions = mood.FindPropertyRelative("conditions");

                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Mood Rule #" + (i + 1), headerStyle);
                    if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    {
                        moodConditionsProp.DeleteArrayElementAtIndex(i);
                        break;
                    }
                    EditorGUILayout.EndHorizontal();

                    EditorGUILayout.PropertyField(moodId);
                    EditorGUILayout.PropertyField(priority);
                    EditorGUILayout.PropertyField(logic, new GUIContent("Use AND Logic"));

                    EditorGUILayout.Space(4);
                    EditorGUILayout.LabelField("Stat Conditions", EditorStyles.miniBoldLabel);

                    for (int j = 0; j < conditions.arraySize; j++)
                    {
                        var cond = conditions.GetArrayElementAtIndex(j);
                        var stat = cond.FindPropertyRelative("statId");
                        var thresh = cond.FindPropertyRelative("threshold");
                        var invert = cond.FindPropertyRelative("invert");

                        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.LabelField("Condition #" + (j + 1), EditorStyles.label);
                        if (GUILayout.Button("Remove", GUILayout.Width(70)))
                        {
                            conditions.DeleteArrayElementAtIndex(j);
                            break;
                        }
                        EditorGUILayout.EndHorizontal();

                        EditorGUILayout.PropertyField(stat);
                        EditorGUILayout.PropertyField(thresh);
                        EditorGUILayout.PropertyField(invert);
                        EditorGUILayout.EndVertical();
                    }

                    if (GUILayout.Button("+ Add Condition", GUILayout.Height(22)))
                        conditions.arraySize++;

                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space(4);
                }

                if (GUILayout.Button("+ Add Mood Rule", GUILayout.Height(26)))
                    moodConditionsProp.arraySize++;
            });

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawBox(string title, System.Action content)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(title, headerStyle);
            EditorGUILayout.Space(4);
            content.Invoke();
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(6);
        }
    }
#endif
}
