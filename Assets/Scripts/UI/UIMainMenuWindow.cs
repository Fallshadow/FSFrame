using FSFrame;
using UnityEngine;
using UnityEngine.UI;

[UIElement(true, "UI/UIMainMenuWindow", 0)]
public class UIMainMenuWindow : UIWindowBase
{
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueGameButton;
    [SerializeField] private Button rankButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button exitButton;

    public override void Init()
    {
        base.Init();
        newGameButton.onClick.AddListener(newGameButton_OnClick);
        continueGameButton.onClick.AddListener(continueGameButton_OnClick);
        rankButton.onClick.AddListener(rankButton_OnClick);
        settingButton.onClick.AddListener(settingButton_OnClick);
        exitButton.onClick.AddListener(exitButton_OnClick);
    }

    private void playButtonAudio()
    {
        AudioManager.Instance.PlayOneShot("Audio/Button",UIManager.Instance);
    }

    private void newGameButton_OnClick()
    {
        playButtonAudio();
        Close();
        UIManager.Instance.Show<UIUserNameWindow>();
    }
    
    private void continueGameButton_OnClick()
    {
        playButtonAudio();
        Close();
        UIManager.Instance.Show<UISaveSelectWindow>();
    }

    public void FocusContinueButton() => continueGameButton.Select();
    public void FocusSettingsButton() => settingButton.Select();
    public void FocusNewGameButton() => newGameButton.Select();
    
    private void rankButton_OnClick()
    {
        playButtonAudio();
        
    }
    
    private void settingButton_OnClick()
    {
        playButtonAudio();
        Close();
        UIManager.Instance.Show<UISettingsWindow>();
    }
    
    private void exitButton_OnClick()
    {
        playButtonAudio();
        
    }
}
