# Snap Hutao Remastered 0.1.6.261229 Portable Guide | 便携版使用说明

---

## English

### Overview

- **Fork Repository**: [`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **Runtime Version**: `0.1.6.261229` (Windows x64 Native AOT unpackaged portable build)
- **Maintainer Note**: This downstream fork is maintained via AGY Gemini. Regular features remain usable during Genshin Impact 7.3; on future game versions, standalone FPS unlocking remains supported while further compatibility paths are explored.

### What's New in `0.1.6.261229`

1. **Home Page Time-Sensitive Feeds & Notice Replacement**:
   - Replaced the dead upstream "Letter to Users" banner with a dismissible downstream branch notice (never triggers dead-server retry warnings).
   - Game announcements keep official MiHoYo / HoYoverse hosts with automatic fallback to secondary static hosts (`hk4e-api-static.mihoyo.com` / `hk4e-api-os-static.hoyoverse.com`).
   - Activity calendar and wish banners now fall back cleanly to `api.ennead.cc/mihoyo/genshin/calendar` when signed out, on Oversea accounts, or when the CN HoYoLAB endpoint fails.
   - Character birthday greetings on the Home header and birthday avatars on the Calendar card merge local metadata with live `gi.yatta.moe/api/v2/{chs|en}/avatar` supplements so new characters continue appearing even after upstream metadata freezes.
   - Monthly Check-In card renders a public reward preview from official `sg-hk4e-api.hoyolab.com/event/sol/home` even before signing in.
2. **High-Sample Public Data Sources (Zero HTTP 403)**:
   - **Spiral Abyss Statistics** (Current & Previous cycle, Overview, Floor 12 Appearance / Usage / Holding + C0–C6 / Top 100 Up & Down Teams): migrated to **Teyvat Helper / Lelaer** (`api.yshelper.com` ↔ `api.lelaer.com` dual-mirror; **91,000+ total / 67,000+ valid** current samples, **74,000+ total / 55,000+ valid** previous samples).
     - *Honest scope note*: No unauthenticated high-sample public API currently publishes Floors 9–11 statistics; Floor 12 data is populated truthfully without synthetic fabrication.
   - **Wiki Character & Weapon Collocations**: powered by Lelaer's **5.51M+ build dataset** (`getRoleAvg.php`) plus Top-100 team co-occurrence teammates; BWIKI preserved and MiHoYo OBC (`channel_id=25`) / Yatta guide links restored.
   - **Wish Statistics & Pity Pull Prediction**: powered by **Lelaer `getGachaStats.php`** (1.1M+ live 7.3 UP pulls) combined with **Paimon.moe `api.paimon.moe/wish`** (453M Standard / 13.5M+ Character / 784K+ Weapon / 2.9M+ Chronicled pulls, with strict 80-pull weapon clamping), and unlocked without dead Hutao Passport login.
   - **Imaginarium Theater (`RoleCombat`)**: probes `htserver.wdg12.work` with a short 5s timeout (no Cloudflare 403) and falls back honestly to aggregating local saved records for the active UID (or an empty state if none exist), because no open unauthenticated global Theater statistics API is currently available.
3. **Dead Server Replacement, Feedback, Wallpapers & Update Checks**:
   - Switched primary static image & infrastructure endpoints to `https://htserver.wdg12.work` (`wangdage12/Snap.Hutao`) with `https://static-hutao.dakang233.com` secondary image fallback behind local `App\BundledImages`.
   - Switched Git metadata catalog (`Snap.Metadata`) to live `wangdage12/Snap.Metadata` (GitHub + CDN mirror + Gitcode).
   - Routed Enka character showcase directly to `https://enka.network/api/uid/{uid}`.
   - Switched Bing & Launcher wallpapers directly to official `bing.com/HPImageArchive.aspx` and HoYoPlay `hyp-api.mihoyo.com` / `sg-hyp-api.hoyoverse.com`.
   - Updated Feedback Center links, Algolia doc URL rewriting (`wangdage12/Snap.Hutao.Docs`), startup changelog WebView2 URL (`QGhappycc/Snap.Hutao.AGY/releases`), and unpackaged **Check Update** in Settings (checks GitHub Releases + repo ID `1512121564` fallback and launches `Update-Portable.cmd`).
   - Updated `Update-Portable.cmd` with permanent GitHub Repository ID `1512121564` fallback across all historical AGY branches and Releases.
4. **Known Unavailable Upstream Services**:
   - Hutao Passport login and Hutao Cloud Gacha Backup currently have no compatible public third-party replacement.

### Quick Start & Upgrade

1. **Fresh Install**: Extract `Snap.Hutao.Remastered-0.1.6.261229-Portable-Full-win-x64.zip` into a writable folder and launch **`Snap.Hutao.Portable.exe`**.
2. **Upgrade from `v0.1.0`–`v0.1.5`**: Run **`Update-Portable.cmd`** in your portable root (or click **Check Update** in Settings). Personal data in `Snap.Hutao.Data` and `App\OfflineContentDelivery` are preserved.

---

## 中文

### 简介

- **分支仓库**：[`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **运行时版本**：`0.1.6.261229`（Windows x64 Native AOT 免安装便携版）
- **维护说明**：本版本为下游分支版本，采用 AGY Gemini 维护更新，原神 7.3 版本期间还能常规使用，后续版本只有帧率解锁功能还能维持但是会想办法。

### `0.1.6.261229` 核心更新

1. **首页时效性内容与公告条修复**：
   - 移除已失效的上游“致用户的信”长条公告，替换为可关闭的下游分支说明（不再触发死链重试报错）。
   - 游戏内公告保留官方米哈游 / HoYoverse 主域名，并在主域名异常时自动回退至官方备用静态域名（`hk4e-api-static.mihoyo.com` / `hk4e-api-os-static.hoyoverse.com`）。
   - 活动日历与当期卡池在未登录、国际服或米游社接口异常时自动回退至公开源 `api.ennead.cc/mihoyo/genshin/calendar`。
   - 首页欢迎语角色生日提醒与日历卡片生日角色合并本地元数据与 `gi.yatta.moe/api/v2/{chs|en}/avatar` 公开补充数据，上游元数据停更后仍可显示新角色生日。
   - 首页每月签到卡片在未登录时支持通过官方公开接口 `sg-hk4e-api.hoyolab.com/event/sol/home` 预览当月签到奖励。
2. **高样本公开数据源接入（彻底告别 HTTP 403）**：
   - **深境螺旋统计**（支持本期与上期总览、12 层出场率 / 使用率 / 持有率与 0–6 命分布 / 上下半前百配队）：接入**提瓦特小助手 / Lelaer** 双镜像（`api.yshelper.com` ↔ `api.lelaer.com`；本期 **9.1 万总样本 / 6.7 万有效样本**，上期 **7.4 万总样本 / 5.5 万有效样本**）。
     - *数据边界说明*：目前公网暂无免鉴权高样本的 9–11 层分层公开接口，因此仅如实展示 12 层统计，不伪造数据。
   - **角色与武器搭配（百科）**：接入 Lelaer **551 万+ 配装样本**（`getRoleAvg.php`）并结合前百配队共现生成队友搭配；保留 BWIKI，修复米游社观测枢（`channel_id=25`）与 Yatta 攻略链接。
   - **祈愿统计与出金抽数预测**：合并 **Lelaer `getGachaStats.php`**（7.3 当期 110 万+ UP 抽数）与 **Paimon.moe `api.paimon.moe/wish`**（常驻 4.53 亿抽 / 角色 1350 万+ 抽 / 武器 78 万+ 抽严格限定 1–80 抽 / 集录 290 万+ 抽），并解除已失效的胡桃通行证登录限制。
   - **幻想真境剧诗统计**：目前全网暂无免鉴权高样本公开统计接口；已改为 5 秒短超时探测 `htserver.wdg12.work`（无 Cloudflare 403），无公网数据时优先汇总当前 UID 本地已保存的剧诗记录，否则干净显示空状态不卡顿。
3. **停服接口换源、反馈中心、壁纸与检查更新**：
   - 主域名与静态图片源切换至 `https://htserver.wdg12.work`（参照 `wangdage12/Snap.Hutao`），本地 `App\BundledImages` 优先，失败后自动回退至 `https://static-hutao.dakang233.com`。
   - 元数据 Git 仓库目录（`Snap.Metadata`）切换至可用的 `wangdage12/Snap.Metadata`（GitHub + CDN 镜像 + Gitcode）。
   - Enka 角色展柜改为直连 `https://enka.network/api/uid/{uid}`。
   - 每日壁纸与启动器壁纸直连官方 `bing.com/HPImageArchive.aspx` 与 HoYoPlay（`hyp-api.mihoyo.com` / `sg-hyp-api.hoyoverse.com`）。
   - 修复反馈中心 IP 查询、文档搜索链接重写（指向 `wangdage12/Snap.Hutao.Docs`）、启动更新日志 WebView2 地址（指向本仓库 Releases）与设置页便携版**检查更新**功能（支持 GitHub Releases + 永久仓库 ID `1512121564` 兜底并可直接拉起 `Update-Portable.cmd`）。
   - `Update-Portable.cmd` 同步新增永久仓库 ID `1512121564` 兜底，并已覆盖推送至全部历史 AGY 分支与 Release。
4. **暂无替代的上游服务**：
   - 胡桃通行证与胡桃云祈愿备份暂无兼容公开替代服务。

### 快速使用与升级

1. **首次使用**：将 `Snap.Hutao.Remastered-0.1.6.261229-Portable-Full-win-x64.zip` 完整解压至可写目录，双击 **`Snap.Hutao.Portable.exe`**。
2. **从 `v0.1.0`–`v0.1.5` 升级**：运行根目录 **`Update-Portable.cmd`**（或在设置页点击**检查更新**），个人数据 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery` 会完整保留。
