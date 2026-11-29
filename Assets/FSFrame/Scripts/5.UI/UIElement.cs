using Sirenix.OdinInspector;
using UnityEngine;
namespace FSFrame
{
    /// <summary>
    /// UI元素
    /// </summary>
    public class UIElement
    {
        [LabelText("是否需要缓存")]
        public bool isCache;
        [LabelText("预制体")]
        public GameObject prefab;
        [LabelText("UI层级")]
        public int layerNum;
        [HideInInspector]
        public UIWindowBase objInstance;
    }
}