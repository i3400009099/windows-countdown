# 维护说明

## 技术选择

C# + Windows Forms，目标 .NET Framework 4.8，Windows GUI 程序，AnyCPU。界面通过 GDI+ 绘制圆角卡片和按钮；不使用 WebView 或第三方 UI 框架。

## 代码位置

所有实现目前集中在 `source/Countdown.cs`，便于保留现有可运行版本：

- `Counter`：使用 `Stopwatch` 计算剩余时长，暂停时保存剩余值，防止 UI 定时器延迟导致逐秒累积误差。
- `Theme`：背景、强调色和文字颜色，以及圆角路径。
- `SoftButton`：圆角按钮、悬停、禁用和焦点状态。
- `Readout`：大号数字、单位、状态文字和进度条。
- `MainWindow`：输入、模式切换、快捷键、全屏、置顶及到时提示音。
- `Program`：STA 线程和 Windows Forms 入口。

窗口定时器每 50 毫秒刷新显示；剩余时间取自 `Stopwatch`，不靠每次 Tick 减去固定值。到时后加载内嵌 WAV，`SoundPlayer.PlayLooping()` 播放，另一个 10 秒定时器负责停止。

## 构建资源

- 声音资源的逻辑名必须是 `CountdownTool.alarm.wav`，与 `GetManifestResourceStream` 完全一致。
- `app.ico`、`app.manifest` 和 WAV 在编译时嵌入 EXE。
- 应用项目只编译 `Countdown.cs`；测试项目额外编译 `CounterTests.cs`，入口指定为 `CounterTests`。
- 版本号当前在 `Countdown.cs` 的程序集属性中维护。

## 修改建议

- 首先保留用户已确认的初始零时长、内置声音和单 EXE 行为。
- 调整主题可从 `Theme`、`Readout.OnPaint`、`SoftButton.OnPaint` 和主窗口布局入手。
- 若拆分文件，同步维护 `.csproj` 及两个 `.cmd` 的编译文件列表。
- 若换用较新的 C# 语法，需要同步更新编译方式；当前脚本兼容系统自带的传统 C# 编译器。
- 不要把 UI 刷新频率当作计时精度；测试计时逻辑时保留合理的调度余量。

## 已知限制

Windows 界面和音频播放尚未完成人工验收。`CounterTests` 只覆盖计时核心，不覆盖窗口布局、DPI、声音设备或睡眠恢复。关闭窗口后计时结束，不保存状态。
