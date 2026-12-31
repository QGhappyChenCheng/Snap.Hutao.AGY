# Changelog | 更新日志

> Dual-track versioning scheme in this fork:
> - **AGY Original (WinUI 3 Primary / `Latest`)**: `0.1.x.YYMMDD` (e.g., `0.1.7.261230`)
> - **Material Design 3 Remastered (Non-`Latest`)**: `1.0.x.YYMMDD` (e.g., `1.0.0.261230`)
>
> 本分支采用双轨道版本号规范：
> - **AGY 原版（WinUI 3 主线 / 始终作为 `Latest` 主要版本发布）**：`0.1.x.YYMMDD`（年月日，如 `0.1.7.261230`）
> - **Material Design 3 重制版（并行体验版 / `--latest=false`）**：`1.0.x.YYMMDD`（年月日，如 `1.0.0.261230`）

---

## v1.0.100.261231 (MD3 Tablet Redesign / Non-`Latest`)

### English

- **Android Tablet Material Design 3 Shell & Navigation**:
  - Redesigned the shell around an adaptive **76px Navigation Rail ↔ 268px Navigation Drawer** (`IsNavPaneOpen` defaults to `false`), **56px Top App Bar** with larger pill status chips, `1240×780` default landscape window size, and a **24px floating workspace viewport** (`ContentFrame`) over your custom wallpaper.
  - Updated the footer account button (`UserView`) to fit both rail and drawer ergonomics (`20px` radius, `48px` min height).
- **Tablet M3 Design Tokens & Global Controls**:
  - Upgraded shape scale (`24px` primary panes & search bars, `20px` home cards, `16px` nested cards, `14px` inputs, `28px` dialogs), `40px` pill buttons, `6px` linear progress bars, `56px` floating tab bars (`CardPivotStyle`), `60px` Settings rows, expanded List-Detail panes (`260 / 312 / 360px`), and solid tonal `20px` `InfoBar` banners across all four theme dictionaries.
- **Full Page Layout Redesign & Preserved Releases**:
  - Refreshed Home greeting hero bar, Activity Calendar, all 7 dashboard cards (`20px` radius, `16px/8px` spacing), Two-Pane Settings enabled at `≥ 920px`, responsive centered Launch Game onboarding + `44px` launch CTA, and unified `20px/16px` outer layout rhythm across all 15 tracker, wiki, and tool pages.
  - Retained all `v1.0.0.261230` dynamic color presets and balanced custom wallpaper controls. Both `v1.0.0.261230` and primary `Latest` `v0.1.7.261230` remain preserved on Releases.

### 中文

- **安卓平板 Material Design 3 自适应导航壳层**：
  - 默认以 **76px 紧凑侧边导航轨道（Navigation Rail）** 启动，可通过顶部菜单按钮展开为 **268px 导航抽屉（Navigation Drawer）**；升级 **56px 顶部栏**与胶囊状态 Chip，默认窗口优化为 `1240×780` 横屏比例，主画布采用 `24px` 悬浮圆角设计并穿透自定义壁纸。
  - 底部账号按钮（`UserView`）适配轨道与抽屉尺寸（`20px` 圆角、`48px` 最小高度）。
- **全局平板 M3 令牌与控件升级**：
  - 升级圆角体系（主面板/搜索栏 `24px`、首页卡片 `20px`、次级卡片 `16px`、输入框 `14px`、对话框 `28px`）、`40px` 胶囊按钮、`6px` 线性进度条、`56px` 悬浮顶部标签栏、`60px` 设置行高、加宽列表-详情窗格（`260 / 312 / 360px`），并将 `InfoBar` 升级为纯 MD3 语义色调 `20px` 圆角横幅（含四套主题字典）。
- **全页面排版重构与版本保留**：
  - 重构首页大标题欢迎语栏、活动日历、全部 7 张仪表盘卡片（`20px` 圆角、`16px/8px` 间距）、双栏设置页阈值降至 `920px`、启动游戏页自适应居中引导与 `44px` 主启动按钮，并统一其余 15 个数据/百科/工具页的 `20px/16px` 布局节奏。
  - 完整保留动态主题色预设与自定义壁纸可见度平衡功能；MD3 首个版本 `v1.0.0.261230` 与主线 `Latest` `v0.1.7.261230` 均完整保留。

---

## v0.1.7.261230 (Primary WinUI 3 / `Latest`)

### English

- **Dual-Track Release Policy & Home Banner Notice**:
  - Established dual-track versioning: AGY Original (WinUI 3) follows `0.1.x.YYMMDD` and always publishes as `Latest`; Material Design 3 Remastered follows `1.0.x.YYMMDD` and publishes as non-`Latest`.
  - Updated the dismissible home-page banner announcement (`DownstreamNoticeId = 2026123001`) to let users know they can visit GitHub Releases to download and try the Material Design 3 Remastered edition.
- **Inherited Features**:
  - Retains all `v0.1.6.261229` WinUI 3 features, public statistics, home feeds, dead-server replacements, and `Update-Portable.cmd` updater compatibility.

### 中文

- **双分支发版规范与首页长条公告更新**：
  - 正式确立双分支版本号与发版规则：AGY 原版（WinUI 3 主线）使用 `0.1.x.YYMMDD` 迭代并始终作为 **`Latest`** 主要版本发布；MD3 重制版使用 `1.0.x.YYMMDD` 迭代并以非 `Latest` 形式并行发布。
  - 更新首页可关闭长条公告（`DownstreamNoticeId = 2026123001`），告知用户想要体验 Material Design 3 重制版可点击链接前往 GitHub Releases 页面下载体验。
- **保留特性**：
  - 完整保留 `v0.1.6.261229` 的全部 WinUI 3 功能、公开高样本统计、首页时效内容、停服接口换源与便携更新脚本。

---

## v1.0.0.261230 (MD3 Remastered / Non-`Latest`)

### English

- **Pure Material Design 3 Refactor**:
  - Removed `WinUI.LiquidGlass` and `WinUI.Composition.Hlsl` dependencies and migrated XAML views to native WinUI 3 controls with global MD3 styles and HCT dynamic color tokens (`M3Colors.xaml`, `M3Shapes.xaml`, `M3Typography.xaml`, `M3Controls.xaml`).
- **Custom Background & Balanced Visibility**:
  - Retained `HutaoBing`, `HutaoOfficialLauncher`, and `LocalFolder` (supporting both single image files and folders).
  - Added an adaptive `WallpaperScrim` layer, `WallpaperDynamic` seed preset, layered translucent card surfaces with hairline borders, and a card opacity balance slider (`0.55–0.95`, default `0.74`).
- **Release Title & Status**:
  - Published as `Hutao Material Disign 3 重制版` (non-`Latest`).

### 中文

- **纯 Material Design 3 重构**：
  - 移除 `WinUI.LiquidGlass` 与 `WinUI.Composition.Hlsl` 依赖，迁移至原生 WinUI 3 控件与全局 MD3 样式及 HCT 动态配色令牌（`M3Colors.xaml`、`M3Shapes.xaml`、`M3Typography.xaml`、`M3Controls.xaml`）。
- **自定义背景与可见度平衡**：
  - 保留 Bing 每日壁纸（`HutaoBing`）、官方背景（`HutaoOfficialLauncher`）与自定义图片（`LocalFolder`，同时支持单张图片文件与文件夹）。
  - 新增自适应 `WallpaperScrim` 遮罩层、`WallpaperDynamic` 动态取色预设、分层半透明卡片细边框以及壁纸与卡片可见度平衡滑块（`0.55–0.95`，默认 `0.74`）。
- **发布标题与状态**：
  - 以 `Hutao Material Disign 3 重制版` 发布（非 `Latest`）。

---

## v0.1.6.261229

### English

- **Home Page Time-Sensitive Feeds & Notice Replacement**:
  - Replaced the dead upstream "Letter to Users" banner with a dismissible downstream branch notice (no dead-server retry warnings).
  - Preserved official game announcements with automatic secondary host fallback.
  - Added public fallback support for the Activity Calendar & wish banners when signed out, on Oversea accounts, or when the primary endpoint is unavailable.
  - Added character birthday greetings on the Home header and live public birthday supplements on the Calendar card so newly added characters continue to display after upstream metadata stops updating.
  - Added a public monthly check-in reward preview when signed out.
- **Community Statistics & Wiki Restoration**:
  - **Spiral Abyss Statistics (Floor 12)**: switched to high-sample public statistics sources (resolving HTTP 403 and low-sample failures), restoring Current/Previous cycle Overview, Appearance, Usage, Holding + C0–C6 constellations, and Top 100 Up/Down team combinations. *(Floors 9–11 are omitted honestly as no open high-sample public dataset is available.)*
  - **Wish Statistics & Pity Pull Prediction**: switched to high-sample public wish datasets (with strict 1–80 weapon clamping) and removed the defunct Hutao Passport login gate.
  - **Wiki Character & Weapon Collocations**: restored community weapon, artifact set, and teammate collocations; preserved BWIKI and restored Chinese/Oversea character guide links.
  - **Imaginarium Theater**: added a fast-timeout probe with graceful fallback to local saved records for the active UID when no global public statistics dataset is available.
- **Dead-Server Replacement, Updater & Maintenance**:
  - Migrated legacy static resource, metadata repository, Enka showcase, wallpaper, Feedback Center, and documentation endpoints away from defunct upstream domains, with bundled offline assets prioritized and multi-source fallback enabled.
  - Pointed the startup changelog WebView2 popup to this repository's Releases page, enabled unpackaged **Check Update** in Settings, and added permanent GitHub Repository ID fallback (`1512121564`) to `Update-Portable.cmd` across all historical AGY branches and Releases.
- **Tests & Documentation**:
  - Added `PublicDataSourcesTest` covering all Native-AOT-safe `JsonDocument` parsers (including 80-pull weapon clamping).

### 中文

- **首页时效性内容与公告条修复**：
  - 移除上游失效的“致用户的信”长条公告，替换为可关闭的下游分支说明（不再触发死链重试报错）。
  - 保留官方游戏公告并新增官方备用静态节点自动回退。
  - 活动日历与当期卡池在未登录、国际服或主接口异常时自动回退至公开数据源。
  - 新增首页欢迎语角色生日提醒，并在日历卡片补充公开角色生日数据，上游元数据停更后仍可正常显示新角色生日。
  - 签到卡片在未登录时支持展示当月签到奖励预览。
- **社区统计与百科搭配恢复**：
  - **深境螺旋统计（12 层）**：切换至高样本公开统计源（解决原接口 HTTP 403 及样本不足问题），恢复本期与上期总览、出场率、使用率、持有率与 0–6 命分布及上下半前百配队。*（目前暂无免鉴权高样本 9–11 层分层公开数据，故仅如实展示 12 层统计。）*
  - **祈愿统计与抽数预测**：接入高样本公开祈愿数据（含武器池 1–80 抽严格限幅），并解除已失效的胡桃通行证登录限制。
  - **角色与武器搭配**：恢复社区武器、圣遗物套装及队友搭配统计；保留 BWIKI 并修复海内外角色攻略跳转链接。
  - **幻想真境剧诗**：改为短超时探测并在无公网高样本统计数据时优雅回退至当前 UID 本地记录汇总。
- **停服接口换源、更新脚本与测试**：
  - 将静态图片、元数据 Git 仓库、Enka 展柜、每日/启动器壁纸、反馈中心及文档链接全面迁离已停服的上游域名，保持随包离线资源优先并支持备用源自动回退。
  - 将启动更新日志 WebView2 弹窗切换至本仓库 Releases 页面，打通设置页便携版**检查更新**功能，并在 `Update-Portable.cmd` 中新增永久 GitHub 仓库 ID（`1512121564`）兜底并同步至全部历史 AGY 分支与 Release。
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
