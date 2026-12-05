#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using JKFrame;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using PointerSystem = UnityEngine.EventSystems.EventSystem;

namespace FSFrame.Tests.UI
{
    public class TestUIPlayModeTests
    {
        private const string ScenePath = "Assets/Test/TestUI/TestUI.unity";
        private const string A = TestUIDemo.CachedKey;
        private const string B = TestUIDemo.DialogKey;
        private Scene demoScene;

        [UnitySetUp]
        public IEnumerator LoadDemo()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Additive));
            demoScene = SceneManager.GetSceneByPath(ScenePath);
            yield return null; // 演示组件在 Start 中注册窗口。
        }

        [UnityTearDown]
        public IEnumerator UnloadDemo()
        {
            if (demoScene.IsValid() && demoScene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(demoScene);
            yield return null;
        }

        [Test]
        public void CachedWindow_RegistersLazilyAndReusesInstance()
        {
            Assert.That(UISystem.TryGetUIWindowData(A, out UIWindowData data), Is.True);
            Assert.That(data.isCache, Is.True);
            Assert.That(data.assetPath, Is.EqualTo(TestUIDemo.WindowPath));
            Assert.That(UISystem.TryGetWindow(A, out _), Is.False);

            var window = UISystem.Show<TestUIWindow>(A);
            Assert.That(window, Is.Not.Null);
            Assert.That(window.InitCount, Is.EqualTo(1));
            Assert.That(window.ShowCount, Is.EqualTo(1));
            Assert.That(window.UIEnable, Is.True);
            Assert.That(UISystem.TryGetWindow(A, out TestUIWindow found), Is.True);
            Assert.That(found, Is.SameAs(window));

            Assert.That(UISystem.TryClose(A), Is.True);
            Assert.That(UISystem.TryClose(A), Is.False);
            Assert.That(window.UIEnable, Is.False);
            Assert.That(window.gameObject.activeInHierarchy, Is.False);
            Assert.That(window.CloseCount, Is.EqualTo(1));
            Assert.That(UISystem.GetWindow(A), Is.SameAs(window));

            Assert.That(UISystem.Show(A), Is.SameAs(window));
            Assert.That(window.InitCount, Is.EqualTo(1));
            Assert.That(window.ShowCount, Is.EqualTo(2));
            Assert.That(window.gameObject.activeInHierarchy, Is.True);

            UISystem.Close(A, destroy: true);
            Assert.That(window == null, Is.True, "强制关闭后，缓存实例应被销毁。");
        }

        [Test]
        public void PrewarmedWindow_OnlyInitializesUntilFirstShow()
        {
            const string key = "TestUI.Tests.Prewarm";
            var data = new UIWindowData(true, TestUIDemo.WindowPath, 1);
            UISystem.AddUIWindowData(key, data, instantiateAtOnce: true);
            try
            {
                var window = UISystem.GetWindow<TestUIWindow>(key);
                Assert.That(window, Is.Not.Null);
                Assert.That(window.InitCount, Is.EqualTo(1));
                Assert.That(window.ShowCount, Is.Zero);
                Assert.That(window.gameObject.activeSelf, Is.False);
                Assert.That(UISystem.Show(key), Is.SameAs(window));
                Assert.That(window.ShowCount, Is.EqualTo(1));
                Assert.That(window.InitCount, Is.EqualTo(1));
            }
            finally
            {
                UISystem.TryClose(key, destroy: true);
                UISystem.RemoveUIWindowData(key);
            }
            Assert.That(UISystem.TryGetUIWindowData(key, out _), Is.False);
        }

        [UnityTest]
        public IEnumerator NonCachedWindow_AsyncShowThenCloseDestroysInstance()
        {
            Assert.That(UISystem.GetUIWindowData(B).isCache, Is.False);
            Assert.That(UISystem.TryGetWindow(B, out _), Is.False);
            UI_WindowBase result = null;
            bool callbackRan = false;
            UISystem.ShowAsync(B, window =>
            {
                result = window;
                callbackRan = true;
            });

            float deadline = Time.realtimeSinceStartup + 10f;
            while (!callbackRan && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(callbackRan, Is.True, "等待 ShowAsync 回调超时。");
            Assert.That(result, Is.InstanceOf<TestUIWindow>());
            Assert.That(UISystem.GetWindow(B), Is.SameAs(result));
            UISystem.Close(B);
            Assert.That(result == null, Is.True, "非缓存窗口关闭时应销毁 Unity 实例。");
            Assert.That(UISystem.TryGetWindow(B, out _), Is.False);
            Assert.That(UISystem.TryGetUIWindowData(B, out _), Is.True);
            var reopened = UISystem.Show<TestUIWindow>(B);
            Assert.That(reopened, Is.Not.SameAs(result));
            Assert.That(reopened.InitCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DirectSetActive_TransfersMaskAndButtonInput()
        {
            var cached = UISystem.Show<TestUIWindow>(A);
            var dialog = UISystem.Show<TestUIWindow>(B);
            var mask = MaskOf(cached);
            var button = cached.GetComponentInChildren<Button>();
            yield return null;

            AssertMaskBelow(mask, dialog);
            var hit = RaycastAt(button, out _);
            Assert.That(hit.transform.IsChildOf(cached.transform), Is.False,
                "B 在顶层时，A 的按钮位置应由遮罩或 B 接收。");

            dialog.gameObject.SetActive(false);
            yield return null;
            Assert.That(dialog.UIEnable, Is.True);
            Assert.That(dialog.CloseCount, Is.Zero);
            AssertMaskBelow(mask, cached);
            hit = RaycastAt(button, out PointerEventData pointer);
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit), Is.SameAs(button.gameObject));
            ExecuteEvents.ExecuteHierarchy(hit, pointer, ExecuteEvents.pointerClickHandler);
            Assert.That(cached.ClickCount, Is.EqualTo(1));

            cached.gameObject.SetActive(false);
            yield return null;
            Assert.That(mask.raycastTarget, Is.False);
            dialog.gameObject.SetActive(true);
            yield return null;
            AssertMaskBelow(mask, dialog);
            Assert.That(dialog.ShowCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator RepeatedShow_ReordersAndMovesAnActiveWindow()
        {
            var cached = UISystem.Show<TestUIWindow>(A);
            var dialog = UISystem.Show<TestUIWindow>(B);
            var oldMask = MaskOf(cached);
            yield return null;
            AssertMaskBelow(oldMask, dialog);

            Assert.That(UISystem.Show(A), Is.SameAs(cached));
            yield return null;
            AssertMaskBelow(oldMask, cached);
            var button = cached.GetComponentInChildren<Button>();
            var hit = RaycastAt(button, out PointerEventData pointer);
            ExecuteEvents.ExecuteHierarchy(hit, pointer, ExecuteEvents.pointerClickHandler);
            Assert.That(cached.ClickCount, Is.EqualTo(1), "重复 Show 不应重复绑定按钮监听。");

            UISystem.ShowAsync(A, layer: 2);
            yield return null;
            Assert.That(cached.CurrentLayer, Is.EqualTo(2));
            Assert.That(UISystem.GetUIWindowData(A).layerNum, Is.EqualTo(2));
            Assert.That(cached.transform.parent, Is.Not.SameAs(dialog.transform.parent));
            AssertMaskBelow(oldMask, dialog);
            AssertMaskBelow(MaskOf(cached), cached);
            hit = RaycastAt(button, out _);
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit), Is.SameAs(button.gameObject),
                "Layout2 的 A 应优先于 Layout1 的遮罩接收点击。");
        }

        [UnityTest]
        public IEnumerator PositionQuery_RecognizesButtonAndIgnoresMaskOnlyHit()
        {
            var window = UISystem.Show<TestUIWindow>(A);
            yield return null;
            var button = window.GetComponentInChildren<Button>();
            RaycastAt(button, out PointerEventData pointer);
            Assert.That(UISystem.CheckPositionOnUI(pointer.position), Is.True);

            // 右下角远离侧栏及窗口。先证明坐标确实命中 Mask，再检查框架会忽略它。
            pointer.position = new Vector2(Screen.width * 0.97f, Screen.height * 0.03f);
            var hits = new List<RaycastResult>();
            PointerSystem.current.RaycastAll(pointer, hits);
            Assert.That(hits, Is.Not.Empty);
            Assert.That(hits.TrueForAll(hit => hit.gameObject.name == "Mask"), Is.True);
            Assert.That(UISystem.CheckPositionOnUI(pointer.position), Is.False);
        }

        [UnityTest]
        public IEnumerator Tips_ShowTextThenReturnToPool()
        {
            UISystem.AddTips("第一条提示");
            var root = JKFrameRoot.RootTransform;
            var first = root.GetComponentInChildren<UITipsItem>();
            Assert.That(first, Is.Not.Null);
            Assert.That(first.GetComponentInChildren<Text>().text, Is.EqualTo("第一条提示"));
            Transform pool = root.Find("PoolRoot");
            float deadline = Time.realtimeSinceStartup + 15f;
            while (first.gameObject.activeSelf && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(first.gameObject.activeSelf, Is.False, "淡出结束后提示应回到对象池。");
            Assert.That(first.transform.IsChildOf(pool), Is.True);

            UISystem.AddTips("第二条提示");
            var second = root.GetComponentInChildren<UITipsItem>();
            Assert.That(second, Is.Not.Null);
            Assert.That(second.GetComponentInChildren<Text>().text, Is.EqualTo("第二条提示"));
            TestContext.WriteLine($"第二次 AddTips 复用首个实例：{first == second}；首个实例名称：{first.name}。");
        }

        private static Image MaskOf(UI_WindowBase window)
        {
            return window.transform.parent.Find("Mask").GetComponent<Image>();
        }

        private static void AssertMaskBelow(Image mask, UI_WindowBase top)
        {
            Assert.That(mask.raycastTarget, Is.True);
            Assert.That(mask.transform.GetSiblingIndex(), Is.EqualTo(top.transform.GetSiblingIndex() - 1));
        }

        private static GameObject RaycastAt(Button button, out PointerEventData pointer)
        {
            Canvas.ForceUpdateCanvases();
            var rect = (RectTransform)button.transform;
            var eventSystem = PointerSystem.current;
            Assert.That(eventSystem, Is.Not.Null);
            pointer = new PointerEventData(eventSystem)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center)),
                button = PointerEventData.InputButton.Left
            };
            var hits = new List<RaycastResult>();
            eventSystem.RaycastAll(pointer, hits);
            Assert.That(hits, Is.Not.Empty, "按钮中心应命中 uGUI。");
            return hits[0].gameObject;
        }
    }
}
#endif
