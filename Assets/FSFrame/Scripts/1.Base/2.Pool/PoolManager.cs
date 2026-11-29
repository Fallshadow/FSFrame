using UnityEngine;

namespace FSFrame
{
    public partial class PoolManager : ManagerBase<PoolManager>
    {
        public override void Init()
        {
            base.Init();
            Debug.Log("Pool Manager Init.");
        }


        public void ClearALL(bool clearGameObjPool = true, bool clearObjPool = true)
        {
            if (clearGameObjPool)
            {
                for (var i = 0; i < rootObj.transform.childCount; i++) Destroy(rootObj.transform.GetChild(0).gameObject);
                gameObjPoolDic.Clear();
            }

            if (clearObjPool) objPoolDic.Clear();
        }
    }
}
