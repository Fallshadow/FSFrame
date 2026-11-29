using UnityEngine;

namespace FSFrame
{
    public abstract class ManagerBase : MonoBehaviour
    {
        public virtual void Init()
        {
        }
    }

    public abstract class ManagerBase<T> : ManagerBase where T : ManagerBase<T>, new()
    {
        public static T Instance;

        public override void Init()
        {
            Instance = this as T;
        }
    }
}
