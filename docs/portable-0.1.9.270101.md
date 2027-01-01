# Snap Hutao AGY 0.1.9.270101 Portable Guide | 便携版使用说明

---

## English

### Overview

- **Fork Repository**: [`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **Runtime Version**: `0.1.9.270101` (Windows x64 Native AOT unpackaged portable build — Primary `Latest` Edition)

### What's New in `0.1.9.270101`

1. **Cloud Multi-Notice Center & GitHub Pages Hosting**:
   - Upgraded home-page announcement loading to prioritize GitHub Pages (`https://qghappycc.github.io/Snap.Hutao.AGY/notices.json`), with `raw.githubusercontent.com`, `cdn.jsdelivr.net`, and local disk cache (`notices-cache.json`) fallbacks.
   - Added support for multiple concurrent notices, global broadcast (`scope: "all"`), severity levels (`info` / `success` / `warning` / `error`), version targeting (`minVersion` / `maxVersion`), scheduled activation/expiration (`startTime` / `endTime` / `expiresAt`), one-click toggle (`enabled`), and periodic 2-hour background refresh.
   - Active announcement copy remains unchanged.
2. **Retained Features**:
   - Retains all WinUI 3 features, track-isolated launcher/updater/in-app updates, public statistics, home feeds, FPS unlock, and dead-server replacements.

### Quick Start & Upgrade

1. **Fresh Install**: Extract `Snap.Hutao.AGY-0.1.9.270101-Portable-Full-win-x64.zip` into a writable folder and launch **`Snap.Hutao.Portable.exe`**.
2. **Upgrade from `v0.1.0`–`v0.1.8`**: Run **`Update-Portable.cmd`** in your portable root (or accept the launch prompt / click **Check Update** in Settings). Personal data in `Snap.Hutao.Data` and `App\OfflineContentDelivery` are preserved.

---

## 中文

### 简介

- **分支仓库**：[`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **运行时版本**：`0.1.9.270101`（Windows x64 Native AOT 免安装便携版 — 原版主线 / `Latest`）

### `0.1.9.270101` 核心更新

1. **云端多公告中心与 GitHub Pages 托管源**：
   - 首页公告首选拉取 GitHub Pages（`https://qghappycc.github.io/Snap.Hutao.AGY/notices.json`），失败时自动回退至 `raw.githubusercontent.com`、`cdn.jsdelivr.net` 与本地缓存 `notices-cache.json`。
   - 支持同时显示多条公告、全版本广播（`scope: "all"`）、提醒级别（`info` / `success` / `warning` / `error`，高危级别不可误关）、版本范围定向投放（`minVersion` / `maxVersion`）、定时生效与自动过期（`startTime` / `endTime` / `expiresAt`）、一键上下线（`enabled`）及每 2 小时静默刷新。
   - 当前生效公告文案保持不变。
2. **完整保留原有功能**：
   - 完整保留启动器双轨更新隔离、首页时效性内容、深境螺旋 12 层公开统计、祈愿统计与预测、百科搭配、帧率解锁及停服接口换源修复。

### 快速使用与升级

1. **首次使用**：将 `Snap.Hutao.AGY-0.1.9.270101-Portable-Full-win-x64.zip` 完整解压至可写目录，双击 **`Snap.Hutao.Portable.exe`**。
2. **从 `v0.1.0`–`v0.1.8` 升级**：运行根目录 **`Update-Portable.cmd`**（或接受启动提示 / 在设置页点击**检查更新**），个人数据 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery` 会完整保留。
