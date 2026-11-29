using UnityEditor;
using UnityEngine;

namespace FSFrame
{
    public class GameRoot : SingletonMono<GameRoot>
    {
        /// <summary>
        ///     框架设置
        /// </summary>
        [SerializeField] private GameSetting setting;

        public GameSetting Setting => setting;

        protected override void Awake()
        {
            // 多场景测试方便，但是需要做这个检测防止重复
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            base.Awake();
            DontDestroyOnLoad(gameObject);

            InitManager();
        }

        private void InitManager()
        {
            var managers = GetComponents<ManagerBase>();
            for (var i = 0; i < managers.Length; i++) managers[i].Init();
        }

#if UNITY_EDITOR

        [InitializeOnLoadMethod]
        public static void InitForEditor()
        {
            var gameRootGo = GameObject.Find("GameRoot");
            if (Instance == null && gameRootGo != null)
            {
                EventManager.Clear();
                Instance = gameRootGo.GetComponent<GameRoot>();
                Instance.InitManager();
                Instance.Setting.InitForEditor();
                // 测试挂载在 root 下的窗口
                UIWindowBase[] windows = Instance.transform.GetComponents<UIWindowBase>();
                foreach (var window in windows)
                {
                    window.OnShow();
                }
            }
        }

#endif
    }
}