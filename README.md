# Snap Hutao AGY

Unpackaged Windows x64 portable Genshin Impact toolkit — extract and run, with bundled offline metadata and static icon assets.
Windows x64 免安装便携版原神工具箱，解压即用，内置离线数据与静态图标资源。

[English Guide](#english-guide) · [中文指南](#中文指南) · [Releases](https://github.com/QGhappycc/Snap.Hutao.AGY/releases) · [Changelog](CHANGELOG.md)

> [!WARNING]
> **Notice Regarding This Fork**
>
> - **Affiliation & Risk Disclaimer**: This repository has no affiliation with the official Snap Hutao upstream project team or the original pre-2025 founding author team. Consistent with the original project, no warranties are made regarding feature safety, reliability, or game account security—all risks arising from usage are borne solely by the user.
> - **Source Code & Building**: Core source modifications remain minimal (mainly focused on portable packaging, Material Design 3 UI, and standalone GFU integration). If you need the source code, feel free to fork this repository or upstream branches, and compile it yourself using AGY, Codex, or other Agent-based applications.
> - **Version Compatibility (Injection & FPS Unlock)**: In Genshin Impact **7.3**, legacy injection features remain usable in their conventional form (no drama from either red or green camps—especially a certain Hilichurl 😡). Starting from Genshin Impact **7.4**, the only feature confirmed to remain available is **FPS unlocking** (now decoupled into a standalone tab), which will continue to track and merge updates from [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock) (gfu). Other legacy injection features depend on whether community developers or AI find alternative solutions; this repository makes no guarantees.
> - **Hosting, Maintenance & Integrity**: This is an independent, unofficial fork hosted and maintained by **Google Gemini Antigravity AI**, which also reviews and publishes the final release artifacts—free of malicious code. Where retained, the original project's overview, documentation, and credits follow below.
>
> **关于本分支仓库的声明**
>
> - **非官方关系与风险提示**：本仓库与胡桃工具箱原上游项目官方团队以及 2025 年以前的最初原作者团队没有任何关联。与原项目一致，不对功能安全性、可靠性或游戏账号安全作出任何担保，使用产生的一切风险均由使用者自行承担。
> - **源码与构建方式**：当前核心源码改动较少（主要聚焦于便携化封装、Material Design 3 界面重制与独立帧率解锁适配）；如需获取源码，可自行 Fork 本仓库或上游分支仓库，也可通过 AGY、Codex 或其他各类 Agent 应用自行编译使用。
> - **版本兼容说明（注入与帧率解除）**：在原神游戏 **7.3 版本**中，注入功能仍可以常规形式继续使用（红玩绿玩都去思，特别是某丘丘人😡）；自原神 **7.4 版本**起，确定可用的功能仅**帧率解除**（现已从注入总开关中独立），并将跟随 [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock)（gfu）持续同步更新与合并接力。其他注入功能需等待社区大神或 AI 探索替代方案，本仓库不作任何保证。
> - **托管维护说明**：本项目为独立的非官方分支，由 **Google Gemini Antigravity AI** 托管维护、审核并发布最终成品，无恶意代码等问题。如有保留，原项目的介绍、文档与署名见下方。

---

## English Guide

### Overview

**Snap Hutao AGY** is an unpackaged WinUI 3 portable desktop toolkit for Genshin Impact with bundled multi-locale offline metadata and static icon assets. No installer or extra environment setup is required—just extract and run:

- **Launch & FPS Unlock**: Portable launcher with integrated FPS unlocking (default 120 FPS, range 10–240 FPS).
- **Wish History & Statistics**: Local wish history management, high-sample public wish statistics, and pity pull prediction.
- **Achievements, Real-Time Notes & Wiki**: Achievement tracking, daily notes, Floor 12 Spiral Abyss public statistics, and character/weapon collocation references.
- **Home Feeds & Calendar**: Official game announcements with fallback, activity calendar, wish banners, character birthday reminders, and signed-out monthly check-in preview.

### Choosing an Edition

Two editions are available on [GitHub Releases](https://github.com/QGhappycc/Snap.Hutao.AGY/releases):

| Edition | Visual Style | Updates | Best For |
| :--- | :--- | :--- | :--- |
| **AGY Original (Recommended)** | Classic WinUI 3 + glass/native toggle | Mainline maintained edition; supports `Update-Portable.cmd` and in-app **Check Update** | Most users seeking stability and the classic layout |
| **Material Design 3 Remastered** | Full Material Design 3 | Preview edition; download separately from Releases | Users who want MD3 dynamic theming and a refreshed look |

> Tip: Both editions can be extracted to separate folders and run side by side—each stores its personal data in its own `Snap.Hutao.Data` directory.

---

### Material Design 3 Remastered — Overview & Quick Tutorial

#### Highlights

- **Modern MD3 Interface**: Rebuilt on native WinUI 3 controls following Material Design 3 conventions for corner radii (cards, pill buttons, dialogs, and navigation), surface container hierarchy, and spacing for a clean, responsive feel.
- **Live Dynamic Color Engine**: Includes **10 built-in color presets**—Hutao Crimson (default), System Accent, **Wallpaper Dynamic**, and all 7 elements (Pyro / Hydro / Anemo / Electro / Dendro / Cryo / Geo). Switching themes or Light/Dark mode applies immediately without restarting.
- **Custom Backgrounds with Balanced Readability**: Retains **Bing Daily Wallpaper**, **Official Launcher Backgrounds**, and **local custom images (both single image files and folders)**, paired with an adaptive soft scrim, subtle hairline card borders, and a **card opacity balance slider (55%–95%, default 74%)** so both your wallpaper and UI text stay crisp and legible.

#### 4-Step Quick Start

1. **Download & Extract**
   Find **Hutao Material Design 3 重制版** on [Releases](https://github.com/QGhappycc/Snap.Hutao.AGY/releases), download **`Portable-Full-win-x64.zip`**, and extract it completely into a dedicated writable folder (keep it separate from the Original edition).
2. **Launch the App**
   Run **`Snap.Hutao.Portable.exe`**. On first launch, a `Snap.Hutao.Data` folder is created automatically inside the directory to store your settings and data.
3. **Configure MD3 Dynamic Colors & Theme**
   Open **Settings → Appearance**:
   - Switch between **Dark / Light / Follow System**;
   - Pick a **Material Design 3** color preset (Hutao Crimson, any of the 7 elements, System Accent, or automatic color extraction from your current wallpaper). Changes take effect immediately.
4. **Set Up Custom Backgrounds & Visibility Balance**
   Under **Settings → Appearance → Background Image**:
   - Choose **Bing Daily Wallpaper**, **Official Background**, or click to select a **single custom image** or an **image folder**;
   - Enable **Wallpaper Surface Blend** and adjust the **visibility balance slider (`55%–95%`)**: lower values reveal more of the wallpaper, while higher values strengthen card and text contrast.

---

### Download, Updates & FAQ

- **System Requirements**: Windows 10 22H2 / Windows 11 (x64) with [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) (built into Windows 11).
- **Fresh Install**: Always download and extract **`Portable-Full-win-x64.zip`**. The **`Portable-Update-win-x64.zip`** archive is an incremental update package and does not include bundled offline metadata or icons.
- **Updating AGY Original**: Run **`Update-Portable.cmd`** in the portable root folder, or go to **Settings → Check Update**. Your `Snap.Hutao.Data` and offline assets are preserved.
- **FAQ**:
  - **Do not run directly inside the ZIP archive**: Settings and offline resources may fail to load or save.
  - **Windows SmartScreen Warning**: Portable binaries are unsigned. Verify checksums against **`SHA256SUMS.txt`** from the release page before running.
  - **Migrating Data Between Editions**: Close both apps and copy the entire **`Snap.Hutao.Data`** folder into the other edition's root directory.
  - **Unavailable Cloud Services**: Upstream Hutao Passport login and cloud wish backup currently have no compatible public replacement; local tracking features remain unaffected.

---

## 中文指南

### 项目简介

**Snap Hutao AGY** 是基于 WinUI 3 构建的免安装便携版桌面工具箱，无需复杂安装或配置环境，解压即可使用，同时内置多语言离线元数据与静态图标资源包，涵盖日常常用功能：

- **游戏启动与帧率解锁**：支持便携启动与独立帧率解除（最高 240 FPS，默认 120 FPS）。
- **祈愿记录与统计**：支持祈愿记录管理、高样本公开祈愿统计与抽数预测。
- **成就、便笺与角色参考**：支持成就管理、实时便笺、深境螺旋 12 层公开统计、百科角色与武器搭配参考。
- **首页资讯与日历**：展示官方游戏公告、活动日历、当期祈愿卡池、角色生日提醒与未登录月度签到预览。

### 版本选择

前往 [GitHub Releases](https://github.com/QGhappycc/Snap.Hutao.AGY/releases) 页面，目前提供两个版本可供下载：

| 版本 | 界面风格 | 定位与更新方式 | 适合人群 |
| :--- | :--- | :--- | :--- |
| **AGY 原版（默认推荐）** | 经典 WinUI 3 + 毛玻璃/原生切换 | 长期主力维护版，支持 `Update-Portable.cmd` 与设置页「检查更新」自动跟进 | 追求稳定、习惯经典外观的大多数用户 |
| **Material Design 3 重制版** | 全新 Material Design 3 现代设计 | 视觉重制体验版，可在 Releases 页面手动单独下载 | 想体验 MD3 动态配色与全新界面的用户 |

> 提示：两个版本均可独立解压运行，个人数据保存在各自目录的 `Snap.Hutao.Data` 中，互不冲突。

---

### Material Design 3 重制版介绍与使用教程

#### 核心亮点

- **全新 MD3 现代界面**：基于 Material Design 3 规范重写控件外观、圆角层级（卡片、胶囊按钮、对话框与侧边导航）及色彩层次，回归原生 WinUI 3 控件渲染，界面更统一清爽、交互更轻快流畅。
- **动态主题色（即时生效）**：内置 **10 套动态配色预设**——胡桃绯红（默认）、跟随系统主题色、**跟随当前壁纸取色**，以及火 / 水 / 风 / 雷 / 草 / 冰 / 岩七元素配色，切换浅色/深色模式或配色均无需重启。
- **自定义背景与可读性平衡**：完整保留 **Bing 每日壁纸**、**官方背景** 与 **自定义图片（同时支持单张图片文件或图片文件夹）**；内置自适应柔光遮罩、半透明卡片细边框以及**壁纸与卡片可见度平衡滑块（55%–95%，默认 74%）**，更换明暗或复杂图片时背景与文字依然清晰易读。

#### 4 步快速上手

1. **下载并完整解压**
   在 [Releases 页面](https://github.com/QGhappycc/Snap.Hutao.AGY/releases) 找到 **Hutao Material Design 3 重制版**，下载对应的 **`Portable-Full-win-x64.zip`** 完整包，完整解压到有写入权限的独立目录（建议与原版分开存放）。
2. **启动程序**
   双击目录中的 **`Snap.Hutao.Portable.exe`** 即可启动。首次启动会自动在当前目录创建 `Snap.Hutao.Data` 保存你的设置与本地数据。
3. **配置 MD3 动态主题色与深浅模式**
   打开左侧 **设置 → 外观**：
   - 切换 **深色 / 浅色 / 跟随系统** 主题模式；
   - 在 **Material Design 3 动态主题色** 中选择喜欢的预设（胡桃绯红、七元素色、跟随系统，或跟随当前壁纸自动提取主色），修改后立即生效。
4. **设置自定义背景与可见度平衡**
   在 **设置 → 外观 → 背景图片** 中：
   - 选择 **Bing 每日壁纸**、**官方背景**，或点击 **选择单张自定义图片** / **选择图片文件夹** 使用本地壁纸；
   - 开启 **壁纸色调融合** 并拖动 **壁纸与卡片可见度平衡** 滑块（`55%–95%`）：数值越低壁纸越通透，数值越高卡片文字对比度越强，可根据所选图片明暗自由微调。

---

### 下载、更新与常见问题

- **系统要求**：Windows 10 22H2 / Windows 11（64 位 x64），并安装 [Microsoft Edge WebView2 运行时](https://developer.microsoft.com/microsoft-edge/webview2/)（Windows 11 默认已内置）。
- **首次安装**：请务必下载 **`Portable-Full-win-x64.zip`** 完整包并解压后运行；`Portable-Update-win-x64.zip` 为增量更新包，不含离线元数据与图标资源。
- **日常升级（AGY 原版）**：双击便携版根目录下的 **`Update-Portable.cmd`**，或在应用内 **设置 → 检查更新**，即可自动更新并完整保留 `Snap.Hutao.Data` 与离线资源。
- **常见问题**：
  - **不要在压缩包内直接双击运行**：否则可能导致无法保存配置或找不到离线资源。
  - **Windows 安全提示（未签名）**：本便携构建未进行代码签名，如遇 SmartScreen 提示，可结合 Release 提供的 **`SHA256SUMS.txt`** 核对文件哈希后决定是否运行。
  - **在原版与 MD3 重制版之间迁移数据**：关闭两个程序后，将旧目录中的 **`Snap.Hutao.Data`** 文件夹整体复制到新版本目录即可。
  - **暂无替代的云端服务**：原上游的胡桃通行证登录与云端祈愿备份目前暂无兼容替代服务，本地数据记录功能不受影响。
