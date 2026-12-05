using JKFrame;
using UnityEngine;
using UnityEngine.UI;

namespace FSFrame.Tests.UI
{
    public class TestUIDemo : MonoBehaviour
    {
        public const string CachedKey = "TestUI.CachedA";
        public const string DialogKey = "TestUI.DialogB";
        public const string WindowPath = "TestUI/Window";
        private const int DefaultLayer = 1;

        [SerializeField] private GameObject frameworkPrefab;
        [SerializeField] private Text stateA;
        [SerializeField] private Text stateB;
        [SerializeField] private Text lastAction;
        [SerializeField] private Text toggleLabel;
        [SerializeField] private Button asyncButton;
        [SerializeField] private Button resetButton;

        private static Font demoFont;
        private GameObject ownedRoot;
        private bool registered;
        private bool loading;

        private void Start()
        {
            if (JKFrameRoot.RootTransform == null)
                ownedRoot = Instantiate(frameworkPrefab);

            ApplyFont(this);
            RegisterWindows();
            registered = true;
            Report("已注册 A 和 B。先打开 A，再点窗口里的计数按钮。");
        }

        internal static void ApplyFont(Component group)
        {
            if (demoFont == null)
                demoFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC", "Arial" }, 24);
            if (demoFont == null) return;
            foreach (Text label in group.GetComponentsInChildren<Text>(true))
                label.font = demoFont;
        }

        public void OpenA()
        {
            UISystem.Show(CachedKey);
            Report("Show(A) 已完成。比较每次打开时的实例 ID 和 OnShow 次数。");
        }

        public void CloseA()
        {
            Report(UISystem.TryClose(CachedKey) ? "A 已关闭。框架保留实例与点击计数。" : "A 当前没有打开。");
        }

        public void OpenBAsync()
        {
            if (loading) return;
            loading = true;
            asyncButton.interactable = resetButton.interactable = false;
            Report("正在等待 ShowAsync(B) 的回调…");
            UISystem.ShowAsync(DialogKey, window =>
            {
                if (this == null)
                {
                    // 共用的框架根节点可能在测试场景卸载后才完成加载。
                    window.CloseGeneralLogic();
                    Destroy(window.gameObject);
                    return;
                }
                loading = false;
                asyncButton.interactable = resetButton.interactable = true;
                Report($"ShowAsync(B) 回调已到达，实例 {window.GetInstanceID()}。试着点击 A。");
            });
        }

        public void CloseB()
        {
            if (loading) return;
            Report(UISystem.TryClose(DialogKey) ? "B 已关闭并销毁。下次打开会创建新实例。" : "B 当前没有打开。");
        }

        public void ToggleB()
        {
            if (!UISystem.TryGetWindow(DialogKey, out var window)) { Report("请先异步打开 B。"); return; }
            bool visible = !window.gameObject.activeSelf;
            window.gameObject.SetActive(visible);
            Report(visible ? "B 已恢复，OnShow 次数保持原值。" : "B 已隐藏，UIEnable 仍为 true。试着点击 A。");
        }

        public void RaiseA()
        {
            UISystem.Show(CachedKey);
            Report("Show(A) 将 A 放到当前层的最上方。现在点击 A，再试试 B。");
        }

        public void MoveA()
        {
            int next = UISystem.GetUIWindowData(CachedKey).layerNum == DefaultLayer ? 2 : DefaultLayer;
            UISystem.Show(CachedKey, next);
            Report($"A 已移到 Layout{next}。Hierarchy 中可查看两个层的 Mask。");
        }

        public void ResetDemo()
        {
            if (loading) return;
            RemoveWindows();
            RegisterWindows();
            Report("测试窗口已重置，可以重新开始。");
        }

        private static void RegisterWindows()
        {
            UISystem.AddUIWindowData(CachedKey, new UIWindowData(true, WindowPath, DefaultLayer));
            UISystem.AddUIWindowData(DialogKey, new UIWindowData(false, WindowPath, DefaultLayer));
        }

        private static void RemoveWindows()
        {
            foreach (string key in new[] { CachedKey, DialogKey })
            {
                UISystem.TryClose(key, true);
                UISystem.RemoveUIWindowData(key);
            }
        }

        private void Report(string action)
        {
            stateA.text = Describe(CachedKey);
            stateB.text = Describe(DialogKey);
            var dialog = UISystem.GetWindow(DialogKey);
            toggleLabel.text = dialog != null && !dialog.gameObject.activeSelf ? "恢复 B" : "隐藏 B";
            lastAction.text = action;
        }

        private static string Describe(string key)
        {
            var window = UISystem.GetWindow<TestUIWindow>(key);
            if (window == null) return "已注册  ·  无实例";
            string visible = window.gameObject.activeInHierarchy ? "激活" : "隐藏";
            return $"{visible}  ·  UIEnable = {window.UIEnable}  ·  ID {window.GetInstanceID()}";
        }

        private void OnDestroy()
        {
            if (registered && JKFrameRoot.RootTransform != null) RemoveWindows();
            if (ownedRoot != null) Destroy(ownedRoot);
        }
    }
}
