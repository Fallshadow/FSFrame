using UnityEngine;
using UnityEngine.UI;

namespace FSFrame
{
    [DisallowMultipleComponent, RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string workSpace;
        [SerializeField] private string key;

        private Text label;

        private void OnEnable()
        {
            label = GetComponent<Text>();
            EventManager.AddEventListener(GameEventID_UICommon.LocalizationUpdateLanguage, Refresh);
            if (LocalizationManager.Instance != null) Refresh();
        }

        private void OnDisable()
        {
            EventManager.RemoveEventListener(GameEventID_UICommon.LocalizationUpdateLanguage, Refresh);
        }

        private void Refresh()
        {
            label.Localization(workSpace, key);
        }
    }
}
