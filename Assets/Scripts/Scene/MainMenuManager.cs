using FSFrame;

public class MainMenuManager : LogicManagerBase<MainMenuManager>
{
    private UIMainMenuWindow menu;

    private void Start()
    {
        GamePreferences.Restore();
        AudioManager.Instance.PlayBGAudio("Audio/BG/Menu");
        menu = UIManager.Instance.Show<UIMainMenuWindow>();
        RegisterEventListener();
    }

    protected override void OnEnable()
    {
        // 首次订阅放在 Start，等 GameRoot.Awake 初始化对象池。
        if (menu != null) RegisterEventListener();
    }
    
    protected override void RegisterEventListener()
    {
        EventManager.AddEventListener<string>(GameEventID_MainMenu.StartGame, CreateNewSaveAndEnterGame);
        EventManager.AddEventListener<SaveItem>(GameEventID_MainMenu.ContinueGame, EnterGame);
    }

    protected override void CancelEventListener()
    {
        EventManager.RemoveEventListener<string>(GameEventID_MainMenu.StartGame, CreateNewSaveAndEnterGame);
        EventManager.RemoveEventListener<SaveItem>(GameEventID_MainMenu.ContinueGame, EnterGame);
    }

    private void CreateNewSaveAndEnterGame(string userName)
    {
        SaveItem save = SaveManager.CreateSaveItem(userName);
        menu.Close();
        EnterGame(save);
    }

    private void EnterGame(SaveItem save)
    {
        GameSession.CurrentSave = save;
        FSSceneManager.LoadScene("Game");
    }
}
