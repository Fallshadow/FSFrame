# TestUI · 用两扇窗口学会 JKFrame UI

在 Unity 的 Project 窗口打开 `Assets/Test/TestUI/TestUI.unity`，点击 **Play**，在 **Game** 视图操作。A 和 B 使用同一个 uGUI 预制体。A 设置了缓存，B 在关闭时销毁。下面从两扇窗口都关闭的状态开始，依次操作。

## 第一步　打开、关闭，再打开 A

点 **打开 A**，在窗口内点几次计数按钮，记住次数。点 **关闭 A**，再点 **打开 A**。实例 ID 应相同，点击次数保留，窗口上显示 `Init 1`、`OnShow 2`、`OnClose 1`。通过 `UISystem.Show(key)` 首次打开时，框架创建实例、调用一次 `Init()`，接着调用 `OnShow()`。缓存关闭会调用 `OnClose()` 并停用对象。打开 `TestUIWindow.cs` 可以看到，实例的标题和位置在 `Init()` 设置，每次显示的层号和次数在 `OnShow()` 更新。

## 第二步　异步打开 B，再比较关闭后的结果

保持 A 打开，点 **异步打开 B**。等面板提示回调到达，在 B 内点几次计数按钮。点 **关闭 B**，再点 **异步打开 B**。B 的计数应从零开始。`ShowAsync(key, callback)` 会把就绪的实例交给回调。调用 `Close(key)` 或 `TryClose(key)` 时，`UIWindowData.isCache` 决定是否保留实例。

判断“窗口是否打开”时分开看三个值。可以在 Play 模式的状态面板和 Hierarchy 中对照观察。

| 状态 | `GetWindow(key)` | `UIEnable` | `gameObject.activeInHierarchy` |
| --- | --- | --- | --- |
| 已显示的窗口 | 有实例 | `true` | `true` |
| 用 `SetActive(false)` 暂时隐藏的已打开窗口 | 同一实例 | `true` | `false` |
| A 经 `Close` 缓存 | 同一实例 | `false` | `false` |
| B 经 `Close` 销毁 | `null` | — | — |

## 第三步　验证直接显隐和遮罩

让 A 和 B 都在第 1 层，B 最后打开。试点两个窗口内的按钮，只有 B 的计数应增加。点 **隐藏 B**，再点 A 的按钮，此时 A 的计数应增加。恢复 B 后，点击应重新交给 B，B 原有的计数也应保留。

在 Hierarchy 中展开这两个窗口所在的层。直接隐藏 B 时，B 仍留在层级里。下一次 `UISystem.LateUpdate()` 会把该层的 `Mask` 放到 A 的前一个兄弟节点，使 A 能接收点击。恢复 B 后遮罩移回 B 下方。把这层的窗口全部关闭后，选中 `Mask` 的 Image，能看到 **Raycast Target** 关闭。派生窗口若重写 `OnEnable` 或 `OnDisable`，应调用对应的 `base` 方法以保留这条通知。

## 第四步　区分同层置顶和跨层显示

打开同层的 A，再打开 B。点 **A 置顶**，A 成为本层最后显示的窗口，点击应由 A 接收。对已打开的窗口再次 `Show` 会复用实例，也会再次调用 `OnShow()`。点 **A 换层**，在 Hierarchy 观察 A 移到第 2 层，B 留在第 1 层。展开两层能看到各自的遮罩。框架层号是从 0 开始的数组索引，`Show(key, layer)` 会更新窗口的 `CurrentLayer` 及注册数据中的 `layerNum`。后续省略层号时会沿用最近一次的值。

## 自己接入一扇窗口

1. 在预制体根节点挂一个继承 `UI_WindowBase` 的脚本。这里可直接查看 `Resources/TestUI/Window.prefab` 及其 `TestUIWindow` 组件。
2. 场景中的 `JKFrameRoot.Awake()` 会初始化 `UISystem`。在它完成后注册窗口。以下代码演示场景给 A 使用的键、资源路径和层号。

   ```csharp
   const string key = "TestUI.CachedA";
   var data = new JKFrame.UIWindowData(isCache: true, assetPath: "TestUI/Window", layerNum: 1);
   JKFrame.UISystem.AddUIWindowData(key, data);
   JKFrame.UISystem.Show(key);
   ```

3. `key` 标识一条窗口注册记录。当前工程的 PC 配置使用 Resources 加载，`assetPath` 从 `Resources/` 之后写起，并省略 `.prefab`。B 用键 `TestUI.DialogB` 注册同一个预制体，并指定 `isCache: false`。因此 A 和 B 各有自己的实例、层号和缓存策略。
4. 将需要随开关成对处理的事件订阅放在 `RegisterEventListener()` 和 `UnRegisterEventListener()` 中。暂时隐藏窗口会保留订阅。业务退出这一页时，调用 `UISystem.Close(key)`。若需要知道页面是否确实被关闭，可以取字符串重载 `UISystem.TryClose(key)` 的布尔返回值。

要跟一次完整的调用，可以先看按钮怎样打开 A，再看框架怎样保存实例，最后看显示和事件订阅的调用顺序。[TestUIDemo.cs](TestUIDemo.cs) → [UISystem.cs](../../JKFrame/Scripts/2.System/9.UI/UISystem.cs) → [UI_WindowBase.cs](../../JKFrame/Scripts/2.System/9.UI/UI_WindowBase.cs) → [TestUIWindow.cs](TestUIWindow.cs)

## 用自动化测试复查

退出 Play，打开 **Window → General → Test Runner**，选择 **PlayMode**，在测试树中选中 `FSFrame.Tests.UI.TestUIPlayModeTests`，点 **Run Selected**。可以展开测试类，单独重跑某一项。若看到失败，选中对应结果查看断言，回到上面的步骤复现，再检查同一帧的实例、激活状态和层级。涉及遮罩的结果要等 `LateUpdate` 刷新后读取。

| 用例 | 可以从中验证什么 |
| --- | --- |
| `CachedWindow_RegistersLazilyAndReusesInstance` | 注册时没有实例，首次显示时创建，缓存重开复用，强制关闭可销毁。 |
| `PrewarmedWindow_OnlyInitializesUntilFirstShow` | 缓存窗口用 `instantiateAtOnce: true` 注册时会提前创建、初始化并隐藏，首次打开才调用 `OnShow()`。 |
| `NonCachedWindow_AsyncShowThenCloseDestroysInstance` | 异步回调返回已显示的实例，关闭后仍有注册记录，重开会创建新实例。 |
| `DirectSetActive_TransfersMaskAndButtonInput` | 在 A 按钮的屏幕位置发射 uGUI 射线，验证隐藏 B 前后的命中对象，并向命中对象发送点击。 |
| `RepeatedShow_ReordersAndMovesAnActiveWindow` | 重复显示会置顶且一次点击只计数一次。窗口换层后，新旧两层分别更新遮罩。 |
| `PositionQuery_RecognizesButtonAndIgnoresMaskOnlyHit` | 用按钮中心和只命中 Mask 的位置对比 `CheckPositionOnUI` 的结果。 |
| `Tips_ShowTextThenReturnToPool` | 显示两条不同的提示。第一条淡出后回到 `PoolRoot`，第二条显示新文字。测试输出会记录两次显示是否复用了同一个对象。 |

每项都可以从断言看到框架应保证的行为。[TestUIPlayModeTests.cs](Tests/TestUIPlayModeTests.cs)

后两个用例也可以作为 API 示例。需要弹出短提示时，直接调用 `UISystem.AddTips("设置已保存")`，框架负责显示、淡出和回收。需要判断某个屏幕坐标是否命中 UI 时，调用 `UISystem.CheckPositionOnUI(screenPosition)`。它会遍历全部命中项，忽略名字为 `Mask` 的对象，因此只命中遮罩时返回 `false`。要知道遮罩后面的**具体按钮**能否收到点击，应像第三步一样检查最前面的命中对象及其点击处理器。

本次在 Unity 2022.3.62f3c1 的 PlayMode 中运行，上表 7 项全部通过。提示用例把“回收到池中”和“下次是否取回同一实例”作为两个观察点，后者的结果如下。

## 测试中发现的改进机会

**提示可以复用得更好。** 运行结果显示，第一条提示在约 3.5 秒后回到 `PoolRoot`，第二条提示用了另一个实例。`AddTips()` 用预制体名 `UITips` 取对象，回收时却使用实例名 `UITips(Clone)`。建议在创建时将实例命名为预制体名，或让取出、归还都显式使用同一键。优化后可把该用例记录的复用结果改为断言，让连续两次提示验证同一实例能正确更新文字。

**全关是否应包含临时隐藏的窗口？** 这是阅读源码时发现的行为。当前 `CloseAllWindow()` 只关闭层级中激活的窗口。以 B 为例，先正常打开，再直接隐藏，此时 B 的 `UIEnable` 仍为 `true`。调用 `CloseAllWindow()` 会跳过 B，窗口的订阅也随之保留。若项目希望“全部关闭”包含这类逻辑上仍打开的窗口，可用 `UIEnable` 选择待关闭实例，并加入“隐藏 B → 全关 → 检查 B 已销毁”的回归用例。示例里的 **重置** 按键按 A、B 的键分别清理，适合在各步之间重新开始。
