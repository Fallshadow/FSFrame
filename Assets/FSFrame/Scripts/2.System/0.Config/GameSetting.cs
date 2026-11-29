using System;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;

namespace FSFrame
{
    // 框架层面的游戏设置，放在 gameroot
    // 对象池缓存设置、UI元素的设置
    [CreateAssetMenu(fileName = "GameSetting", menuName = "FSFrame/Config/GameSetting")]
    public class GameSetting : ConfigBase
    {
        [LabelText("对象池设置")] [DictionaryDrawerSettings(KeyLabel = "类型", ValueLabel = "皆可缓存")]
        public Dictionary<Type, bool> CacheDic = new();

        [LabelText("UI窗口设置")] [DictionaryDrawerSettings(KeyLabel = "类型", ValueLabel = "UI窗口数据")]
        public Dictionary<Type, UIElement> UIElementDic = new();

#if UNITY_EDITOR

        [Button(Name = "初始化游戏配置", ButtonHeight = 50)]
        [GUIColor(0, 1, 0)]
        public void InitForEditor()
        {
            PoolAttributeOnEditor();
            UIElementAttributeOnEditor();
        }

        // 将所有程序集下有 pool 特性的类型加入到 CacheDic 中
        private void PoolAttributeOnEditor()
        {
            CacheDic.Clear();
            // 获取所有程序集
            var asms = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var asm in asms)
            {
                // 遍历程序集下的每一个类型
                var types = asm.GetTypes();
                foreach (var type in types)
                {
                    var pool = type.GetCustomAttribute<PoolAttribute>();
                    if (pool != null) CacheDic.Add(type, true);
                }
            }
        }

        private void UIElementAttributeOnEditor()
        {
            UIElementDic.Clear();
            // 获取所有程序集
            var asms = AppDomain.CurrentDomain.GetAssemblies();
            var baseType = typeof(UIWindowBase);
            // 遍历程序集
            foreach (var assembly in asms)
            {
                // 遍历程序集下的每一个类型
                var types = assembly.GetTypes();
                foreach (var type in types)
                    if (baseType.IsAssignableFrom(type) && !type.IsAbstract)
                    {
                        var attribute = type.GetCustomAttribute<UIElementAttribute>();
                        if (attribute != null)
                            UIElementDic.Add(type, new UIElement
                            {
                                isCache = attribute.isCache,
                                prefab = Resources.Load<GameObject>(attribute.resPath),
                                layerNum = attribute.layerNum
                            });
                    }
            }
        }

#endif
    }
}