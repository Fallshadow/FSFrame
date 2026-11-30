using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FSFrame
{
    [CustomEditor(typeof(LocalizedText))]
    [CanEditMultipleObjects]
    public class LocalizedTextEditor : UnityEditor.UI.TextEditor
    {
        private static readonly string[] PreviewOptions = { "原文", "中文", "English" };
        private LocalizationSetting setting;
        private bool useSceneSetting;
        private SerializedProperty workSpace;
        private SerializedProperty key;
        private bool showNewEntry;
        private string newWorkSpace, newKey, chinese, english;
        private string error;

        static LocalizedTextEditor()
        {
            ObjectChangeEvents.changesPublished += OnAssetsChanged;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode && LocalizedText.PreviewLanguage.HasValue)
                    SetPreview(null, null);
            };
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            workSpace = serializedObject.FindProperty("workSpace");
            key = serializedObject.FindProperty("key");
            var label = (LocalizedText)target;
            newWorkSpace = string.IsNullOrEmpty(workSpace.stringValue)
                ? label.GetComponentInParent<UIWindowBase>(true)?.GetType().Name
                : workSpace.stringValue;
            chinese = serializedObject.FindProperty("m_Text").stringValue;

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
            base.OnInspectorGUI();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("本地化", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            using (new EditorGUI.DisabledScope(useSceneSetting && setting != null))
                setting = (LocalizationSetting)EditorGUILayout.ObjectField("语言表", setting, typeof(LocalizationSetting), false);
            if (EditorGUI.EndChangeCheck() && LocalizedText.PreviewLanguage.HasValue)
                SetPreview(setting, LocalizedText.PreviewLanguage);
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                var language = LocalizedText.PreviewLanguage;
                int currentPreview = language.HasValue ? (int)language.Value + 1 : 0;
                int selectedPreview = EditorGUILayout.Popup("编辑器预览（全局）", currentPreview, PreviewOptions);
                if (selectedPreview != currentPreview)
                    SetPreview(setting, selectedPreview == 0 ? (LanguageType?)null : (LanguageType)(selectedPreview - 1));
            }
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
            EditorGUI.showMixedValue = workSpace.hasMultipleDifferentValues || key.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            int selected = EditorGUILayout.Popup("文本词条", current + 1, options);
            if (EditorGUI.EndChangeCheck())
            {
                workSpace.stringValue = selected == 0 ? "" : entries[selected - 1].space;
                key.stringValue = selected == 0 ? "" : entries[selected - 1].term;
            }
            EditorGUI.showMixedValue = false;

            showNewEntry = EditorGUILayout.Foldout(showNewEntry, "新建词条", true);
            if (showNewEntry) DrawNewEntry();
            serializedObject.ApplyModifiedProperties();
        }

        private static void SetPreview(LocalizationSetting table, LanguageType? language)
        {
            LocalizedText.PreviewLanguage = table == null ? null : language;
            LocalizedText.PreviewSetting = LocalizedText.PreviewLanguage.HasValue ? table : null;
            RefreshPreview();
        }

        private static void OnAssetsChanged(ref ObjectChangeEventStream changes)
        {
            var table = LocalizedText.PreviewSetting;
            if (table == null) return;
            for (int i = 0; i < changes.length; i++)
            {
                if (changes.GetEventType(i) != ObjectChangeKind.ChangeAssetObjectProperties) continue;
                changes.GetChangeAssetObjectPropertiesEvent(i, out var change);
                if (change.instanceId != table.GetInstanceID()) continue;
                RefreshPreview();
                return;
            }
        }

        private static void RefreshPreview()
        {
            foreach (var label in Resources.FindObjectsOfTypeAll<LocalizedText>())
                if (label.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(label)) label.SetAllDirty();

            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();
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
