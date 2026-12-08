# MiniCrosshair · 轻量屏幕准星

[English](README.md) | **简体中文**

一个 **免安装、单文件、零依赖** 的 Windows 屏幕准星小工具：双击即用，无后台网络，
内存占用约 35 MB。用来给没有准星或准星不明显的游戏、瞄准练习加一个固定在屏幕上的准星。

[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0)
[![build](https://github.com/millim-dza/MiniCrosshair/actions/workflows/build.yml/badge.svg)](https://github.com/millim-dza/MiniCrosshair/actions/workflows/build.yml)
[![Platform](https://img.shields.io/badge/platform-Windows%207%20%7C%208%20%7C%2010%20%7C%2011-informational)](#系统要求)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.6%2B-512BD4)](#系统要求)
[![Latest release](https://img.shields.io/github/v/release/millim-dza/MiniCrosshair)](https://github.com/millim-dza/MiniCrosshair/releases)

![控制面板](screenshots/panel-crosshair.png)

---

## 功能特性

- **5 种准星样式**：十字、圆点、圆环、T 形、叉形。
- **完整自定义**：长度、粗细、中心间隙、点大小、黑色描边、不透明度（20%–100%）。
- **8 种预设颜色 + 任意颜色取色器**。
- **实时预览**，所有改动立即生效。
- **DPI 自适应界面**：在 125% / 150% / 200% 缩放下面板自动缩放，文字不会被裁切。
- **点击穿透 + 始终置顶**：鼠标点击会穿过准星落在游戏画面上，也不会抢走焦点。
- **多显示器支持**：可选择准星显示在哪块屏幕，并用 X/Y 偏移微调位置。
- **全局快捷键**：显隐、换色、换样式、大小、中心点、找回面板。
- **单实例**：重复双击只会唤起控制面板，不会叠加出第二个准星。
- **开机自动启动**（可选），可设置为启动时最小化到任务栏。
- **记住一切**：设置、面板位置、上次所在页面都会自动保存。
- **首次使用引导** 和完整的 **关于** 对话框。
- **中文 / 英文界面**（默认中文）。

![准星样式](screenshots/crosshair-styles.png)

---

## 下载与运行

1. 到 [Releases](https://github.com/millim-dza/MiniCrosshair/releases) 下载 `MiniCrosshair.exe`。
2. 放到任意位置（单文件绿色版），双击运行。
3. 屏幕中央出现准星，同时弹出控制面板；第一次运行会显示使用说明。
4. 可选：右键 exe →「发送到」→「桌面快捷方式」，方便以后双击启动。

> 程序没有数字签名，个别杀毒软件可能对未知 exe 提示风险；介意的话可以按下面的
> 方法自己从源码编译。

### 系统要求

- Windows 7 / 8 / 10 / 11（推荐 Windows 10 / 11）
- .NET Framework 4.6 或更高版本（Windows 10/11 已自带）

---

## 快捷键

所有快捷键都是全局的，可在「设置」页一键关闭。

| 快捷键 | 功能 |
| --- | --- |
| `Ctrl + Alt + X` | 显示 / 隐藏准星 |
| `Ctrl + Alt + Z` | 打开控制面板（从最小化恢复） |
| `Ctrl + Alt + C` | 切换准星颜色 |
| `Ctrl + Alt + S` | 切换准星样式 |
| `Ctrl + Alt + ↑ / ↓` | 准星放大 / 缩小 |
| `Ctrl + Alt + D` | 中心点开关 |
| `Ctrl + Alt + Q` | 直接退出程序 |

---

## 控制面板

### 「准星」页

选择样式、颜色（8 种预设或任意取色）、长度、粗细、中心间隙、点大小和不透明度；
开关中心点与黑色描边。上方的预览区会实时显示当前效果。

### 「位置」页

选择显示器，用 X / Y 偏移微调准星位置（游戏准星不在正中时很有用）。
准星是点击穿透的，不会影响瞄准或点击操作。

![位置设置](screenshots/panel-position.png)

### 「设置」页

启动时打开面板、开机自动启动、开机启动时最小化、启用全局快捷键，以及
「关于」「使用说明」入口。

![设置页](screenshots/panel-settings.png)

### 关闭面板

点 **X** 默认不会直接退出：会询问是「最小化」（准星继续运行）还是「退出程序」，
可以勾选「记住我的选择」。面板最小化后，可以用任务栏按钮、`Ctrl + Alt + Z`，
或再双击一次 exe（单实例）把它叫回来。

---

## 配置文件

- 设置文件：`%APPDATA%\MiniCrosshair\settings.ini`（UTF-8，自动保存）。
- 删除该文件即可恢复全部默认设置。
- 1.x 的旧配置会在第一次运行 2.0 时自动迁移。
- 开机自启只写入当前用户的注册表项：
  `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run` → `MiniCrosshair`。

---

## 从源码编译

不需要 Visual Studio，用 Windows 自带的 .NET Framework 编译器即可：

```bat
build.cmd
```

或者手动执行：

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ ^
  /codepage:65001 /win32icon:app.ico /win32manifest:app.manifest ^
  /out:MiniCrosshair.exe ^
  /r:System.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  Crosshair.cs
```

源码是单个 UTF-8 文件（`Crosshair.cs`，约 2000 行）。`app.manifest` 声明了系统 DPI
感知和 `asInvoker`（不需要管理员权限）。每次推送到 GitHub 时，CI 会用同一条命令编译
（见 `.github/workflows/build.yml`）。

### 文件结构

| 路径 | 说明 |
| --- | --- |
| `Crosshair.cs` | 全部源码（界面、准星绘制、配置、快捷键） |
| `app.manifest` | DPI 感知 / 系统兼容性清单 |
| `app.ico` | 程序图标（多尺寸） |
| `build.cmd` | 一键编译脚本 |
| `screenshots/` | README 用到的界面截图 |
| `.github/workflows/build.yml` | CI：编译 exe，打 tag 时自动发布到 Releases |

---

## 常见问题

**游戏里看不到准星？**
游戏必须是 **无边框窗口 / 窗口化全屏** 模式。独占全屏会绕过桌面合成器，
任何第三方覆盖层都无法显示。

**游戏以管理员身份运行，准星不见了？**
请也用管理员身份运行 MiniCrosshair，Windows 会隔离不同完整性级别的窗口。

**会被反作弊检测吗？**
本程序不读写游戏内存、不注入 DLL、不联网，只是一个始终置顶的透明小窗口。
但部分反作弊系统（如 Vanguard）对任何第三方覆盖层都从严处理，**竞技环境请先确认规则**。

**托盘里没有图标？**
Windows 默认会把新程序的托盘图标收进「隐藏的图标」：设置 → 个性化 → 任务栏 →
其他系统托盘图标。即使没有托盘图标，也能用任务栏按钮或 `Ctrl + Alt + Z` 找到面板。

**准星大小和面板里显示的不一样？**
准星尺寸按物理像素计算，面板会跟随系统 DPI 缩放；用 `Ctrl + Alt + ↑ / ↓`
或面板滑块调整即可。

---

## 免责声明

本项目与任何游戏或反作弊厂商无关，只是一个通用的桌面覆盖层工具。
**请自行遵守你所在游戏/平台的规则**，在竞技类多人游戏中使用覆盖层可能违反其服务条款。

## 参与贡献

欢迎提交 Issue 和 Pull Request。请保持项目零第三方依赖（只使用
`System.Windows.Forms` / `System.Drawing` / .NET Framework），保证 `Crosshair.cs`
能用系统自带编译器编译，并在 Windows 10/11 上测试你的改动。

1. Fork 本仓库。
2. 新建分支：`git switch -c feature/my-change`。
3. 用 `build.cmd` 编译并手动测试。
4. 提交 Pull Request 并说明改动内容。

## 许可证

本项目使用 **GNU General Public License v3.0**，详见 [LICENSE](LICENSE)。
Copyright (C) 2026 millim-dza and contributors。
