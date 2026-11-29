using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Video;
#if UNITY_EDITOR
using System.Linq;
#endif

namespace FSFrame
{
    public enum LanguageType
    {
        Chinese = 0,
        English = 1
    }

    public interface ILocalizationResource
    {
    }

    [Serializable]
    public class L_Text : ILocalizationResource
    {
        public string content;
    }

    [Serializable]
    public class L_Image : ILocalizationResource
    {
        public Sprite content;
    }

    [Serializable]
    public class L_Audio : ILocalizationResource
    {
        public AudioClip content;
    }

    [Serializable]
    public class L_Video : ILocalizationResource
    {
        public VideoClip content;
    }

    [Serializable]
    public class LocalizationData
    {
        [DictionaryDrawerSettings(DisplayMode = DictionaryDisplayOptions.OneLine, KeyLabel = "语言类型", ValueLabel = "资源内容")]
        public Dictionary<LanguageType, ILocalizationResource> Content = new()
        {
            { LanguageType.Chinese, null },
            { LanguageType.English, null }
        };
    }

    [CreateAssetMenu(fileName = "LocalizationSetting", menuName = "FSFrame/本地化配置")]
    public class LocalizationSetting : ConfigBase
    {
        [SerializeField]
        [DictionaryDrawerSettings(DisplayMode = DictionaryDisplayOptions.OneLine, KeyLabel = "情景空间", ValueLabel = "本地化数据")]
        private Dictionary<string, Dictionary<string, LocalizationData>> content = new();

        public T GetLocalizationData<T>(string workSpace, string key, LanguageType language)
            where T : class, ILocalizationResource
        {
            return content[workSpace][key].Content[language] as T;
        }

        public bool TryGetText(string workSpace, string key, LanguageType language, out string text)
        {
            text = null;
            if (!content.TryGetValue(workSpace, out var entries) || entries == null ||
                !entries.TryGetValue(key, out var data) || data?.Content == null ||
                !data.Content.TryGetValue(language, out var resource) || !(resource is L_Text value))
                return false;

            text = value.content;
            return text != null;
        }

#if UNITY_EDITOR
        public IEnumerable<string> GetTextWorkSpaces() => content.Keys;

        public IEnumerable<string> GetTextKeys(string workSpace)
        {
            if (!content.TryGetValue(workSpace, out var entries) || entries == null) yield break;
            foreach (var entry in entries)
                if (entry.Value?.Content != null && entry.Value.Content.Values.Any(value => value is L_Text))
                    yield return entry.Key;
        }

        public bool TryAddText(string workSpace, string key, string chinese, string english)
        {
            if (string.IsNullOrWhiteSpace(workSpace) || string.IsNullOrWhiteSpace(key) ||
                string.IsNullOrWhiteSpace(chinese) || string.IsNullOrWhiteSpace(english)) return false;

            if (!content.TryGetValue(workSpace, out var entries) || entries == null)
                content[workSpace] = entries = new Dictionary<string, LocalizationData>();
            if (entries.ContainsKey(key)) return false;

            entries.Add(key, new LocalizationData
            {
                Content =
                {
                    [LanguageType.Chinese] = new L_Text { content = chinese },
                    [LanguageType.English] = new L_Text { content = english }
                }
            });
            return true;
        }
#endif
    }
}
