using System;
using FSFrame;

[Serializable]
public class GamePreferences
{
    private float master, music, effects;
    private LanguageType language;

    public static void Save()
    {
        var audio = AudioManager.Instance;
        SaveManager.SaveGlobalSetting(new GamePreferences
        {
            master = audio.GlobalVolume,
            music = audio.BGVolume,
            effects = audio.EffectVolume,
            language = LocalizationManager.Instance.LanguageType
        });
    }

    public static void Restore()
    {
        var saved = SaveManager.LoadGlobalSetting<GamePreferences>();
        if (saved == null) return;

        var audio = AudioManager.Instance;
        audio.GlobalVolume = saved.master;
        audio.BGVolume = saved.music;
        audio.EffectVolume = saved.effects;
        LocalizationManager.Instance.LanguageType = saved.language;
    }
}
