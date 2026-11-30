using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace FSFrame
{
    public class UIManager : ManagerBase<UIManager>
    {
        #region 内部类 Layer
        [Serializable]
        private class UILayer
        {
            public Transform root;
            public Image maskImage;
            private int count = 0;
            public void OnShow()
            {
                count += 1;
                Update();
            }

            public void OnClose()
            {
                count -= 1;
                Update();
            }

            private void Update()
            {
                maskImage.raycastTarget = count != 0;
                int posIndex = root.childCount - 2;
                maskImage.transform.SetSiblingIndex(posIndex < 0 ? 0 : posIndex);
            }
        }
        #endregion

        public Dictionary<Type, UIElement> UIElementDic { get { return GameRoot.Instance.Setting.UIElementDic; } }

        [SerializeField]
        private UILayer[] UILayers;

        [SerializeField]
        private UITips UITips;

        public void AddTips(string info)
        {
            UITips.AddTips(info);
        }
        
        public void AddTipsByLocalization(string tipsKey)
        {
            UITips.AddTips(LocalizationManager.Instance.GetLocalizationData<L_Text>(
                LocalizationConstant.UITips.WorkSpace, tipsKey).content);
        }


        /// <summary>
        /// 显示窗口
        /// </summary>
        /// <typeparam name="T">窗口类型</typeparam>
        /// <param name="layer">层级 -1等于不设置</param>
        public T Show<T>(int layer = -1) where T : UIWindowBase
        {
            return Show(typeof(T), layer) as T;
        }

        /// <summary>
        /// 显示窗口
        /// </summary>
        /// <param name="type">窗口类型</param>
        /// <param name="layer">层级 -1等于不设置</param>
        public UIWindowBase Show(Type type, int layer = -1)
        {
            if (UIElementDic.ContainsKey(type))
            {
                UIElement info = UIElementDic[type];
                int layerNum = layer == -1 ? info.layerNum : layer;

                // 实例化实例或者获取到实例，保证窗口实例存在
                if (info.objInstance != null)
                {
                    info.objInstance.gameObject.SetActive(true);
                    info.objInstance.transform.SetParent(UILayers[layerNum].root);
                    info.objInstance.transform.SetAsLastSibling();
                    info.objInstance.OnShow();
                }
                else
                {
                    UIWindowBase window = ResManager.InstantiateForPrefab(info.prefab, UILayers[layerNum].root).GetComponent<UIWindowBase>();
                    info.objInstance = window;
                    window.Init();
                    window.OnShow();
                }
                info.layerNum = layerNum;
                UILayers[layerNum].OnShow();
                return info.objInstance;
            }
            // 资源库中没有意味着不允许显示
            return null;
        }
        
        public void Close<T>()
        {
            Close(typeof(T));
        }

        public void Close(Type type)
        {
            if (UIElementDic.ContainsKey(type))
            {
                UIElement info = UIElementDic[type];
                if (info.objInstance == null) return;

                // 缓存则隐藏
                if (info.isCache)
                {
                    info.objInstance.transform.SetAsFirstSibling();
                    info.objInstance.gameObject.SetActive(false);
                }
                // 不缓存则销毁
                else
                {
                    Destroy(info.objInstance.gameObject);
                    info.objInstance = null;
                }
                UILayers[info.layerNum].OnClose();
            }
        }

        public void CloseAll()
        {
            // 处理缓存中所有状态的逻辑
            var enumerator = UIElementDic.GetEnumerator();
            while (enumerator.MoveNext())
            {
                enumerator.Current.Value.objInstance?.Close();
            }
        }
    }
}