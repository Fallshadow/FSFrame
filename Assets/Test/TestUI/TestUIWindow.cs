using JKFrame;
using UnityEngine;
using UnityEngine.UI;

namespace FSFrame.Tests.UI
{
    public class TestUIWindow : UI_WindowBase
    {
        [SerializeField] private Text title;
        [SerializeField] private Text lifecycle;
        [SerializeField] private Button countButton;
        [SerializeField] private Text buttonLabel;
        [SerializeField] private Image accent;

        public int InitCount { get; private set; }
        public int ShowCount { get; private set; }
        public int CloseCount { get; private set; }
        public int ClickCount { get; private set; }

        public override void Init()
        {
            InitCount++;
            TestUIDemo.ApplyFont(this);
            bool cached = name == TestUIDemo.CachedKey;
            title.text = cached ? "A  /  缓存窗口" : "B  /  临时窗口";
            accent.color = cached ? new Color32(21, 117, 103, 255) : new Color32(181, 85, 39, 255);
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = cached ? new Vector2(.60f, .60f) : new Vector2(.79f, .43f);
            rect.anchoredPosition = Vector2.zero;
        }

        protected override void RegisterEventListener() => countButton.onClick.AddListener(CountClick);
        protected override void UnRegisterEventListener() => countButton.onClick.RemoveListener(CountClick);

        public override void OnShow()
        {
            ShowCount++;
            lifecycle.text = $"实例 {GetInstanceID()}    ·    Layout{CurrentLayer}\nInit {InitCount}     OnShow {ShowCount}     OnClose {CloseCount}";
            UpdateButton();
        }

        public override void OnClose() => CloseCount++;

        private void CountClick()
        {
            ClickCount++;
            UpdateButton();
        }

        private void UpdateButton() => buttonLabel.text = $"点击计数   {ClickCount}";
    }
}
