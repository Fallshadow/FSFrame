using System.Collections.Generic;
using UnityEngine;

namespace FSFrame
{
    public partial class PoolManager
    {
        [SerializeField] private GameObject rootObj;

        private readonly Dictionary<string, GameObjectPoolData> gameObjPoolDic = new();

        public T GetGameObject<T>(GameObject prefab, Transform parent = null) where T : Object
        {
            var gameObj = GetGameObject(prefab, parent);
            if (gameObj != null) return gameObj.GetComponent<T>();

            return null;
        }

        public GameObject GetGameObject(GameObject prefab, Transform parent = null)
        {
            var prefabName = prefab.name;
            GameObject gameObj = null;
            if (IsPoolHaveGameObject(prefabName))
            {
                gameObj = gameObjPoolDic[prefabName].GetObj(parent);
            }
            else
            {
                gameObj = Instantiate(prefab);
                gameObj.name = prefabName;
            }

            return gameObj;
        }

        public void PushGameObject(GameObject gameObj)
        {
            var gameObjName = gameObj.name;
            if (!gameObjPoolDic.TryGetValue(gameObjName, out var poolData))
            {
                poolData = new GameObjectPoolData(rootObj, gameObj);
                gameObjPoolDic.Add(gameObjName, poolData);
            }

            poolData.PushObj(gameObj);
        }

        public bool IsPoolHaveGameObject(GameObject prefab)
        {
            var prefabName = prefab.name;
            return IsPoolHaveGameObject(prefabName);
        }

        public bool IsPoolHaveGameObject(string prefabName)
        {
            return gameObjPoolDic.ContainsKey(prefabName) && gameObjPoolDic[prefabName].PoolQueue.Count > 0;
        }

        // 检查游戏物体缓存，如果成功，就直接加载物体，否则，不实例化直接返回 NULL（所以是以返回信息为主）
        public bool IsPoolHaveGameObjectThenOutGameObject(string path, out GameObject gameObj, Transform parent = null)
        {
            // 通过路径获取最终预制体名称 "UI/LoginWindow"
            var pathSplit = path.Split('/');
            var prefabName = pathSplit[pathSplit.Length - 1];
            gameObj = null;
            if (gameObjPoolDic.ContainsKey(prefabName) && gameObjPoolDic[prefabName].PoolQueue.Count > 0)
            {
                gameObj = gameObjPoolDic[prefabName].GetObj(parent);
                return true;
            }

            return false;
        }

        #region 删除

        public void ClearGameObject(string prefabName)
        {
            var gameObj = rootObj.transform.Find("prefabName").gameObject;
            if (gameObj != null)
            {
                Destroy(gameObj);
                gameObjPoolDic.Remove(prefabName);
            }
        }

        public void ClearGameObject(GameObject gameObj)
        {
            ClearGameObject(gameObj.name);
        }

        #endregion
    }
}
