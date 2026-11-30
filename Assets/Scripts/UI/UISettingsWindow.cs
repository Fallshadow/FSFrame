using System;
using FSFrame;
using UnityEngine;
using UnityEngine.UI;

[UIElement(true, "UI/UISettingsWindow", 1)]
public class UISettingsWindow : UIWindowBase
{
    [Serializable]
    private class VolumeControl
    {
        public Slider slider;
        public Text percentage;

        public void Bind(Action<float> apply)
        {
            slider.onValueChanged.AddListener(value =>
            {
                apply(value / 100f);
                percentage.text = value + "%";
            });
        }

        public void Show(float volume)
        {
            int percent = Mathf.RoundToInt(volume * 100f);
            slider.SetValueWithoutNotify(percent);
            percentage.text = percent + "%";
        }
    }

    [SerializeField] private VolumeControl master, music, effects;
    [SerializeField] private Dropdown language;
    [SerializeField] private Button backButton;

    public override void Init()
    {
        var audio = AudioManager.Instance;
        master.Bind(value => audio.GlobalVolume = value);
        music.Bind(value => audio.BGVolume = value);
        effects.Bind(value => audio.EffectVolume = value);
        language.onValueChanged.AddListener(index => LocalizationManager.Instance.LanguageType = (LanguageType)index);
        backButton.onClick.AddListener(OnCloseClick);
    }

    public override void OnShow()
    {
        base.OnShow();
        var audio = AudioManager.Instance;
        master.Show(audio.GlobalVolume);
        music.Show(audio.BGVolume);
        effects.Show(audio.EffectVolume);
        master.slider.Select();
    }

    protected override void OnUpdateLanguage()
    {
        language.SetValueWithoutNotify((int)LocalizationManager.Instance.LanguageType);
    }

    public override void OnCloseClick()
    {
        GamePreferences.Save();
        AudioManager.Instance.PlayOneShot("Audio/Button", UIManager.Instance);
        Close();
        UIManager.Instance.Show<UIMainMenuWindow>().FocusSettingsButton();
    }

    private void OnApplicationQuit()
    {
        if (isActiveAndEnabled) GamePreferences.Save();
    }
}
