# Snap Hutao AGY 0.1.7.261230 Portable Guide | 便携版使用说明

---

## English

### Overview

- **Fork Repository**: [`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **Runtime Version**: `0.1.7.261230` (Windows x64 Native AOT unpackaged portable build — Primary WinUI 3 `Latest` Edition)
- **Dual-Track Versioning Policy**:
  - **AGY Original (WinUI 3 Primary / `Latest`)**: `0.1.x.YYMMDD` (this release: `0.1.7.261230`)
  - **Material Design 3 Remastered (Non-`Latest`)**: `1.0.x.YYMMDD` (e.g., `1.0.0.261230`)
- **Maintainer Note**: This downstream fork is maintained via AGY Gemini. Regular features remain usable during Genshin Impact 7.3; on future game versions, standalone FPS unlocking remains supported while further compatibility paths are explored.

### What's New in `0.1.7.261230`

1. **Home Page Banner Announcement (MD3 Remastered Edition Notice)**:
   - Updated the dismissible home-page banner announcement (`DownstreamNoticeId = 2026123001`) to inform users who want to try the Material Design 3 Remastered edition (`1.0.x.YYMMDD`) that they can visit the GitHub Releases page to download and try it.
2. **Dual-Track Release & Versioning Convention**:
   - AGY Original (WinUI 3) always publishes as the primary **`Latest`** Release under `0.1.x.YYMMDD`, tracked by `Update-Portable.cmd` and in-app update checks.
   - Material Design 3 Remastered publishes alongside under `1.0.x.YYMMDD` as a non-`Latest` Release.
3. **Retained Features from `0.1.6.261229`**:
   - Home time-sensitive feeds with official secondary host fallback, Chinese-first activity calendar/wish banners/character birthdays, and public monthly check-in reward preview when signed out.
   - Floor 12 Spiral Abyss high-sample public statistics, Wish statistics & pity pull prediction (1–80 weapon clamping), Wiki character/weapon collocations, and Imaginarium Theater local fallback.
   - Dead-server replacements for static resources, metadata repo, Enka showcase, wallpapers, Feedback Center, documentation, startup changelog WebView2, Settings **Check Update**, and `Update-Portable.cmd` with Repo ID `1512121564` fallback.
4. **Known Unavailable Upstream Services**:
   - Hutao Passport login and Hutao Cloud Gacha Backup currently have no compatible public third-party replacement.

### Quick Start & Upgrade

1. **Fresh Install**: Extract `Snap.Hutao.AGY-0.1.7.261230-Portable-Full-win-x64.zip` into a writable folder and launch **`Snap.Hutao.Portable.exe`**.
2. **Upgrade from `v0.1.0`–`v0.1.6`**: Run **`Update-Portable.cmd`** in your portable root (or click **Check Update** in Settings). Personal data in `Snap.Hutao.Data` and `App\OfflineContentDelivery` are preserved.

---

## 中文

### 简介

- **分支仓库**：[`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **运行时版本**：`0.1.7.261230`（Windows x64 Native AOT 免安装便携版 — WinUI 3 原版主线 / `Latest`）
- **双分支版本号规范**：
  - **AGY 原版（WinUI 3 主线 / 始终作为 `Latest` 主要版本发布）**：`0.1.x.YYMMDD`（本版：`0.1.7.261230`）
  - **Material Design 3 重制版（并行体验版 / 非 `Latest`）**：`1.0.x.YYMMDD`（如 `1.0.0.261230`）
- **维护说明**：本版本为下游分支 AGY 原版，采用 AGY Gemini 维护更新，原神 7.3 版本期间还能常规使用，后续版本只有帧率解锁功能还能维持但是会想办法。

### `0.1.7.261230` 核心更新

1. **首页长条公告更新（MD3 重制版体验引导）**：
   - 更新首页可关闭长条公告（`DownstreamNoticeId = 2026123001`），告知用户想要体验 Material Design 3 重制版（`1.0.x.YYMMDD`）可点击链接前往 GitHub Releases 页面下载体验。
2. **双分支发版与版本号规范确立**：
   - AGY 原版（WinUI 3 主线）始终以 **`Latest`** 主要版本发布，版本号遵循 `0.1.x.YYMMDD`，`Update-Portable.cmd` 与应用内检查更新默认跟随此分支。
   - Material Design 3 重制版以非 `Latest` 并行发布，版本号遵循 `1.0.x.YYMMDD`。
3. **完整保留 `0.1.6.261229` 全部功能**：
   - 首页时效性内容（官方公告备用节点自动回退、中文优先活动日历/祈愿卡池/角色生日、未登录签到奖励预览）。
   - 深境螺旋 12 层高样本公开统计、祈愿统计与抽数预测（武器池 1–80 抽限幅）、百科角色与武器搭配、幻想真境剧诗本地记录回退。
   - 静态图片、元数据 Git 仓库、Enka 展柜、壁纸、反馈中心、文档及更新日志全面换源；支持设置页**检查更新**与内置永久仓库 ID `1512121564` 兜底的 `Update-Portable.cmd`。
4. **暂无替代的上游服务**：
   - 胡桃通行证与胡桃云祈愿备份暂无兼容公开第三方替代服务。

### 快速使用与升级

1. **首次使用**：将 `Snap.Hutao.AGY-0.1.7.261230-Portable-Full-win-x64.zip` 完整解压至可写目录，双击 **`Snap.Hutao.Portable.exe`**。
2. **从 `v0.1.0`–`v0.1.6` 升级**：运行根目录 **`Update-Portable.cmd`**（或在设置页点击**检查更新**），个人数据 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery` 会完整保留。
