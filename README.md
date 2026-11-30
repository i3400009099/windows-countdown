# 倒计时 · Focus Timer

一个中文 Windows 桌面小工具，使用 C#、Windows Forms 和 .NET Framework 4.8。当前版本为 **2.0.0**。

## 功能

- 每次打开初始显示 **00:00:00**，设置时长后才能开始。
- 自定义小时、分钟和秒，提供 1、5、10、25 分钟预设。
- 开始、暂停、继续、重置；重置回本次设置的时长。
- 最后 10 秒数字变红，到时显示“计时结束”。
- 默认播放约 **10 秒提示音**，支持提前停止或静音。
- 提示音和应用图标内置于 EXE，可以单独复制程序使用。
- 时钟、秒表、窗口置顶和全屏；切换模式时倒计时继续。
- 浅色背景、圆角计时卡片、蓝紫色按钮和进度条。

## 运行与构建

运行环境：Windows 10 / 11，安装 .NET Framework 4.8。程序不需要管理员权限或联网。

1. 下载本仓库的 ZIP 并解压，或使用 Git 克隆：

   ```text
   git clone https://github.com/i3400009099/windows-countdown.git
   cd windows-countdown
   ```

2. 双击 `Build.cmd`，生成根目录的 `Countdown.exe`。
3. 双击 `Countdown.exe` 运行。只分发此 EXE 即可，`source` 文件夹用于后续修改。

Windows 命令行也可以执行：

```bat
Build.cmd /nopause
Verify.cmd /nopause
```

构建脚本使用系统目录中的 .NET Framework C# 编译器，无需安装 Python 或 Node。
若使用 Visual Studio，请安装“.NET 桌面开发”和 .NET Framework 4.8 开发工具，打开 `Countdown.csproj`。

## 使用方法

在下方设置时、分、秒，或选择预设，再点击“开始计时”。右上角可以设置置顶、提示音和全屏。

| 快捷键 | 功能 |
| --- | --- |
| 空格 | 开始 / 暂停 |
| R | 重置 |
| F11 | 进入 / 退出全屏 |
| Esc | 退出全屏 |

输入时间时，空格和 R 不抢占输入。计时不会在关闭程序后继续；电脑睡眠或关机期间无法响铃，恢复后会检查是否到时。请确保 Windows 音量已打开。

## 项目结构

```text
source/
  Countdown.cs       界面、计时核心、声音和入口
  CounterTests.cs    计时核心测试
  alarm.wav          提示音（编译时嵌入）
  app.ico            应用图标（编译时嵌入）
  app.manifest       DPI 感知及普通用户权限声明
Countdown.csproj     Visual Studio / MSBuild 应用项目
CounterTests.csproj  MSBuild 计时核心测试项目
Build.cmd            生成单文件 EXE
Verify.cmd           编译并运行核心测试
.github/workflows/   Windows 自动构建、测试和 EXE 工件
docs/               已确认需求和维护说明
```

## 测试与自动构建

`Verify.cmd` 测试初始化、时间递减、暂停冻结、继续、到时归零、零时长和重置，失败时返回非零退出码。

仓库包含 GitHub Actions 工作流：推送、Pull Request 或手动触发后，在 Windows 上构建并运行这些测试；成功后可在该次运行的 Artifacts 下载 EXE。工作流不会创建 Release。

当前已完成微软 C# 编译器编译、Windows GUI EXE 格式检查、嵌入资源检查及计时核心测试。**尚未进行 Windows 实机界面、全屏、DPI 和扬声器播放验收**；核心测试不代表完成了这些验收。

## 继续开发

先阅读 [已确认需求](docs/REQUIREMENTS.md) 和 [维护说明](docs/ARCHITECTURE.md)。修改后运行构建和测试，再在 Windows 上检查界面及实际提示音。提交源码与资源；构建产生的 EXE、临时目录和本地工具不纳入版本控制。
