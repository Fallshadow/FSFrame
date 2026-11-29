using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FSFrame
{
    public static partial class ResManager
    {
        // 需要缓存的类型（和对象池配合）
        private static readonly Dictionary<Type, bool> wantCacheDic;

        static ResManager()
        {
            wantCacheDic = GameRoot.Instance.Setting.CacheDic;
        }

        // 检查一个类型是否需要缓存
        private static bool CheckCacheDic(Type type)
        {
            return wantCacheDic.ContainsKey(type);
        }

        // 加载资源 比如 AudioClip
        public static T LoadAsset<T>(string path) where T : Object
        {
            return Resources.Load<T>(path);
        }


        // 一定是有回调使用的，不然帮你加载干嘛嘞
        // 异步加载资源 比如 AudioClip (也可以是预制体，但是这种方式不配套实例化)
        public static void LoadAssetAsync<T>(string path, Action<T> callback) where T : Object
        {
            MonoManager.Instance.StartCoroutine(DoLoadAssetAsync(path, callback));
        }

        private static IEnumerator DoLoadAssetAsync<T>(string path, Action<T> callback) where T : Object
        {
            var request = Resources.LoadAsync<T>(path);
            yield return request;
            callback?.Invoke(request.asset as T);
        }


        // 获取实例 Object，如果需要缓存，会从对象池中获取
        public static T Load<T>() where T : class, new()
        {
            if (CheckCacheDic(typeof(T))) return PoolManager.Instance.GetObject<T>();

            return new T();
        }
    }
}
