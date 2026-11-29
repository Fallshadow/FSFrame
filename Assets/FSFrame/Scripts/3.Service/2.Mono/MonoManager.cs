using System;

namespace FSFrame
{
    public class MonoManager : ManagerBase<MonoManager>
    {
        private Action fixedUpdateEvent;
        private Action lateUpdateEvent;
        private Action updateEvent;

        private void Update()
        {
            updateEvent?.Invoke();
        }

        private void FixedUpdate()
        {
            fixedUpdateEvent?.Invoke();
        }

        private void LateUpdate()
        {
            lateUpdateEvent?.Invoke();
        }

        public void AddUpdateListener(Action action)
        {
            updateEvent += action;
        }

        public void RemoveUpdateListener(Action action)
        {
            updateEvent -= action;
        }

        public void AddLateUpdateListener(Action action)
        {
            lateUpdateEvent += action;
        }

        public void RemoveLateUpdateListener(Action action)
        {
            lateUpdateEvent -= action;
        }

        public void AddFixedUpdateListener(Action action)
        {
            fixedUpdateEvent += action;
        }

        public void RemoveFixedUpdateListener(Action action)
        {
            fixedUpdateEvent -= action;
        }
    }
}
