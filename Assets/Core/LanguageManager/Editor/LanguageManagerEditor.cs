#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

namespace LanguageManager
{
    /// <summary>
    /// Custom Editor for the LanguageManager component.
    /// Provides a user interface in the Unity Inspector for managing languages and text entries,
    /// as well as importing and exporting data in JSON, CSV, and XML formats.
    /// </summary>
    [CustomEditor(typeof(LanguageManager))]
    public class LanguageManagerEditor : Editor
    {
        SerializedProperty languageModeProp;
        SerializedProperty enableTextFormattingProp;
        SerializedProperty disableTMPWarningsProp;
        SerializedProperty currentLanguageIDProp;
        SerializedProperty languagesProp;
        SerializedProperty textEntriesProp;

        // Flags to control dialog opening
        private bool openExportJSONDialog = false;
        private bool openImportJSONDialog = false;
        private bool openExportCSVDialog = false;
        private bool openImportCSVDialog = false;
        private bool openExportXMLDialog = false;
        private bool openImportXMLDialog = false;
        private bool openExportBaseModelJSONDialog = false;
        private bool openExportBaseModelCSVDialog = false;
        private bool openExportBaseModelXMLDialog = false;

        /// <summary>
        /// Initializes the SerializedProperties when the editor is enabled.
        /// </summary>
        void OnEnable()
        {
            languageModeProp = serializedObject.FindProperty("languageMode");
            disableTMPWarningsProp = serializedObject.FindProperty("disableTMPWarnings");
            enableTextFormattingProp = serializedObject.FindProperty("enableTextFormatting");
            currentLanguageIDProp = serializedObject.FindProperty("currentLanguageID");
            languagesProp = serializedObject.FindProperty("Languages");
            textEntriesProp = serializedObject.FindProperty("TextEntries");
        }

        /// <summary>
        /// Overrides the default Inspector GUI to provide custom controls for the LanguageManager.
        /// </summary>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            LanguageManager myTarget = (LanguageManager)target;

            EditorGUILayout.LabelField("Language Manager", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(disableTMPWarningsProp, new GUIContent("Disable TMP Warnings"));
            EditorGUILayout.PropertyField(enableTextFormattingProp, new GUIContent("Enable Text Formatting"));
            // Display and edit the language mode
            EditorGUILayout.PropertyField(languageModeProp, new GUIContent("Language Mode"));
            // Display and edit the current language ID
            EditorGUILayout.PropertyField(currentLanguageIDProp, new GUIContent("Current Language ID"));

            // Display lists only if the mode is InternalDatabase
            if (myTarget.languageMode == LanguageMode.InternalDatabase)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Languages", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(languagesProp, true); // true to include children

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Text Entries", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(textEntriesProp, true); // true to include children
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("It's recommended to export a backup before importing any of the file types.", MessageType.Info);

            EditorGUILayout.LabelField("Import / Export", EditorStyles.boldLabel);

            // Import/Export Buttons
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Export JSON"))
            {
                openExportJSONDialog = true;
            }
            if (GUILayout.Button("Import JSON"))
            {
                openImportJSONDialog = true;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Export CSV"))
            {
                openExportCSVDialog = true;
            }
            if (GUILayout.Button("Import CSV"))
            {
                openImportCSVDialog = true;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Export XML"))
            {
                openExportXMLDialog = true;
            }
            if (GUILayout.Button("Import XML"))
            {
                openImportXMLDialog = true;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Export Base Model", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Base Model JSON"))
            {
                openExportBaseModelJSONDialog = true;
            }
            if (GUILayout.Button("Base Model CSV"))
            {
                openExportBaseModelCSVDialog = true;
            }
            if (GUILayout.Button("Base Model XML"))
            {
                openExportBaseModelXMLDialog = true;
            }
            EditorGUILayout.EndHorizontal();

           
            serializedObject.ApplyModifiedProperties();

            // Handle Export JSON Dialog
            if (openExportJSONDialog)
            {
                openExportJSONDialog = false;
                string filePath = EditorUtility.SaveFilePanel("Export JSON", "", "languages.json", "json");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ExportLanguagesToJSON(filePath);
                    EditorUtility.DisplayDialog("Export JSON", "Exported to JSON successfully.", "OK");
                }
            }

            // Handle Import JSON Dialog
            if (openImportJSONDialog)
            {
                openImportJSONDialog = false;
                string filePath = EditorUtility.OpenFilePanel("Import JSON", "", "json");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ImportLanguagesFromJSON(filePath);
                    EditorUtility.DisplayDialog("Import JSON", "Imported from JSON successfully.", "OK");
                }
            }

            // Handle Export CSV Dialog
            if (openExportCSVDialog)
            {
                openExportCSVDialog = false;
                string filePath = EditorUtility.SaveFilePanel("Export CSV", "", "languages.csv", "csv");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ExportLanguagesToCSV(filePath);
                    EditorUtility.DisplayDialog("Export CSV", "Exported to CSV successfully.", "OK");
                }
            }

            // Handle Import CSV Dialog
            if (openImportCSVDialog)
            {
                openImportCSVDialog = false;
                string filePath = EditorUtility.OpenFilePanel("Import CSV", "", "csv");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ImportLanguagesFromCSV(filePath);
                    EditorUtility.DisplayDialog("Import CSV", "Imported from CSV successfully.", "OK");
                }
            }

            // Handle Export XML Dialog
            if (openExportXMLDialog)
            {
                openExportXMLDialog = false;
                string filePath = EditorUtility.SaveFilePanel("Export XML", "", "languages.xml", "xml");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ExportLanguagesToXML(filePath);
                    EditorUtility.DisplayDialog("Export XML", "Exported to XML successfully.", "OK");
                }
            }

            // Handle Import XML Dialog
            if (openImportXMLDialog)
            {
                openImportXMLDialog = false;
                string filePath = EditorUtility.OpenFilePanel("Import XML", "", "xml");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ImportLanguagesFromXML(filePath);
                    EditorUtility.DisplayDialog("Import XML", "Imported from XML successfully.", "OK");
                }
            }

            // Handle Export Base Model JSON Dialog
            if (openExportBaseModelJSONDialog)
            {
                openExportBaseModelJSONDialog = false;
                string filePath = EditorUtility.SaveFilePanel("Export Base Model JSON", "", "base_model.json", "json");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ExportBaseModel("JSON", filePath);
                    EditorUtility.DisplayDialog("Export Base Model JSON", "Exported base model to JSON successfully.", "OK");
                }
            }

            // Handle Export Base Model CSV Dialog
            if (openExportBaseModelCSVDialog)
            {
                openExportBaseModelCSVDialog = false;
                string filePath = EditorUtility.SaveFilePanel("Export Base Model CSV", "", "base_model.csv", "csv");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ExportBaseModel("CSV", filePath);
                    EditorUtility.DisplayDialog("Export Base Model CSV", "Exported base model to CSV successfully.", "OK");
                }
            }

            // Handle Export Base Model XML Dialog
            if (openExportBaseModelXMLDialog)
            {
                openExportBaseModelXMLDialog = false;
                string filePath = EditorUtility.SaveFilePanel("Export Base Model XML", "", "base_model.xml", "xml");
                if (!string.IsNullOrEmpty(filePath))
                {
                    myTarget.ExportBaseModel("XML", filePath);
                    EditorUtility.DisplayDialog("Export Base Model XML", "Exported base model to XML successfully.", "OK");
                }
            }
        }
    }
}
#endif
