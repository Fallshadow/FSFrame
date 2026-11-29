using System.Collections.Generic;

namespace FSFrame
{
    public interface IStateMachineOwner
    {
    }

    // 状态机控制器
    [Pool]
    public class StateMachine
    {
        // 所有的状态 Key:状态枚举的值 Value:具体的状态
        private readonly Dictionary<int, StateBase> stateDic = new();

        // 当前生效中的状态
        private StateBase currStateObj;

        // 宿主
        private IStateMachineOwner owner;

        // 当前状态
        public int CurrStateType { get; private set; } = -1;

        // 初始化
        public void Init(IStateMachineOwner owner)
        {
            this.owner = owner;
        }

        // 切换状态
        public bool ChangeState<T>(int newStateType, bool reCurrstate = false) where T : StateBase, new()
        {
            // 状态一致，并且不需要刷新状态，则切换失败
            if (newStateType == CurrStateType && !reCurrstate) return false;

            // 退出当前状态
            if (currStateObj != null)
            {
                currStateObj.Exit();
                currStateObj.RemoveUpdate(currStateObj.Update);
                currStateObj.RemoveLateUpdate(currStateObj.LateUpdate);
                currStateObj.RemoveFixedUpdate(currStateObj.FixedUpdate);
            }

            // 进入新状态
            currStateObj = GetState<T>(newStateType);
            CurrStateType = newStateType;
            currStateObj.Enter();
            currStateObj.OnUpdate(currStateObj.Update);
            currStateObj.OnLateUpdate(currStateObj.LateUpdate);
            currStateObj.OnFixedUpdate(currStateObj.FixedUpdate);

            return true;
        }

        // 从对象池获取一个状态
        private StateBase GetState<T>(int stateType) where T : StateBase, new()
        {
            if (stateDic.ContainsKey(stateType)) return stateDic[stateType];

            StateBase state = ResManager.Load<T>();
            state.Init(owner, stateType, this);
            stateDic.Add(stateType, state);
            return state;
        }


        // 停止工作
        // 把所有状态都释放，但是StateMachine未来还可以工作
        public void Stop()
        {
            // 处理当前状态的额外逻辑
            currStateObj.Exit();
            currStateObj.RemoveUpdate(currStateObj.Update);
            currStateObj.RemoveLateUpdate(currStateObj.LateUpdate);
            currStateObj.RemoveFixedUpdate(currStateObj.FixedUpdate);
            CurrStateType = -1;
            currStateObj = null;
            // 处理缓存中所有状态的逻辑
            var enumerator = stateDic.GetEnumerator();
            while (enumerator.MoveNext()) enumerator.Current.Value.UnInit();
            stateDic.Clear();
        }

        // 销毁，宿主应该释放掉StateMachin的引用
        public void Destory()
        {
            // 处理所有状态
            Stop();
            // 放弃所有资源的引用
            owner = null;

            // 放进对象池
            this.FSObjectPushPool();
        }
    }
}
