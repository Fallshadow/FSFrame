using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FSFrame
{
    public abstract class LogicManagerBase<T> : SingletonMono<T> where T : LogicManagerBase<T>
    {
        protected abstract void RegisterEventListener();
        protected abstract void CancelEventListener();
        
        protected virtual void OnEnable()
        {
            RegisterEventListener();
        }

        protected virtual void OnDisable()
        {
            CancelEventListener();
        }
    }
}