using FSFrame;
using UnityEngine;
using UnityEngine.UI;

[UIElement(true, "UI/UIMainMenuWindow", 0)]
public class UIMainMenuWindow : UIWindowBase
{
    [SerializeField] private Text title;
    
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueGameButton;
    [SerializeField] private Button rankButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button exitButton;
    
    [SerializeField] private Text newGameButtonText;
    [SerializeField] private Text continueGameButtonText;
    [SerializeField] private Text rankButtonText;
    [SerializeField] private Text settingButtonText;
    [SerializeField] private Text exitButtonText;

    public override void Init()
    {
        base.Init();
        newGameButton.onClick.AddListener(newGameButton_OnClick);
        continueGameButton.onClick.AddListener(continueGameButton_OnClick);
        rankButton.onClick.AddListener(rankButton_OnClick);
        settingButton.onClick.AddListener(settingButton_OnClick);
        exitButton.onClick.AddListener(exitButton_OnClick);
    }

    protected override void OnUpdateLanguage()
    {
        base.OnUpdateLanguage();
        title.Localization(LocalizationConstant.UIMainMenuWindow, "title");
        newGameButtonText.Localization(LocalizationConstant.UIMainMenuWindow, "newGameButtonText");
        continueGameButtonText.Localization(LocalizationConstant.UIMainMenuWindow, "continueGameButtonText");
        rankButtonText.Localization(LocalizationConstant.UIMainMenuWindow, "rankButtonText");
        settingButtonText.Localization(LocalizationConstant.UIMainMenuWindow, "settingButtonText");
        exitButtonText.Localization(LocalizationConstant.UIMainMenuWindow, "exitButtonText");
    }
    
    private void playButtonAudio()
    {
        AudioManager.Instance.PlayOneShot("Audio/Button",UIManager.Instance);
    }

    private void newGameButton_OnClick()
    {
        playButtonAudio();
        UIManager.Instance.Show<UIUserNameWindow>();
    }
    
    private void continueGameButton_OnClick()
    {
        playButtonAudio();
        
    }
    
    private void rankButton_OnClick()
    {
        playButtonAudio();
        
    }
    
    private void settingButton_OnClick()
    {
        playButtonAudio();
        
    }
    
    private void exitButton_OnClick()
    {
        playButtonAudio();
        
    }
}