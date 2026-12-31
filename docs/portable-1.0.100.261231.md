# Hutao Material Design 3 平板重构版 (`1.0.100.261231`)

Windows x64 Native AOT 免安装便携版，按 **Android 平板 Material Design 3（Expanded ≥ 840dp）** 设计规范全面重构 UI 排版。

## 历史版本与主线保留说明

- **MD3 首个版本**：`v1.0.0.261230`（`release/1.0.0.261230`）已在 Releases 完整保留，未被删除或覆盖。
- **AGY 原版主线**：`v0.1.7.261230`（`release/0.1.7.261230`）保持作为 **`Latest`**。
- **永久 WinUI 备份**：`winui-backup-0.1.6.261229` 分支与 `backup-winui-0.1.6.261229` 标签未做任何改动。

## 安卓平板 Material Design 3 全面排版重构

1. **平板自适应导航壳层（Navigation Rail ↔ Navigation Drawer）**：
   - 默认以 **76px 紧凑侧边导航轨道（Navigation Rail）** 启动，可通过顶部菜单按钮展开为 **268px 导航抽屉（Navigation Drawer）**，并记忆用户展开状态。
   - **56px Top App Bar**：顶部胶囊状态 Chip（离线重连 / 后台活动）升级为舒适触控高度。
   - **24px 悬浮圆角主画布**：主窗口默认尺寸优化为 `1240×780`，`ContentFrame` 留出平板呼吸边距，透明穿透至自定义壁纸与 `WallpaperScrim` 遮罩。
   - 底部账号卡片适配 76px 轨道与 268px 抽屉（`20px` 圆角、`48px` 最小高度）。

2. **全局 Tablet M3 形状、触控尺寸与组件规范**：
   - **圆角体系**：主面板/悬浮卡片 `24px`、首页卡片 `20px`、次级嵌套卡片 `16px`、输入框/下拉框 `14px`、搜索栏 `24px`、对话框 `28px`。
   - **触控高度**：Filled / Tonal / Outlined / Text 按钮统一 `40px` 胶囊高度（隐式 `Button`/`ToggleButton` 保底 `36px`）；线性进度条提升至 `6px` 圆角轨道。
   - **悬浮顶部标签栏（`CardPivotStyle`）**：升级为 `56px` 高、`24px` 圆角的悬浮 tonal 标签条。
   - **纯 MD3 `InfoBar` 公告条**：移除遗留 Win11 `AcrylicBrush`，改为 `20px` 圆角语义色调背景与极细边框（含 `Default` / `Light` / `Dark` / `HighContrast` 四套字典）。
   - **列表-详情（List-Detail）窗格与设置行高**：`CompatSplitViewOpenPaneLength` 提升至 `260 / 312 / 360px`，`SettingsCard` 最小高度 `60px`。

3. **重点页面与全部业务页统一重构**：
   - **首页（`AnnouncementPage`）与 7 张仪表盘卡片**：`24px/20px` 页面留白与 `20px` 区块间距，`M3HeadlineSmall` 大标题欢迎语栏，扩大活动日历与卡片网格间距，全部 7 张卡片统一 `20px` 圆角与 `16px/8px` 内边距。
   - **双栏设置页（`SettingPage`）**：双栏触发阈值从 `1140px` 降至 **`920px`**，默认窗口尺寸下即呈现平板级双栏设置排版。
   - **启动游戏页（`LaunchGamePage`）**：空状态引导卡片自适应居中（`MaxWidth=640`），主启动按钮升级为 `44px` 胶囊按钮体验。
   - **其余 15 个数据/百科/工具页**：统一 `20px` 悬浮外边距与 `16px` 卡片/网格间距。

4. **完整保留 MD3 核心特性与自定义背景**：
   - 保留 `M3HctColorEngine` 10 套动态主题色预设（含胡桃绯红、跟随系统、跟随当前壁纸、七元素色），免重启热切换。
   - 保留 **Bing 每日壁纸**、**官方背景** 与 **自定义单张图片 / 文件夹**，叠加自适应 `WallpaperScrim` 柔和遮罩、细边框与 **55%–95% 可见度平衡滑块**。

## 使用说明

1. 完整下载 `Snap.Hutao.AGY-1.0.100.261231-Portable-Full-win-x64.zip` 并解压至有写入权限的独立目录。
2. 双击 `Snap.Hutao.Portable.exe` 启动（数据保存在当前目录 `Snap.Hutao.Data`，如需迁移旧版数据直接复制该文件夹即可）。
3. 本版本为非 `Latest` Release，可与 `v1.0.0.261230` 及主线 `v0.1.7.261230` 分目录并存。

---

# Hutao Material Design 3 Tablet Redesign (`1.0.100.261231`)

Windows x64 Native AOT portable build redesigned to **Android Tablet Material Design 3 (Expanded ≥ 840dp)** layout guidelines.

## Preserved Releases & Backup

- **Initial MD3 release**: `v1.0.0.261230` (`release/1.0.0.261230`) remains preserved on GitHub Releases.
- **Primary WinUI 3 `Latest`**: `v0.1.7.261230` (`release/0.1.7.261230`) stays `Latest`.
- **Permanent WinUI backup**: `winui-backup-0.1.6.261229` & `backup-winui-0.1.6.261229` remain untouched.

## Key Layout Redesign Highlights

- **Adaptive Navigation Rail ↔ Drawer**: Launches into a 76px Navigation Rail (expandable to 268px Drawer), 56px Top App Bar with larger pill status chips, `1240×780` default landscape window, and 24px floating content frame with wallpaper pass-through.
- **Tablet M3 Tokens & Controls**: 24px primary panes, 20px home cards, 16px nested cards, 14px inputs, 24px search bars, 40px pill buttons, 6px linear progress bars, 56px floating tab bars, 60px Settings rows, and tonal solid-color 20px `InfoBar` banners.
- **Page-by-Page Redesign**: Hero greeting header & spacious activity calendar + 7 refreshed 20px dashboard cards, Two-Pane Settings enabled at ≥ 920px, responsive Launch Game onboarding & 44px CTA, and unified 20px/16px spacing across all 15 tracker and wiki pages.
- **Retained MD3 Core**: 10 live dynamic color presets, Bing/Official/custom single-image-or-folder wallpapers, `WallpaperScrim`, and 55%–95% card opacity balance slider.
