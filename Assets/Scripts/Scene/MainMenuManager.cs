using UnityEngine;
using FSFrame;

public class MainMenuManager : LogicManagerBase<MainMenuManager>
{
    private void Start()
    {
        AudioManager.Instance.PlayBGAudio("Audio/BG/Menu");
        UIManager.Instance.Show<UIMainMenuWindow>();
    }
    
    protected override void RegisterEventListener()
    {
        EventManager.AddEventListener<string>(GameEventID_MainMenu.StartGame, CreateNewSaveAndEnterGame);
    }

    protected override void CancelEventListener()
    {
        EventManager.RemoveEventListener<string>(GameEventID_MainMenu.StartGame, CreateNewSaveAndEnterGame);
    }

    private void CreateNewSaveAndEnterGame(string userName)
    {
        SaveManager.CreateSaveItem();

        Debug.Log("创建存档");
        
        EnterGame();
    }

    private void EnterGame()
    {
        Debug.Log("进入游戏");
        FSSceneManager.LoadScene("Game");
    }
}