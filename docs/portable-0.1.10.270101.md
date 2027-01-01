# Snap Hutao AGY 0.1.10.270101 (Windows x64 Portable)

Built from branch `release/0.1.10.270101` of `QGhappycc/Snap.Hutao.AGY`, runtime version `0.1.10.270101` (Primary WinUI 3 `Latest` track).

## Highlights

- **Standalone GFU FPS Unlocker Tab**: Decoupled `genshin-fps-unlock` (v3.6.1, MIT) FPS unlocking from the `Injection` (`注入选项`) master switch into its own dedicated **`FPS Unlocker` (`帧率解锁`)** tab in Launch Game.
- **GFU-Compliant Controls**: Paired Target FPS slider + number box (10–240 FPS, default 120), Background FPS limit / Power Save toggle (default off, 10 FPS when enabled), Game Process Priority selector (default Normal; OS scheduling API only, no inline code hooks), and an independent live connection banner.
- **Overlay Independence**: The in-game overlay FPS toggle now works independently even when Injection is disabled.
- **Safe Opt-In Default**: `IsSetTargetFrameRateEnabled` defaults to `false` for fresh profiles/presets so enabling FPS Unlock is always an explicit user choice.

---

# Snap Hutao AGY 0.1.10.270101（Windows x64 便携版）

基于 `QGhappycc/Snap.Hutao.AGY` 的 `release/0.1.10.270101` 分支构建，运行时版本号 `0.1.10.270101`（原版 WinUI 3 主线 / `Latest`）。

## 本版更新

- **独立「帧率解锁」页面（GFU 规范）**：将开源 `34736384/genshin-fps-unlock`（v3.6.1, MIT）帧率解锁功能从高风险的「注入选项」总开关中完全独立，在「启动游戏」新增独立的**「帧率解锁」**标签页。
- **独立控制与实时状态**：提供目标帧率滑块+输入框联动（10–240 FPS，默认 120）、后台限帧开关（默认关闭，对应 GFU 省电模式）、游戏进程优先级选择（默认正常，仅调用系统调度 API，不启用任何代码钩子），以及独立的实时连接状态提示条。
- **悬浮窗独立可用**：游戏内悬浮窗的 FPS 开关现已独立于注入总开关运行。
- **安全默认项**：新配置/新预设默认关闭帧率解锁开关（`false`），避免升级后意外触发提权或解锁行为。

## 升级说明

- 解压完整包到独立目录并运行 `Snap.Hutao.Portable.exe`，或运行根目录 `Update-Portable.cmd` 自动获取增量更新并保留 `Snap.Hutao.Data`。
