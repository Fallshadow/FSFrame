using FSFrame;
using UnityEngine;
using UnityEngine.UI;

[UIElement(true, "UI/UIUserNameWindow", 0)]
public class UIUserNameWindow : UIWindowBase
{
    [SerializeField] private InputField input_username;

    [SerializeField] private Button btn_back;
    [SerializeField] private Button btn_confirm;

    public override void Init()
    {
        base.Init();
        btn_back.onClick.AddListener(OnCloseClick);
        btn_confirm.onClick.AddListener(OnYesClick);
    }

    public override void OnYesClick()
    {
        if (input_username.text.Length < 1)
        {
            UIManager.Instance.AddTipsByLocalization(LocalizationConstant.UITips.UserNamePleaseEnterTip);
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
        UIManager.Instance.Show<UIMainMenuWindow>().FocusNewGameButton();
    }

    public override void Close()
    {
        input_username.text = "";
        base.Close();
    }
}