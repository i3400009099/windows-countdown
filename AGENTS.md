# 项目维护约定

- 默认中文沟通；这是 Windows Forms / .NET Framework 4.8 桌面工具。
- 保持每次打开初始 `00:00:00`，不可默认填入其他时长。
- 到时提示音默认开启、内嵌资源；最终 EXE 应能单独复制使用。
- 先读 README.md 和 docs/REQUIREMENTS.md，再修改行为。
- 不添加未经请求的联网、数据采集、管理员权限或开机启动。
- 维持 Windows 自带编译器兼容的 C# 语法；添加源码文件时更新项目和构建脚本。
- 修改后运行 `Build.cmd /nopause` 和 `Verify.cmd /nopause`；如不能在 Windows 上运行，明确标注未验证部分。
- 不提交生成的 EXE、bin/、obj/、SDK、缓存、凭据或机器上的绝对路径。
