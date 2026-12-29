# Snap Hutao AGY 0.1.6.261229 Portable Guide | 便携版使用说明

---

## English

### Overview

- **Fork Repository**: [`QGhappycc/Snap.Hutao.AGY`](https://github.com/QGhappycc/Snap.Hutao.AGY)
- **Runtime Version**: `0.1.6.261229` (Windows x64 Native AOT unpackaged portable build)
- **Maintainer Note**: This downstream fork is maintained via AGY Gemini. Regular features remain usable during Genshin Impact 7.3; on future game versions, standalone FPS unlocking remains supported while further compatibility paths are explored.

### What's New in `0.1.6.261229`

1. **Home Page Time-Sensitive Feeds & Notice Replacement**:
   - Replaced the dead upstream "Letter to Users" banner with a dismissible downstream branch notice (no dead-server retry warnings).
   - Preserved official game announcements with automatic secondary host fallback.
   - Added public fallback support for the Activity Calendar and wish banners when signed out, on Oversea accounts, or when the primary endpoint fails.
   - Added character birthday greetings on the Home header and live public birthday supplements on the Calendar card so newly added characters continue to display after upstream metadata freezes.
   - Monthly Check-In card renders a public monthly reward preview even before signing in.
2. **Community Statistics & Wiki Restoration**:
   - **Spiral Abyss Statistics (Floor 12)**: switched to high-sample public statistics sources (resolving HTTP 403 and low-sample errors), restoring Current & Previous cycle Overview, Appearance, Usage, Holding + C0–C6 constellations, and Top 100 Up/Down team combinations. *(Floors 9–11 are omitted honestly as no open high-sample public dataset is available.)*
   - **Wiki Character & Weapon Collocations**: restored community weapon, artifact set, and teammate collocation data; preserved BWIKI and restored Chinese & Oversea character guide links.
   - **Wish Statistics & Pity Pull Prediction**: switched to high-sample public wish datasets (with strict 1–80 weapon clamping) and removed the defunct Hutao Passport login gate.
   - **Imaginarium Theater (`RoleCombat`)**: uses a short 5s probe and falls back honestly to aggregating local saved records for the active UID when no global public statistics dataset is available.
3. **Dead-Server Replacement, Feedback, Wallpapers & Update Checks**:
   - Migrated legacy static resource, metadata repository, Enka showcase, daily/launcher wallpaper, Feedback Center, and documentation endpoints away from defunct upstream domains, keeping bundled offline assets prioritized with fallback mirrors.
   - Pointed the startup changelog WebView2 popup to this repository's Releases page, enabled unpackaged **Check Update** in Settings, and synced `Update-Portable.cmd` with permanent GitHub Repository ID `1512121564` fallback across all historical AGY branches and Releases.
4. **Known Unavailable Upstream Services**:
   - Hutao Passport login and Hutao Cloud Gacha Backup currently have no compatible public third-party replacement.

### Quick Start & Upgrade

1. **Fresh Install**: Extract `Snap.Hutao.AGY-0.1.6.261229-Portable-Full-win-x64.zip` into a writable folder and launch **`Snap.Hutao.Portable.exe`**.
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
   - 保留官方游戏公告并新增官方备用静态节点自动回退。
   - 活动日历与当期卡池在未登录、国际服或主接口异常时自动回退至公开数据源。
   - 首页欢迎语与日历卡片合并公开角色生日补充数据，上游元数据停更后仍可显示新角色生日。
   - 首页每月签到卡片在未登录时支持预览当月签到奖励。
2. **社区统计与百科搭配恢复**：
   - **深境螺旋统计（12 层）**：切换至高样本公开统计源（彻底解决原接口 HTTP 403 与样本不足问题），恢复本期与上期总览、出场率、使用率、持有率与 0–6 命分布及上下半前百配队。*（目前暂无免鉴权高样本 9–11 层分层公开数据，故如实只展示 12 层统计。）*
   - **角色与武器搭配（百科）**：恢复社区武器、圣遗物套装及队友搭配统计；保留 BWIKI 并修复海内外角色攻略链接。
   - **祈愿统计与抽数预测**：接入高样本公开祈愿数据（含武器池 1–80 抽严格限幅），并解除已失效的胡桃通行证登录限制。
   - **幻想真境剧诗统计**：采用 5 秒短超时探测（无 403 卡死），在无公网高样本统计数据时优先汇总当前 UID 本地已保存记录，否则干净显示空状态。
3. **停服接口换源、反馈中心、壁纸与检查更新**：
   - 将静态图片、元数据 Git 仓库、Enka 展柜、每日/启动器壁纸、反馈中心及文档链接全面迁离已停服的上游域名，保持本地离线资源优先并支持备用源自动回退。
   - 将启动更新日志 WebView2 弹窗切换至本仓库 Releases 页面，打通设置页便携版**检查更新**，并在 `Update-Portable.cmd` 新增永久仓库 ID `1512121564` 兜底并同步至全部历史分支与 Release。
4. **暂无替代的上游服务**：
   - 胡桃通行证与胡桃云祈愿备份暂无兼容公开第三方替代服务。

### 快速使用与升级

1. **首次使用**：将 `Snap.Hutao.AGY-0.1.6.261229-Portable-Full-win-x64.zip` 完整解压至可写目录，双击 **`Snap.Hutao.Portable.exe`**。
2. **从 `v0.1.0`–`v0.1.5` 升级**：运行根目录 **`Update-Portable.cmd`**（或在设置页点击**检查更新**），个人数据 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery` 会完整保留。
