using System.Collections.Generic;
using FSFrame;
using UnityEngine;
using UnityEngine.UI;

[UIElement(true, "UI/UISaveSelectWindow", 1)]
public class UISaveSelectWindow : UIWindowBase
{
    [SerializeField] private UIVirtualList saveList;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject emptyState;

    private List<SaveItem> saves;

    public override void Init()
    {
        backButton.onClick.AddListener(OnCloseClick);
    }

    public override void OnShow()
    {
        saves = SaveManager.GetSaveItemListByUpdateTime();
        emptyState.SetActive(saves.Count == 0);
        base.OnShow();
        backButton.Select();
    }

    protected override void OnUpdateLanguage()
    {
        string slotName = LocalizationManager.Instance.GetLocalizationData<L_Text>(
            LocalizationConstant.UISaveSelectWindow.WorkSpace,
            LocalizationConstant.UISaveSelectWindow.SlotName).content;
        saveList.SetItems(saves.Count, (row, index) =>
        {
            SaveItem save = saves[index];
            string name = string.IsNullOrWhiteSpace(save.DisplayName)
                ? string.Format(slotName, save.SaveID + 1)
                : save.DisplayName;
            row.GetComponent<UISaveSlotRow>().Bind(save, name);
        });
    }

    public override void Close()
    {
        AudioManager.Instance.PlayOneShot("Audio/Button", UIManager.Instance);
        saveList.SetItems(0, null);
        saves = null;
        base.Close();
    }

    public override void OnCloseClick()
    {
        Close();
        UIManager.Instance.Show<UIMainMenuWindow>().FocusContinueButton();
    }

    public void SelectSave(SaveItem save)
    {
        Close();
        EventManager.EventTrigger(GameEventID_MainMenu.ContinueGame, save);
    }
}
