using FSFrame;
using UnityEngine;
using UnityEngine.UI;

public class UISaveSlotRow : MonoBehaviour
{
    [SerializeField] private Text nameText;
    [SerializeField] private Text timeText;

    private SaveItem save;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Select);
    }

    public void Bind(SaveItem item, string displayName)
    {
        save = item;
        nameText.text = displayName;
        timeText.text = item.LastSaveTime.ToString("yyyy-MM-dd HH:mm");
    }

    private void Select()
    {
        GetComponentInParent<UISaveSelectWindow>().SelectSave(save);
    }
}
