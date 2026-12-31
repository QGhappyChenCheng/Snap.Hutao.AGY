# Snap Hutao AGY 0.1.8.261231 Portable Guide | 便携版使用说明

---

## English

### Overview

- **Fork Repository**: [`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **Runtime Version**: `0.1.8.261231` (Windows x64 Native AOT unpackaged portable build — Primary `Latest` Edition)

### What's New in `0.1.8.261231`

1. **Startup Update Prompt Fix & Track Isolation**:
   - Fixed the portable launcher (`Snap.Hutao.Portable.exe`) reading a hardcoded legacy version, which caused false update prompts even after updating to the latest release.
   - Isolated update checks across launcher, `Update-Portable.cmd`, and in-app **Check Update** so the Original edition only checks the Original release stream and MD3 builds only check MD3 releases.
2. **Hot-Updatable Home Banner Announcement**:
   - Home-page banner announcement now fetches live updates from `res/notices.json` on `main` (with instant offline fallback), removing internal versioning rules from user-facing text.
3. **Retained Features**:
   - Retains all WinUI 3 features, public statistics, home feeds, dead-server replacements, and `Update-Portable.cmd` one-click incremental updates.

### Quick Start & Upgrade

1. **Fresh Install**: Extract `Snap.Hutao.AGY-0.1.8.261231-Portable-Full-win-x64.zip` into a writable folder and launch **`Snap.Hutao.Portable.exe`**.
2. **Upgrade from `v0.1.0`–`v0.1.7`**: Run **`Update-Portable.cmd`** in your portable root (or accept the launch prompt / click **Check Update** in Settings). Personal data in `Snap.Hutao.Data` and `App\OfflineContentDelivery` are preserved.

---

## 中文

### 简介

- **分支仓库**：[`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **运行时版本**：`0.1.8.261231`（Windows x64 Native AOT 免安装便携版 — 原版主线 / `Latest`）

### `0.1.8.261231` 核心更新

1. **修复启动更新弹窗与双轨更新隔离**：
   - 修复便携启动器（`Snap.Hutao.Portable.exe`）误读旧版本号导致更新到最新后仍反复弹出更新提示的问题。
   - 统一启动器、`Update-Portable.cmd` 与设置页**检查更新**的轨道过滤逻辑，确保原版只检测原版更新、MD3 重制版只检测 MD3 更新。
2. **首页长条公告支持热更新**：
   - 首页顶部公告改为支持在线热更新（离线自动回退至内置文案），并精简文案、不再展示内部版本规则。
3. **完整保留原有功能**：
   - 完整保留首页时效性内容、深境螺旋 12 层公开统计、祈愿统计与预测、百科搭配、帧率解锁及停服接口换源修复。

### 快速使用与升级

1. **首次使用**：将 `Snap.Hutao.AGY-0.1.8.261231-Portable-Full-win-x64.zip` 完整解压至可写目录，双击 **`Snap.Hutao.Portable.exe`**。
2. **从 `v0.1.0`–`v0.1.7` 升级**：运行根目录 **`Update-Portable.cmd`**（或接受启动提示 / 在设置页点击**检查更新**），个人数据 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery` 会完整保留。
