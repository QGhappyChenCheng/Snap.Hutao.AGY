# Hutao Material Disign 3 重制版 (`1.0.0.261230`)

Windows x64 Native AOT 免安装便携版，基于 **Material Design 3** 设计规范完成彻底重构（移除 `WinUI.LiquidGlass` 与 `WinUI.Composition.Hlsl` 双轨包装层，回归原生 WinUI 3 控件 + 全局 M3 Token 与模板体系）。

## 原版 WinUI 备份位置

重构前的原版 WinUI 3 + LiquidGlass 源码（`0.1.6.261229` @ `79719bc5d`）已永久备份至仓库：

- 备份分支：`winui-backup-0.1.6.261229`
- 备份标签：`backup-winui-0.1.6.261229`
- 原发布分支与 Release：`release/0.1.6.261229` / `v0.1.6.261229`（保持不变，继续作为 `Latest`）

## Material Design 3 核心重构内容

1. **纯 C# 动态取色引擎（`M3HctColorEngine`）**：
   - 基于感知色彩空间（sRGB ↔ linear RGB ↔ CIELAB / LCH）生成完整 MD3 语义色阶（`Primary / Secondary / Tertiary / Error / Surface Container 五级容器 / Outline / State Layer`）。
   - 内置 10 套主题种子色预设：**胡桃绯红（默认）**、跟随系统主题色、**跟随当前壁纸取色**、以及七元素主题色（火/水/风/雷/草/冰/岩）。
   - 支持浅色/深色主题与种子色无重启热刷新，所有主色/容器配色通过 WCAG AA 对比度测试（含纯白/纯黑极端壁纸叠加测试 ≥ 4.5:1）。
   - **完整保留并中和优化自定义背景功能**：支持 **Bing 每日壁纸**、**官方背景** 与 **自定义单张图片 / 文件夹**；消除 `ContentFrame` 双层不透明遮挡，引入独立 `WallpaperScrim` 柔和遮罩、动态壁纸平衡不透明度、极细 `CardBorder` 轮廓与 **壁纸与卡片可见度平衡滑块（55%–95%，默认 74%）**，确保更换任意明暗图片时背景与 UI 双方均清晰可见。

2. **彻底移除 LiquidGlass 包袱**：
   - 移除 `WinUI.LiquidGlass` 与 `WinUI.Composition.Hlsl` NuGet 依赖及 20 个旧材质/预览窗口文件。
   - 70+ XAML 视图全面迁移为原生 WinUI 3 控件，解包全部 `MaterialSwap` 双实例包装，降低渲染与维护开销。

3. **MD3 形状、排版与全局控件体系**：
   - 五级 Surface Container 色调层级取代旧版 1px 描边嵌套卡片。
   - 统一 M3 Shape Scale（`16px` 主卡片、`12px` 二级子卡片/输入框、`20px` 胶囊按钮/导航选中态、`28px` 对话框）。
   - 保留 `MiSans` + `Cascadia Mono` 字体栈并补齐 M3 Type Scale。
   - 重写全局隐式 `Button`（含 Filled / Tonal / Outlined / Text / Icon 样式）、`ToggleSwitch`（M3 48×28 粗轨道开关）、`ToggleButton`、`TextBox`、`PasswordBox`、`ComboBox`、`ProgressBar`、`ContentDialog`、`Segmented`、`FlyoutPresenter` 等样式。

4. **壳层视觉升级**：
   - `TitleBar` 扩至 `48px`，离线状态与后台活动采用胶囊 Chip 呈现。
   - `NavigationView` 侧栏采用 `SurfaceContainerLow` + 胶囊选中态，`ContentFrame` 置于圆角 `16px` `Surface` 主画布容器内。
   - 设置页外观区新增 **Material Design 3 动态主题色** 与 **壁纸色调融合** 开关。

## 使用说明

1. 完整下载 `Snap.Hutao.AGY-1.0.0.261230-Portable-Full-win-x64.zip` 并解压到有写入权限的独立目录。
2. 双击 `Snap.Hutao.Portable.exe` 启动。
3. 本版本暂不设为 `Latest` Release，请确认需要体验 MD3 重制版后手动下载使用。

---

# Hutao Material Disign 3 Remastered (`1.0.0.261230`)

Windows x64 Native AOT portable build fully refactored to **Material Design 3** on native WinUI 3 controls (with `WinUI.LiquidGlass` and `WinUI.Composition.Hlsl` completely removed).

## Original WinUI Backup

The pre-refactor WinUI 3 + LiquidGlass source (`0.1.6.261229` @ `79719bc5d`) is permanently preserved in this repository:

- Backup branch: `winui-backup-0.1.6.261229`
- Backup tag: `backup-winui-0.1.6.261229`
- Original release branch & tag: `release/0.1.6.261229` / `v0.1.6.261229` (kept untouched as `Latest`)

## Key Highlights

- **Pure-BCL MD3 Dynamic Color Engine (`M3HctColorEngine`)**: 9 seed presets (Hutao Crimson default, System Accent, and all 7 elements), live hot-swap without restart, WCAG AA contrast verified across all Light & Dark modes (Light ≥ 6.44:1, Dark ≥ 8.15:1), plus optional Wallpaper Surface Blend.
- **Complete LiquidGlass Removal**: Removed `WinUI.LiquidGlass` & `WinUI.Composition.Hlsl`, deleted 20 legacy material/preview files, unwrapped all `MaterialSwap` hosts, and migrated 70+ XAML views to pure native WinUI 3 controls.
- **MD3 Shape, Typography & Controls**: 5-level Surface Container hierarchy replacing 1px borders, M3 shape tokens (`16px` cards, `12px` inputs/nested cards, `20px` pill buttons & nav selection, `28px` dialogs), preserved `MiSans` + `Cascadia Mono`, and global implicit MD3 styles including a 48×28 MD3 `ToggleSwitch`.
- **Shell Polish**: 48px `TitleBar` with pill status chips, `SurfaceContainerLow` navigation pane, rounded `16px` `Surface` content canvas, and new MD3 appearance controls in Settings.
