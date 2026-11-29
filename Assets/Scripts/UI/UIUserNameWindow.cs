using FSFrame;
using UnityEngine;
using UnityEngine.UI;

[UIElement(true, "UI/UIUserNameWindow", 0)]
public class UIUserNameWindow : UIWindowBase
{
    [SerializeField] private Text text_usernametitle;
    
    [SerializeField] private InputField input_username;

    [SerializeField] private Button btn_back;
    [SerializeField] private Button btn_confirm;
    
    [SerializeField] private Text text_back;
    [SerializeField] private Text text_confirm;

    public override void Init()
    {
        base.Init();
        btn_back.onClick.AddListener(OnCloseClick);
        btn_confirm.onClick.AddListener(OnYesClick);
    }

    protected override void OnUpdateLanguage()
    {
        base.OnUpdateLanguage();
        text_usernametitle.Localization(LocalizationConstant.UIUserNameWindow, "text_usernametitle");
        input_username.placeholder.GetComponent<Text>().Localization(LocalizationConstant.UIUserNameWindow, "input_username_placeholder");
        text_back.Localization(LocalizationConstant.UIUserNameWindow, "text_back");
        text_confirm.Localization(LocalizationConstant.UIUserNameWindow, "text_confirm");
    }

    public override void OnYesClick()
    {
        if (input_username.text.Length < 1)
        {
            UIManager.Instance.AddTipsByLocalization(LocalizationConstant.UITips);
        }
        else
        {
            AudioManager.Instance.PlayOneShot("Audio/Button",UIManager.Instance);
            EventManager.EventTrigger<string>(GameEventID_MainMenu.StartGame, input_username.text);
            base.OnYesClick();
        }
    }

    public override void OnCloseClick()
    {
        AudioManager.Instance.PlayOneShot("Audio/Button",UIManager.Instance);
        base.OnCloseClick();
    }

    public override void Close()
    {
        input_username.text = "";
        base.Close();
    }
}