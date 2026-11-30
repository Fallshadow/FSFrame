using UnityEngine;
using UnityEngine.UI;

namespace FSFrame
{
    [AddComponentMenu("UI/Localized Text")]
    public sealed class LocalizedText : Text
    {
        [SerializeField] private string workSpace;
        [SerializeField] private string key;

        private bool subscribed;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (!Application.IsPlaying(gameObject)) return;

            EventManager.AddEventListener(GameEventID_UICommon.LocalizationUpdateLanguage, Refresh);
            subscribed = true;
            if (LocalizationManager.Instance != null) Refresh();
        }

        protected override void OnDisable()
        {
            if (subscribed)
            {
                EventManager.RemoveEventListener(GameEventID_UICommon.LocalizationUpdateLanguage, Refresh);
                subscribed = false;
            }
            base.OnDisable();
        }

        private void Refresh()
        {
            if (string.IsNullOrEmpty(workSpace) || string.IsNullOrEmpty(key)) return;

            text = LocalizationManager.Instance.GetLocalizationData<L_Text>(workSpace, key).content;
        }

#if UNITY_EDITOR
        public static LanguageType? PreviewLanguage { get; set; }
        public static LocalizationSetting PreviewSetting { get; set; }

        public override string text
        {
            get
            {
                if (PreviewLanguage.HasValue && PreviewSetting != null && !Application.IsPlaying(gameObject) &&
                    !string.IsNullOrEmpty(workSpace) && !string.IsNullOrEmpty(key))
                    return PreviewSetting.GetLocalizationData<L_Text>(workSpace, key, PreviewLanguage.Value).content;

                return base.text;
            }
            set => base.text = value;
        }

        // uGUI 的布局计算直接读取 m_Text。使用预览文本测量，保留序列化的原文。
        public override float preferredWidth => cachedTextGeneratorForLayout.GetPreferredWidth(
            text, GetGenerationSettings(Vector2.zero)) / pixelsPerUnit;

        public override float preferredHeight => cachedTextGeneratorForLayout.GetPreferredHeight(
            text, GetGenerationSettings(new Vector2(GetPixelAdjustedRect().width, 0f))) / pixelsPerUnit;
#endif
    }
}
