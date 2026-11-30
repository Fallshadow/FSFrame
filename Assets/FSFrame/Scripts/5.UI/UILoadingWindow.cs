using UnityEngine;
using UnityEngine.UI;

namespace FSFrame
{
    [UIElement(true, "UI/UI_LoadingWindow", 4)]
    public class UILoadingWindow : UIWindowBase
    {
        [SerializeField]
        private Text progress_Text;
        [SerializeField]
        private Image fill_Image;
        public override void OnShow()
        {
            base.OnShow();
            UpdateProgress(0);
        }

        protected override void RegisterEventListener()
        {
            base.RegisterEventListener();
            EventManager.AddEventListener<float>(GameEventID_SceneChange.LoadingProgress, UpdateProgress);
            EventManager.AddEventListener(GameEventID_SceneChange.LoadingCompleted, OnLoadSceneSucceed);
        }

        protected override void CancelEventListener()
        {
            base.CancelEventListener();
            EventManager.RemoveEventListener<float>(GameEventID_SceneChange.LoadingProgress, UpdateProgress);
            EventManager.RemoveEventListener(GameEventID_SceneChange.LoadingCompleted, OnLoadSceneSucceed);
        }

        private void OnLoadSceneSucceed()
        {
            Close();
        }
        
        private void UpdateProgress(float progressValue)
        {
            Debug.Log((int)(progressValue * 100) + "%");
            progress_Text.text = (int)(progressValue * 100) + "%";
            fill_Image.fillAmount = (int)(progressValue * 100);
        }
    }
}