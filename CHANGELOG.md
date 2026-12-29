# Changelog | 更新日志

> All version numbers in this fork follow the `0.1.x.YYYYMMDD` scheme.
> 本分支版本号统一遵循 `0.1.x.年月日` 规范。

---

## v0.1.6.261229

### English

- **Home Page Time-Sensitive Feeds & Notice Replacement**:
  - Replaced the dead upstream "Letter to Users" banner in `HutaoAsAService` with a dismissible downstream branch notice (no dead-server retry warnings).
  - Preserved official MiHoYo / HoYoverse game announcements with automatic secondary static-host fallback (`hk4e-api-static.mihoyo.com` / `hk4e-api-os-static.hoyoverse.com`).
  - Added public Activity Calendar & wish banner fallback (`api.ennead.cc/mihoyo/genshin/calendar`) when signed out, on Oversea accounts, or when the CN HoYoLAB endpoint fails.
  - Added live character birthday greetings on the Home header and `gi.yatta.moe/api/v2/{chs|en}/avatar` birthday supplements on the Calendar card.
  - Added public monthly check-in reward preview (`sg-hk4e-api.hoyolab.com/event/sol/home`) for signed-out sessions.
- **High-Sample Public Data Sources (Zero HTTP 403)**:
  - **Spiral Abyss Statistics (Floor 12)**: migrated to dual-mirror Teyvat Helper / Lelaer (`api.yshelper.com` ↔ `api.lelaer.com`; 91K+ current / 74K+ previous samples) covering Overview, Appearance, Usage, Holding + C0–C6, and Top 100 Up/Down teams. *(No open high-sample public API publishes Floors 9–11.)*
  - **Wiki Character & Weapon Collocations**: powered by Lelaer's 5.51M+ build dataset (`getRoleAvg.php`) plus Top-100 team co-occurrence teammates; BWIKI preserved and MiHoYo OBC / Yatta guides restored.
  - **Wish Statistics & Pity Pull Prediction**: powered by Lelaer `getGachaStats.php` (1.1M+ live 7.3 UP pulls) and Paimon.moe `api.paimon.moe/wish` (453M Standard / 13.5M+ Character / 784K+ Weapon clamped to 1–80 / 2.9M+ Chronicled), unlocked without dead Hutao Passport login.
  - **Imaginarium Theater**: probes `htserver.wdg12.work` with a 5s timeout (no 403) and falls back cleanly to aggregating local saved records for the active UID.
- **Dead-Server Replacement, Updater & Maintenance**:
  - Switched static resources & APIs to `https://htserver.wdg12.work` (`wangdage12/Snap.Hutao`) with `https://static-hutao.dakang233.com` image fallback behind `App\BundledImages`; updated `Snap.Metadata` catalog to `wangdage12/Snap.Metadata`.
  - Routed Enka directly to `enka.network`, wallpapers to official Bing / HoYoPlay APIs, Feedback docs to `wangdage12/Snap.Hutao.Docs`, startup changelog WebView2 to AGY Releases, and unpackaged Settings **Check Update** to GitHub Releases + `Update-Portable.cmd`.
  - Added permanent GitHub Repo ID `1512121564` fallback to `Update-Portable.cmd` and synced it across all historical AGY branches and Releases.
- **Tests & Documentation**:
  - Added `PublicDataSourcesTest` covering all Native-AOT-safe `JsonDocument` parsers (including Weapon 80-pull clamping).

### 中文

- **首页时效性内容与公告条修复**：
  - 移除上游已失效的“致用户的信”长条公告，替换为可关闭的下游分支说明（不再触发死链重试报错）。
  - 保留米哈游 / HoYoverse 官方游戏公告，并新增官方备用静态域名自动回退（`hk4e-api-static.mihoyo.com` / `hk4e-api-os-static.hoyoverse.com`）。
  - 活动日历与当期卡池在未登录、国际服或米游社接口异常时自动回退至公开源 `api.ennead.cc/mihoyo/genshin/calendar`。
  - 实现首页欢迎语角色生日提醒，并在日历卡片合并 `gi.yatta.moe/api/v2/{chs|en}/avatar` 实时角色生日补充。
  - 签到卡片在未登录时通过官方公开接口 `sg-hk4e-api.hoyolab.com/event/sol/home` 展示当月奖励预览。
- **高样本公开数据源接入（零 HTTP 403）**：
  - **深境螺旋统计（12 层）**：接入提瓦特小助手 / Lelaer 双镜像（`api.yshelper.com` ↔ `api.lelaer.com`；本期 9.1 万+ / 上期 7.4 万+ 样本），支持总览、出场率、使用率、持有率与 0–6 命及上下半前百配队。*（公网暂无免鉴权高样本 9–11 层分层接口。）*
  - **角色与武器搭配**：接入 Lelaer 551 万+ 配装样本（`getRoleAvg.php`）与前百配队共现队友；保留 BWIKI，修复米游社观测枢与 Yatta 攻略链接。
  - **祈愿统计与抽数预测**：合并 Lelaer `getGachaStats.php`（7.3 当期 110 万+ UP 抽数）与 Paimon.moe `api.paimon.moe/wish`（常驻 4.53 亿 / 角色 1350 万+ / 武器 78 万+ 严格 1–80 抽限幅 / 集录 290 万+），解除已失效的胡桃通行证登录限制。
  - **幻想真境剧诗**：5 秒短超时探测 `htserver.wdg12.work`（无 403），无公网数据时优雅回退至当前 UID 本地记录汇总。
- **停服接口换源、更新脚本与测试**：
  - 静态资源与主域名切换至 `https://htserver.wdg12.work`（参照 `wangdage12/Snap.Hutao`）并增加 `https://static-hutao.dakang233.com` 备用图片源（优先本地 `BundledImages`）；`Snap.Metadata` 切换至 `wangdage12/Snap.Metadata`。
  - Enka 直连 `enka.network`，壁纸直连官方 Bing / HoYoPlay 接口，反馈中心文档重写至 `wangdage12/Snap.Hutao.Docs`，启动更新日志 WebView2 指向本仓库 Releases，设置页便携版**检查更新**接入 GitHub Releases 与 `Update-Portable.cmd`。
  - `Update-Portable.cmd` 新增永久 GitHub 仓库 ID `1512121564` 兜底，并已全量覆盖同步至所有历史 AGY 分支与 Release。
  - 新增 `PublicDataSourcesTest` 单元测试覆盖全部 Native AOT 安全 `JsonDocument` 解析器（含武器池 80 抽限幅校验）。

---

## v0.1.5.261226

### English

- **Synced FPS Defaults & Bounds (from GPTRefrash 0.2.5.261226)**:
  - Unified foreground and background FPS inputs, overlay sliders, launch presets, and standalone `Snap.Hutao.FpsUnlocker.exe` clamping to **10–240 FPS** (out-of-range legacy values are clamped on read/save/apply).
  - Changed fresh-profile and missing-preset foreground target FPS default to **120 FPS** (existing valid saved choices remain untouched).
  - Background frame rate limiting stays **off** by default; when enabled without a prior target value, it defaults to **10 FPS**.
  - Updated `ViewPageLaunchGameUnlockFpsDescription` tooltips across all **15 shipped languages** to remove stale `-1` unlimited guidance and document the 120 FPS default / 10–240 FPS range.
  - Updated in-app `TargetFpsTeachingTip` copy and added `ValidationMode="InvalidInputOverwritten"` to both FPS `NumberBox` controls.
- **Repository & Updater Alignment**:
  - Updated portable launcher, `Update-Portable.cmd`, and release CI workflow to target `QGhappycc/Snap.Hutao.AGY` directly (retaining `0.1.3` local `Snap.ContentDelivery` auto-detect/merge behavior).
  - Switched offline metadata/image seeding in CI to reuse `v0.1.3.261225` from this repository.
- **Tests & Documentation**:
  - Added `FrameRateSettingsTest` covering preset defaults, explicit opt-in preservation, boundary clamping, invalid-input fallbacks, and state formatting; updated `FpsUnlockerRoutingTest` upper bound to `240`.
  - Rewrote README, CHANGELOG, portable handbook, and release notes with reordered sections in English-first, Chinese-second format.

### 中文

- **同步帧率默认值与上限调整（源自 GPTRefrash 0.2.5.261226）**：
  - 将前后台帧率输入框、悬浮窗滑块、启动预设及独立 `Snap.Hutao.FpsUnlocker.exe` 运行时限幅统一调整为 **10–240 FPS**（旧配置越界值在读取、保存和应用时自动截断至边界）。
  - 新配置及缺失对应字段的旧预设，前台目标帧率默认设为 **120 FPS**（已有合法自定义值完整保留）。
  - **后台限帧**默认保持关闭；启用且未设置目标值时默认使用 **10 FPS**。
  - 同步更新全部 **15 种随包语言**的 `ViewPageLaunchGameUnlockFpsDescription` 提示文本，移除过时的 `-1` 无限制说明并注明 120 FPS 默认值与 10–240 FPS 范围。
  - 更新启动页 `TargetFpsTeachingTip` 说明，并为前后台帧率 `NumberBox` 补充 `ValidationMode="InvalidInputOverwritten"`。
- **仓库与更新源对齐**：
  - 将便携启动器、`Update-Portable.cmd` 与 CI 发布工作流的仓库地址统一切换为 `QGhappycc/Snap.Hutao.AGY`（完整保留 `0.1.3` 本机 `Snap.ContentDelivery` 自动检测与合入机制）。
  - CI 离线资源复用源改为本仓库 `v0.1.3.261225`。
- **测试与文档**：
  - 新增 `FrameRateSettingsTest`（覆盖预设默认值、显式选项保留、上下界截断、异常输入回退及状态格式化），并将 `FpsUnlockerRoutingTest` 上限预期调整为 `240`。
  - 按英文在前、中文在后的顺序并重排段落结构，重写 README、CHANGELOG、便携版说明文档与 Release 更新日志。

---

## v0.1.3.261225

### English

- **Guided Error Reporting & Offline Policy**:
  - Replaced raw English `GitRepositoryException` / `LibGit2SharpException` stack traces during launch failures with guided Chinese dialogs that list exact enabled legacy injection switches, detected local versions, and actionable fixes (including 7.4+ notices).
  - Disabled remote syncing of the private/offline `Snap.ContentDelivery` repository by default (explicit opt-in via `SNAP_HUTAO_ALLOW_REMOTE_CONTENT_DELIVERY=1`).
- **Automatic Local Legacy Component Detection & Merge (`Snap.ContentDelivery`)**:
  - Scans common local Hutao directories before launching when legacy Island switches (beyond FPS unlock) are enabled, validates `Snap.Hutao.Remastered.FullTrust.exe` and `UnlockerIsland_<ver>.dll` via x64 PE architecture and SHA-256 checks, and atomically merges them into `App\OfflineContentDelivery` with `SHA256SUMS.txt`.
  - Made `OfflineContentDelivery.IsEnabled` dynamically evaluated so newly merged components take effect immediately without restart, and prevented empty directory creation when nothing valid is found.
  - Integrated the same auto-detect/merge step into `Update-Portable.cmd` after replacing `App`.
- **Inherited Portable Improvements (`0.1.0`–`0.1.2`)**:
  - Fixed Settings page crash (`0x80070057`) under Native AOT via `ItemsSourceHelper.Create(...)` and `LiquidGlassComboBox` with CI XAML boundary checks.
  - Added one-click `Update-Portable.cmd` plus a non-blocking 2.5s launcher update prompt that preserves `Snap.Hutao.Data` and `App\OfflineContentDelivery`.
  - Replaced built-in FPS unlocking with standalone MIT-licensed `34736384/genshin-fps-unlock` v3.6.1 (FPS-only launches skip `FullTrust.exe`, `Snap.ContentDelivery`, and `UnlockerIsland_*.dll`; FOV and disable-perspective default off).
  - Skipped the first-run guide wizard, removed `MirrorChyan` startup telemetry and `AmIBannedAsync` remote kill checks, and bundled 15-locale Proto metadata + 23 static icon categories.

### 中文

- **中文引导报错与默认离线策略**：
  - 将启动失败时的英文 `GitRepositoryException` / `LibGit2SharpException` 堆栈替换为清晰的中文引导弹窗，精确列出已开启的旧版注入开关、本地检测版本与修复步骤（含 7.4+ 提示）。
  - 便携版默认不再联网拉取已转私有/下线的 `Snap.ContentDelivery` 仓库（如需显式尝试可设置环境变量 `SNAP_HUTAO_ALLOW_REMOTE_CONTENT_DELIVERY=1`）。
- **本机旧版注入组件自动检测与合入（`Snap.ContentDelivery`）**：
  - 开启除帧率解除外的旧版 Island 注入功能时，启动前自动扫描本机常见胡桃目录，对 `Snap.Hutao.Remastered.FullTrust.exe` 与 `UnlockerIsland_<ver>.dll` 进行 x64 PE 架构及 SHA-256 校验，原子合入 `App\OfflineContentDelivery` 并生成 `SHA256SUMS.txt`。
  - `OfflineContentDelivery.IsEnabled` 改为动态判定，合入后无需重启即刻生效；未发现有效组件时不创建空目录。
  - `Update-Portable.cmd` 同步集成升级后的自动扫描合入逻辑。
- **延续便携版前期改进（`0.1.0`–`0.1.2`）**：
  - 修复 Native AOT 下打开“设置”页崩溃（`0x80070057`），统一使用 `ItemsSourceHelper.Create(...)` 与 `LiquidGlassComboBox` 并加入 CI 绑定边界校验。
  - 内置 `Update-Portable.cmd` 一键更新脚本与 2.5 秒超时启动更新提醒，完整保留 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery`。
  - 将帧率解除独立替换为 MIT 许可的 `34736384/genshin-fps-unlock` v3.6.1（仅开帧率解除不加载旧版注入组件；FOV 与禁用角色虚化默认关闭）。
  - 跳过首次启动向导，移除 `MirrorChyan` 启动上报与 `AmIBannedAsync` 远程封禁强杀逻辑，随附 15 种语言 Proto 元数据及 23 类静态图标资源。

---

## v1.19.5 (Upstream History | 上游历史记录)

> For automatic installation on upstream releases, `Snap.Hutao.Remastered.Deployment` was recommended.
> 原上游发布建议使用 `Snap.Hutao.Remastered.Deployment` 自动更新工具进行安装。

### English

- **Fixes**:
  - Corrected localization field naming errors.
  - Displayed detailed error messages when startup fails.
  - Retried Hutao Passport token refreshes on failure.
  - Ensured second application instances exit cleanly in edge cases.
  - Enabled restarting as administrator when running unpackaged.
  - Fixed merged gacha pull totals displaying incorrectly after account switches (#150).
  - Corrected loopback unlock implementation.
- **Optimizations**:
  - Cleaned up unused static assets such as `LoadingPic`.
  - Adjusted the displayed icon when no plugins are loaded.
  - Removed code-behind from the gacha wish page.
  - Refactored Cake build scripts to unify MSIX and installer packaging while stripping `onnxruntime.dll`.
  - Improved startup speed via phased initialization and skipping pre-build validation in Release builds.
- **Additions**:
  - Added full import/export compatibility across all UIGF versions.
  - Synced activity calendar views when switching accounts (#107).
  - Improved cloud storage sync for Beyond Gacha Logs (Thousand-Star Realm).
  - Added auto-update support for non-MSIX installations via Inno Setup.
  - Added unpackaged mode so the app can run directly via `.exe` without MSIX.

### 中文

- **修复**：
  - 修正本地化字段命名错误。
  - 启动失败时直接展示报错详情。
  - 胡桃通行证 Token 刷新失败时支持自动重试。
  - 修复特定情况下第二个实例未正常退出的问题。
  - 修复 Unpackaged 模式下无法以管理员身份重启的问题。
  - 修复切换账号后抽数合并显示异常（#150）。
  - 修正 Loopback 解锁实现。
- **优化**：
  - 清理不再使用的静态资源（如 `LoadingPic` 等）。
  - 调整无插件加载时使用的图标。
  - 移除祈愿页面的 Code-Behind 代码。
  - 重构 Cake 构建流程以统一 MSIX 与安装器打包，并自动剔除 `onnxruntime.dll`。
  - 通过分阶段初始化并在 Release 中跳过预构建校验来加快启动速度。
- **新增**：
  - 全面兼容所有 UIGF 版本的导入与导出。
  - 切换账号时联动更新活动日历显示（#107）。
  - 完善颂愿记录（千星奇域）的云存储同步。
  - 为非 MSIX 安装版新增基于 Inno Setup 的自动更新能力。
  - 新增 Unpackaged 模式，脱离 MSIX 即可直接运行 `.exe`。
