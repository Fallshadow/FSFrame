using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace FSFrame
{
    [CustomEditor(typeof(LocalizedText))]
    public class LocalizedTextEditor : Editor
    {
        private LocalizationSetting setting;
        private bool useSceneSetting;
        private SerializedProperty workSpace;
        private SerializedProperty key;
        private bool showNewEntry;
        private string newWorkSpace, newKey, chinese, english;
        private string error;

        private void OnEnable()
        {
            workSpace = serializedObject.FindProperty("workSpace");
            key = serializedObject.FindProperty("key");
            var label = (LocalizedText)target;
            newWorkSpace = string.IsNullOrEmpty(workSpace.stringValue)
                ? label.GetComponentInParent<UIWindowBase>(true)?.GetType().Name
                : workSpace.stringValue;
            chinese = label.GetComponent<Text>().text;

            var settings = FindObjectsOfType<LocalizationManager>(true)
                .Select(manager => manager.Setting).Where(asset => asset != null).Distinct().ToArray();
            useSceneSetting = settings.Length == 1;
            if (useSceneSetting)
                setting = settings[0];
            else if (settings.Length == 0)
            {
                var assets = AssetDatabase.FindAssets("t:LocalizationSetting");
                if (assets.Length == 1)
                    setting = AssetDatabase.LoadAssetAtPath<LocalizationSetting>(AssetDatabase.GUIDToAssetPath(assets[0]));
            }
        }

        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(useSceneSetting && setting != null))
                setting = (LocalizationSetting)EditorGUILayout.ObjectField("语言表", setting, typeof(LocalizationSetting), false);
            if (setting == null)
            {
                EditorGUILayout.HelpBox("请选择游戏使用的 LocalizationSetting。", MessageType.Info);
                return;
            }

            serializedObject.Update();
            var entries = (from space in setting.GetTextWorkSpaces()
                           from term in setting.GetTextKeys(space)
                           orderby space, term
                           select (space, term)).ToList();
            int current = entries.FindIndex(entry => entry.space == workSpace.stringValue && entry.term == key.stringValue);
            string first = current < 0 && !string.IsNullOrEmpty(key.stringValue)
                ? $"缺少词条：{workSpace.stringValue}/{key.stringValue}" : "未绑定";
            var options = new[] { first }.Concat(entries.Select(entry => $"{entry.space}/{entry.term}")).ToArray();
            int selected = EditorGUILayout.Popup("文本词条", current + 1, options);
            if (selected != current + 1)
            {
                workSpace.stringValue = selected == 0 ? "" : entries[selected - 1].space;
                key.stringValue = selected == 0 ? "" : entries[selected - 1].term;
            }

            showNewEntry = EditorGUILayout.Foldout(showNewEntry, "新建词条", true);
            if (showNewEntry) DrawNewEntry();
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawNewEntry()
        {
            EditorGUI.BeginChangeCheck();
            newWorkSpace = EditorGUILayout.TextField("分组", newWorkSpace);
            newKey = EditorGUILayout.TextField("词条键", newKey);
            chinese = EditorGUILayout.TextField("中文", chinese);
            english = EditorGUILayout.TextField("English", english);
            if (EditorGUI.EndChangeCheck()) error = null;
            if (error != null) EditorGUILayout.HelpBox(error, MessageType.Warning);

            using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(newWorkSpace) || string.IsNullOrWhiteSpace(newKey)
                       || string.IsNullOrWhiteSpace(chinese) || string.IsNullOrWhiteSpace(english)))
            {
                if (!GUILayout.Button("创建并绑定")) return;
            }

            var group = newWorkSpace.Trim();
            var term = newKey.Trim();
            Undo.RegisterCompleteObjectUndo(setting, "创建本地化词条");
            if (!setting.TryAddText(group, term, chinese, english))
            {
                error = $"词条已存在：{group}/{term}";
                return;
            }

            EditorUtility.SetDirty(setting);
            AssetDatabase.SaveAssetIfDirty(setting);
            workSpace.stringValue = group;
            key.stringValue = term;
            showNewEntry = false;
        }
    }
}
