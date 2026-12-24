<h1 align="center">Auto Level Picker</h1>

<p align="center"><strong>为《冰与火之舞》关卡编辑器准备的快捷键与自动上锁模组。</strong></p>

<p align="center">在编辑器里按一个键打开关卡选择，从主菜单按一个键进入编辑器，成功打开谱面后自动锁住路径编辑。</p>

<p align="center">
  <img alt="C# / .NET Framework 4.8" src="https://img.shields.io/badge/C%23-.NET%20Framework%204.8-512BD4?style=flat-square">
  <img alt="UnityModManager 0.33.0.0" src="https://img.shields.io/badge/UnityModManager-0.33.0.0-2ea44f?style=flat-square">
  <a href="https://github.com/opdexp/adofai-auto-level-picker/releases/tag/v1.2.0"><img alt="version 1.2.0" src="https://img.shields.io/badge/version-1.2.0-0969da?style=flat-square"></a>
  <img alt="platform Windows" src="https://img.shields.io/badge/platform-Windows-0078d4?style=flat-square">
</p>

<p align="center"><a href="https://github.com/opdexp/adofai-auto-level-picker/releases/download/v1.2.0/AutoLevelPicker-1.2.0.zip"><strong>下载 AutoLevelPicker v1.2.0 安装包</strong></a></p>

> 适用于 Windows 平台上的 *A Dance of Fire and Ice*（ADOFAI），通过 [UnityModManager](https://www.nexusmods.com/site/mods/21)（UMM）加载。当前版本基于游戏当前的 Unity 6000.3.101 构建、UMM 0.33.0.0。

> 本 README 由 AI 根据项目内容与开发过程生成，可能存在疏漏，请以实际代码和运行结果为准。

## 快速导航

[功能特性](#功能特性) · [界面预览](#界面预览) · [安装](#安装) · [使用](#使用) · [设置](#设置) · [工作原理](#工作原理) · [构建](#构建) · [项目结构](#项目结构) · [已知限制](#已知限制)

## 功能特性

| 功能 | 说明 |
| --- | --- |
| 编辑器内打开关卡选择 | 在关卡编辑器编辑状态按触发键（默认 **F1**），等同于游戏原生 `Ctrl+O`，打开「打开关卡」文件选择框。 |
| 从菜单直达编辑器 | 在主菜单（星球选择）或 Custom Levels 界面按 **F1**，直接进入关卡编辑器，并自动弹出关卡选择。 |
| 启动画面快捷进入 | 在启动画面按 **F1**，跳过启动画面，等主菜单出现后自动进入编辑器并弹出关卡选择。 |
| 打开谱面自动上锁 | 每次成功打开谱面文件后，自动打开编辑器顶部中间的路径锁（红锁），避免误编辑。 |
| 可改键 | 在 UMM 设置页中点击 **Trigger key** 重新绑定按键，默认 **F1**。 |
| 自动上锁开关 | UMM 设置页中的 **Auto-lock opened charts**，默认开启。 |
| 静默运行 | 没有屏幕提示；只在 UMM 日志中输出加载信息和错误。 |

## 界面预览

<p align="center">
  <img src="docs/screenshots/editor.png" alt="开发测试时的空白关卡编辑器界面" width="100%">
</p>

<p align="center"><sub>开发测试时的空白关卡编辑器界面；实际界面以当前游戏版本为准。</sub></p>

## 安装

推荐直接从 [GitHub Releases](https://github.com/opdexp/adofai-auto-level-picker/releases/tag/v1.2.0) 下载预构建的 **`AutoLevelPicker-1.2.0.zip`**。仓库同时提供完整源码，不包含游戏本体或游戏程序集；也可以按下文[构建](#构建)自行编译。

1. 退出游戏。
2. 确认游戏已安装 **UnityModManager 0.33.0.0**。
3. 将 `AutoLevelPicker-1.2.0.zip` 中的 `AutoLevelPicker` 文件夹整体解压到游戏目录的 `Mods` 下，使目录结构为：

   ```text
   <游戏安装目录>\Mods\AutoLevelPicker\
   ├─ AutoLevelPicker.dll
   ├─ Info.json
   └─ README.md
   ```

   如果使用 `build.ps1` 自行构建，也可以直接使用它生成的 `dist\AutoLevelPicker` 文件夹（或 `dist\AutoLevelPicker-1.2.0.zip`）。
4. 启动游戏，打开 UMM 窗口，确认 **Auto Level Picker** 显示版本 `1.2.0` 且处于启用（Active）状态。

## 使用

### 快捷键（默认 F1）

| 当前所在界面 | 按 F1 的效果 |
| --- | --- |
| 关卡编辑器（编辑状态） | 等同于 `Ctrl+O`：打开关卡选择 / 谱面文件对话框。 |
| 主菜单（星球选择） | 进入关卡编辑器；编辑器就绪后自动弹出「打开关卡」选择框。 |
| Custom Levels 界面 | 进入关卡编辑器并自动弹出「打开关卡」选择框。 |
| 启动画面 | 跳过启动画面；等主菜单出现后自动进入编辑器并弹出选择框。 |
| 正常游玩中 / Intro / Taro / Vega 等界面 | 不触发。 |

- 没有二次确认；主菜单有暂停菜单或弹窗时也会进入编辑器。
- 编辑器内以下情况不触发（与原生 `Ctrl+O` 的拦截条件一致）：试玩或试玩暂停、光标在文本输入框中、编辑器弹窗/偏好设置/粒子编辑器打开、UMM 窗口（包括改键窗口）打开。
- 按着 Ctrl / Shift / Alt 时不触发，避免和游戏原生组合键冲突。
- 启动画面本身有自动转场：在启动画面按 F1 会等它转到主菜单后再进入编辑器，因此可能先看到一瞬主菜单。

### 打开谱面自动上锁

- 每次**成功打开谱面文件**后（「打开」对话框、Open Recent、从 URL/zip 打开、模组 F1 流程），自动调用编辑器的路径锁：
  - 顶部中间的挂锁变红；
  - 底部路径按钮隐藏，避免误点。
- **新建空白关卡**不会自动上锁；**加载失败**不会上锁。
- 你手动点开锁后会保持解锁，直到下一次成功打开谱面再自动上锁。
- 如果当前已经上锁，再点「新建关卡（New）」仍保持上锁；需要编辑时手动点一下开锁即可。
- 可在 UMM 设置中关闭 **Auto-lock opened charts**；默认开启。

## 设置

打开 UMM 窗口（快捷键以你的 UMM 设置为准）→ `Mods` → `Auto Level Picker`：

| 设置项 | 默认值 | 说明 |
| --- | --- | --- |
| `Trigger key` | `F1` | 触发快捷键；点击按钮后依次 `Assign` → 按新键 → `Save`。 |
| `Auto-lock opened charts` | 开启 | 成功打开谱面后自动打开路径锁。关闭后不再自动上锁，已存在的锁状态不受影响。 |

设置保存在 `Mods\AutoLevelPicker\Settings.xml`。

**改键建议**：避免使用编辑器已占用的键，例如 `F5`（五边形）、`F7`（七边形）、空格、`P`、字母键、方向键等；`F1`、`F2`、`F3`、`F4`、`F6`、`F8`、`F9`、`F11` 一般安全。`F12` 是 Steam 截图键。

**模组冲突提示**：如果启用了 `LevelLibrary`，它的默认热键也是 `F1`（见 `Mods\LevelLibrary\hotkey.txt`），请把本模组改成其他按键。`AdofaiTweaks` 的编辑器增强目前没有占用 F1。

## 工作原理

模组不修改游戏文件，也不发送模拟按键。它只调用游戏自身已有的方法：

| 行为 | 调用 |
| --- | --- |
| 编辑器内打开关卡选择 | `editor.DeselectAnyUIGameObject()` + `editor.OpenLevel()`，与 `OpenLevelEditorAction`（`Ctrl+O`）一致。 |
| 主菜单 / Custom Levels 进入编辑器 | `ADOBase.controller.PortalTravelAction(Portal.EditorScene)`，与游戏内隐藏快捷键 `Ctrl+Shift+E` 一致。 |
| 启动画面进入编辑器 | 等启动画面自己转到主菜单后，再执行上面的 `PortalTravelAction`。 |
| 进入编辑器后自动弹出关卡选择 | 等待编辑器就绪 0.5 秒后调用 `editor.OpenLevel()`；若仍有输入框/面板/弹窗则继续等待，最多 15 秒。 |
| 打开谱面后自动上锁 | 使用 Harmony postfix 监听 `scnGame.LoadLevel` 的返回值；成功时调用 `editor.LockPathEditing(true)`。新建关卡不经过 `LoadLevel`，因此不会被误锁。 |

游戏内的按键拦截条件（试玩、输入框、编辑器面板、UMM 窗口等）由模组复刻；不修改游戏原生快捷键。

## 构建

### 环境

- Windows
- [.NET SDK](https://dotnet.microsoft.com/download)（开发时使用 10.0.400，项目目标框架为 `net48`）
- 已安装 *A Dance of Fire and Ice*（当前版本，Unity 6000.3.101）和 UnityModManager 0.33.0.0
- Git（可选，用于获取源码）

### 构建命令

在仓库根目录执行：

```powershell
dotnet build -c Release -p:GameDir="<你的游戏安装目录>"
```

或使用附带脚本：

```powershell
.\build.ps1 -GameDir "<你的游戏安装目录>"
```

构建产物：

- `bin\Release\AutoLevelPicker.dll`：模组本体
- 运行 `build.ps1` 时还会生成 `dist\AutoLevelPicker\` 文件夹和 `dist\AutoLevelPicker-1.2.0.zip`

> 项目文件引用游戏目录下的 `Assembly-CSharp.dll`、Unity 引擎模块、`RDTools.dll`，以及 UMM 目录下的 `UnityModManager.dll` 和 `0Harmony.dll`。这些文件来自你的游戏/UMM 安装，不包含在本仓库中。若要适配其他游戏版本，修改 `-p:GameDir` 即可重新编译。

## 项目结构

```text
AutoLevelPicker/
├─ AutoLevelPicker.csproj      C# 项目，目标 net48，引用游戏与 UMM 程序集
├─ Main.cs                     UMM 入口、设置加载、Harmony 初始化
├─ PluginSettings.cs           Trigger key 与 Auto-lock opened charts 设置
├─ AutoLevelPickerBehaviour.cs F1 触发、菜单进编辑器、自动弹出关卡选择
├─ AutoLockPatches.cs          Harmony postfix：成功 LoadLevel 后上锁
├─ Info.json                   UMM 模组元数据（Id、版本、入口）
├─ build.ps1                   一键构建并打包 dist
├─ README.md                   本说明
└─ docs/
   └─ screenshots/
      └─ editor.png            开发测试时的编辑器截图
```

`bin/`、`obj/`、`dist/`、`Settings.xml`、UMM 的 `*.cache` 等均为本地构建/运行产物，已写入 `.gitignore`，不纳入 Git 历史。正式安装包 `dist\AutoLevelPicker-1.2.0.zip` 作为本仓库 GitHub Release 的附件分发。

## 已知限制

- 仅适用于 **Windows + UnityModManager 0.33.0.0 + 当前游戏版本**；游戏更新后如果 `scnEditor.OpenLevel`、`scnGame.LoadLevel` 等内部方法签名变化，可能需要重新编译或调整补丁。
- 仅在关卡编辑器编辑状态和指定的菜单界面生效；正常游玩、编辑器试玩及其他菜单不触发。
- 打开 UMM 窗口（包括改键窗口）时 F1 被屏蔽，不会触发游戏内动作。
- 在启动画面按 F1 时，由于启动画面自身的转场，可能短暂看到主菜单。
- 自动上锁依赖 Harmony postfix 监听 `scnGame.LoadLevel`；若其他模组也修改同一方法，可能产生兼容性问题，出问题时先查看 UMM 日志。
- 本仓库未附带开源许可证；如需分发或二次修改，请自行确认许可安排。

## 开发与验证

- 在 UMM 0.33.0.0、当前游戏版本下完成实机加载验证，UMM 日志显示 `AutoLevelPicker` 为 `Active`。
- 已实测：主菜单按 F1 进入关卡编辑器并自动弹出「打开关卡」；编辑器内按 F1 再次打开关卡选择。
- v1.2.0 的「成功打开谱面后自动上锁」已在游戏内测试通过。
- 截图来自开发测试过程，实际界面以当前游戏版本为准。
