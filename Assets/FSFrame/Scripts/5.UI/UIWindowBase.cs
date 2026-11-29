using System;
using UnityEngine;

namespace FSFrame
{
    // 窗口结果
    public enum WindowReslut
    {
        None,
        Yes,
        No
    }

    // 窗口基类
    public class UIWindowBase : MonoBehaviour
    {
        // 窗口类型
        public Type Type { get { return this.GetType(); } }

        public virtual void Init() { }

        public virtual void OnShow()
        {
            OnUpdateLanguage();
            RegisterEventListener();
        }

        public virtual void Close()
        {
            UIManager.Instance.Close(Type);
            CancelEventListener();
        }
        
        public virtual void OnCloseClick()
        {
            Close();
        }
        
        public virtual void OnYesClick()
        {
            Close();
        }

        protected virtual void RegisterEventListener()
        {
            EventManager.AddEventListener(GameEventID_UICommon.LocalizationUpdateLanguage, OnUpdateLanguage);
        }

        protected virtual void CancelEventListener()
        {
            EventManager.RemoveEventListener(GameEventID_UICommon.LocalizationUpdateLanguage, OnUpdateLanguage);
        }
        protected virtual void OnUpdateLanguage() { }
    }
}