using System;
using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FSFrame
{
    public partial class ResManager
    {
        // 获取实例 组件，如果需要缓存，会从对象池中获取
        public static T Load<T>(string path, Transform parent) where T : Component
        {
            if (CheckCacheDic(typeof(T))) return PoolManager.Instance.GetGameObject<T>(GetPrefab(path), parent);

            return InstantiateForPrefab(path, parent).GetComponent<T>();
        }

        public static GameObject GetPrefab(string path)
        {
            var prefab = Resources.Load<GameObject>(path);
            if (prefab != null) return prefab;

            throw new Exception("FS:预制体路径有误，没有找到预制体");
        }

        public static GameObject InstantiateForPrefab(string path, Transform parent)
        {
            return InstantiateForPrefab(GetPrefab(path), parent);
        }

        public static GameObject InstantiateForPrefab(GameObject prefab, Transform parent = null)
        {
            var go = GameObject.Instantiate(prefab, parent);
            // 默认实例化的名称会带有 clone
            go.name = prefab.name;
            return go;
        }

        // 异步加载游戏物体
        // 考虑对象池
        public static void LoadGameObjectAsync<T>(string path, Transform parent = null, Action<T> callback = null)
            where T : Object
        {
            if (CheckCacheDic(typeof(T)))
            {
                PoolManager.Instance.IsPoolHaveGameObjectThenOutGameObject(path, out var gameObj, parent);
                if (gameObj != null)
                    callback?.Invoke(gameObj.GetComponent<T>());
                else
                    MonoManager.Instance.StartCoroutine(DoLoadGameObjectAsync(path, parent, callback));
            }
            else
            {
                MonoManager.Instance.StartCoroutine(DoLoadGameObjectAsync(path, parent, callback));
            }
        }

        private static IEnumerator DoLoadGameObjectAsync<T>(string path, Transform parent = null, Action<T> callback = null)
            where T : Object
        {
            var request = Resources.LoadAsync<GameObject>(path);
            yield return request;
            var go = InstantiateForPrefab(request.asset as GameObject, parent);
            callback?.Invoke(go.GetComponent<T>());
        }
    }
}
