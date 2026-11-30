/// <summary>
/// 本地化词条常量。情景空间（WorkSpace）和词条键（Key）统一在这里维护，
/// 代码里不再直接写死 "UISaveSelectWindow"、"slotName" 这类字符串。
/// 词条的具体内容仍然在 LocalizationSetting 资产里配置。
/// </summary>
public static class LocalizationConstant
{
    /// <summary>UI 通用提示，键名约定为“界面名_用途”。</summary>
    public static class UITips
    {
        public const string WorkSpace = "UITips";
        public const string UserNamePleaseEnterTip = "UIUserNameWindow_PleaseEnterTip";
    }

    /// <summary>存档选择界面。WorkSpace 与窗口类名保持一致。</summary>
    public static class UISaveSelectWindow
    {
        public const string WorkSpace = "UISaveSelectWindow";
        public const string Title = "title";
        public const string Empty = "empty";
        public const string SlotName = "slotName";
    }
}
