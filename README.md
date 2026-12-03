# Return of the Obra Dinn 自制 Mod 合集（《奥博拉丁的回归》）

本仓库收录了为独立推理游戏 **《奥博拉丁的回归》（Return of the Obra Dinn）** 制作的 2 款轻量级 [BepInEx 5](https://github.com/BepInEx/BepInEx/releases)（32 位 / x86）插件，均不修改游戏原始文件，可随时即装即卸。

---

## 📦 Mod 一览

| Mod 名称 | 推荐周目 | 核心功能 | 目录以及下载地址 |
| :--- | :--- | :--- | :--- |
| **字幕语种标注**<br>`ObraDinnSubtitleLanguageTag` | 一周目 / 全周目 | 在所有非英语语音的字幕翻译前自动标注括号语种（如 `（俄语）`、`（台湾话）`），使用游戏原生字体，降低非英语听力辨识门槛 | [`字幕语种标注_SubtitleLanguageTag`](./字幕语种标注_SubtitleLanguageTag)  & [下载地址](https://github.com/kenaziuuu/ObraDinn-SubtitleLanguageTag-and-QuickSkip/releases/tag/subtitle-tag-v1.0.0)|
| **快速跳过死亡场景**<br>`ObraDinnQuickSkip` | 二周目 / 成就党 | 首次观看死亡场景也可跳过黑屏音频；进入 3D 场景后立即解锁日志并开门/允许怀表寻尸，跳过强制等待与慢速写书动画 | [`快速跳过死亡场景_QuickSkip`](./快速跳过死亡场景_QuickSkip) &  [下载地址](https://github.com/kenaziuuu/ObraDinn-SubtitleLanguageTag-and-QuickSkip/releases/tag/quickskip-v1.0.0)|

---

## 📁 仓库结构

```text
.
├── README.md
├── 字幕语种标注_SubtitleLanguageTag/
│   ├── ObraDinnSubtitleLanguageTag.dll        # 已编译插件
│   ├── ObraDinnSubtitleLanguageTag_v1.0.0.zip # 发行压缩包（可直接用于 Releases）
│   ├── 使用说明.txt                            # 详细安装与配置说明
│   └── src/
│       ├── ObraDinnSubtitleLanguageTag.cs     # C# 源码
│       └── build.ps1                          # 本地编译脚本
└── 快速跳过死亡场景_QuickSkip/
    ├── ObraDinnQuickSkip.dll                  # 已编译插件
    ├── ObraDinnQuickSkip_v1.0.0.zip           # 发行压缩包（可直接用于 Releases）
    ├── 使用说明.txt                            # 详细安装与配置说明
    └── src/
        ├── ObraDinnQuickSkip.cs               # C# 源码
        └── build.ps1                          # 本地编译脚本
```

---

## ⚙️ 前置要求

- **游戏版本**：Steam 版 *Return of the Obra Dinn*（Windows 32-bit / Unity 2017.4）
- **前置框架**：[BepInEx 5.x **win_x86**](https://github.com/BepInEx/BepInEx/releases)（实测基于 `BepInEx 5.4.23.6 x86`）

> **⚠️ 注意**：《奥博拉丁的回归》是 **32 位（x86）** 游戏，请务必下载 `BepInEx_win_x86_5.x.x.x.zip`，不要下载 `x64` 版本。

---

## 🚀 安装与配置目录示例

### 1. 安装步骤

1. 先将 `BepInEx_win_x86` 解压到游戏根目录，并**运行一次游戏后关闭**（以生成 `BepInEx\plugins` 和 `BepInEx\config` 目录）。
2. 在本仓库的 **发布** 页面下载对应 Mod 的 `.zip` 压缩包，二选一即可安装：
   - **方式 A（推荐）**：解压压缩包，将其中的 `BepInEx` 文件夹直接复制到游戏根目录合并。
   - **方式 B**：直接将 `.dll` 文件复制到 `<游戏根目录>\BepInEx\plugins\`。
3. 重新启动游戏，Mod 会自动生效并在 `BepInEx\config\` 下生成对应的 `.cfg` 配置文件。

### 2. 完整配置目录示例

以 Steam 安装路径 `D:\Steam\steamapps\common\ObraDinn\` 为例（请替换为你的实际游戏目录），两个 Mod 与常见体验优化 Mod 共存后的目录结构如下：

```text
D:\Steam\steamapps\common\ObraDinn\
├── ObraDinn.exe
├── winhttp.dll
├── doorstop_config.ini
└── BepInEx\
    ├── LogOutput.log                               # 运行日志（可用于验证 Mod 是否加载成功）
    ├── plugins\
    │   ├── ObraDinnSubtitleLanguageTag.dll         # [自制] 字幕语种标注
    │   ├── ObraDinnQuickSkip.dll                   # [自制] 快速跳过死亡场景（建议二周目再装）
    │   ├── ObraDinnAntiMotionSickness.dll          # (可选) 其他防晕眩 Mod
    │   ├── ObraDinn.QolPatches.dll                 # (可选) 其他体验优化 Mod
    │   └── MemoryTeleport.dll                      # (可选) 其他场景传送 Mod
    └── config\
        ├── BepInEx.cfg
        ├── com.custom.obradinn.subtitlelanguagetag.cfg  # 首次运行后自动生成
        └── com.custom.obradinn.quickskip.cfg            # 首次运行后自动生成
```

---

## 🔍 Mod 详情介绍

### 1. 字幕语种标注（`ObraDinnSubtitleLanguageTag`）

- **设计目的**：游戏中有不少角色使用非英语母语对话，语种是推理身份的重要线索，但对不熟悉多国语言的玩家仅靠语音很难辨别。本 Mod 在不剧透角色身份的前提下，直接标出非英语台词的语种。
- **显示效果**：
  - 使用游戏原生字体渲染，风格与原版完全一致。
  - 同时作用于**回忆黑屏实时字幕**与**日志本对话记录**。
  - 双语字幕下，标注自动插在**中文翻译最前面**（外语原文保留在上方）。
- **覆盖范围**：全游戏共 29 句纯非英语对白 + 2 句夹杂外语词汇的英语对白（后者可在配置中关闭）：
  - `（俄语）`（3 句）
  - `（印地语）`（3 句）
  - `（台湾话）`（20 句）
  - `（瑞典语）`（2 句）
  - `（丹麦语）`（1 句）
  - `（意大利语词）` / `（德语词）`（共 2 句，可选）
- **兼容性**：
  - 兼容原版简/繁中文、英文版，以及民间中文精修补丁 [`ObraDinn-CN_Refined`](https://github.com/Yide-Zhang/ObraDinn-CN_Refined)（双语版与纯中文版均支持）。
  - 所有默认中文标注字符均已校验存在于原版及 `ObraDinn-CN_Refined` 精简字库中，不会出现缺字方块。
- **详细文档与配置说明**：见 [`字幕语种标注_SubtitleLanguageTag/使用说明.txt`](./字幕语种标注_SubtitleLanguageTag/使用说明.txt)。

---

### 2. 快速跳过死亡场景（`ObraDinnQuickSkip`）

- **适用场景**：**二周目速通、全成就补全**（一周目初体验不建议安装，以免错过演出与氛围）。
- **核心功能**：
  1. **任意次进入都能跳过黑屏音频**：解除原版「首次观看无法跳过」限制，首次进入回忆也会显示跳过提示；也可在配置中将 `AutoSkipDialog` 改为 `true` 实现免按键全自动跳过。
  2. **跳过首次强制等待与写日志动画**：进入 3D 死亡场景瞬间，按原版同等存档逻辑立即解锁日志页与章节并自动保存：
     - 若场景内有可追溯的下一个死者：怀表立刻可开启寻尸，无需干等 1 分钟。
     - 若没有下一个死者：出口大门直接打开（附带一声开门提示音），可随时进门回现实世界。
- **安全性说明**：
  - 通过调用游戏原版存档写入与区域进度更新逻辑实现，不会导致卡关或坏档。
  - 经验证，Steam 全成就解锁均不依赖等待计时器或翻书动画，可安心用于二周目刷成就。
- **详细文档与配置说明**：见 [`快速跳过死亡场景_QuickSkip/使用说明.txt`](./快速跳过死亡场景_QuickSkip/使用说明.txt)。

---

## ✅ 验证是否生效

启动游戏进入主界面（或触发一次回忆）后退出，打开 `<游戏根目录>\BepInEx\LogOutput.log`，看到类似以下日志即表示加载成功：

```text
[Info   :Subtitle Language Tag] Subtitle Language Tag 1.0.0 loaded!
[Info   :Subtitle Language Tag] Applied language tags to 31 subtitle lines (game lang='zh-s', zhTags=True).
[Info   :Quick Skip (2nd Playthrough)] Quick Skip (2nd Playthrough) 1.0.0 loaded!
[Info   :Quick Skip (2nd Playthrough)] Instant-unlocked moment '<moment_id>' (chainedCorpseHunt=False, doorOpened=True).
```

---

## 🛠️ 从源码编译（开发者可选）

两个 Mod 均仅依赖 Windows 自带的 `.NET Framework 3.5` 编译器（`C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe`）与游戏目录中的引用 DLL，无需安装 Visual Studio：

1. 打开对应 Mod 文件夹下的 `src\build.ps1`。
2. 将第 3 行的 `$gameDir` 修改为你的实际游戏目录（例如 `D:\Steam\steamapps\common\ObraDinn`）。
3. 在 PowerShell 中执行 `.\build.ps1`，即可在上一级目录重新生成对应的 `.dll`。

---

## 🗑️ 卸载方法

直接删除 `<游戏根目录>\BepInEx\plugins\` 下对应的 `.dll` 文件即可完全还原原版行为，不会对游戏本体或已有存档造成任何影响。
