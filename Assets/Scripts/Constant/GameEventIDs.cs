public static class GameEventID_MainMenu
{
    private const int Group = 1 << 16;

    public const int StartGame = Group | 1;
    public const int ContinueGame = Group | 2;
}

public static class GameEventID_SceneChange
{
    private const int Group = 2 << 16;

    public const int LoadingProgress = Group | 1;
    public const int LoadingCompleted = Group | 2;
}

public static class GameEventID_UICommon
{
    private const int Group = 3 << 16;

    public const int LocalizationUpdateLanguage = Group | 1;
}
