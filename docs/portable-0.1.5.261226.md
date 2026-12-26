# Snap Hutao Remastered 0.1.5.261226 · Windows x64 Portable Handbook

Built from branch **`release/0.1.5.261226`** of **`QGhappycc/Snap.Hutao.AGY`** (derived from archived `dev` commit `610bd9fa31`). Unpackaged Windows x64 Native AOT edition—extract and run without installation.

## Highlights in `0.1.5.261226`

- **Unified FPS Defaults & 10–240 FPS Range (synced from GPTRefrash `0.2.5.261226`)**:
  - Fresh profiles and launch presets missing FPS fields now default to **120 FPS** foreground target. Valid existing saved values (such as 60, 144, or 165) are preserved.
  - Foreground/background `NumberBox` inputs (with `ValidationMode="InvalidInputOverwritten"`), both overlay sliders, launch presets, `FpsUnlockerStateFormatter`, and the standalone `Snap.Hutao.FpsUnlocker.exe` helper all share the unified **10–240 FPS** range. Out-of-range legacy values are clamped on read, save, and apply.
  - Background frame rate limiting remains **off** by default and uses **10 FPS** when enabled without a saved value.
  - Updated `ViewPageLaunchGameUnlockFpsDescription` tooltips across all **15 shipped languages** (removing stale `-1` unlimited guidance) and refreshed `TargetFpsTeachingTip` text.
- **Repository & Updater Alignment**:
  - `Snap.Hutao.Portable.exe`, `Update-Portable.cmd`, and CI release packaging now target `QGhappycc/Snap.Hutao.AGY` directly while keeping `0.1.3` local legacy component auto-merge intact.
- **Inherited Capabilities (`0.1.3` / `0.1.2` / `0.1.1` / `0.1.0`)**:
  - Automatic scanning, x64 PE + SHA-256 verification, and atomic merging of existing local `Snap.ContentDelivery` files (`FullTrust.exe` / `UnlockerIsland_*.dll`) into `App\OfflineContentDelivery` with dynamic runtime activation.
  - Guided Chinese launch error prompts instead of raw English `GitRepositoryException` / `LibGit2SharpException` stack traces; default offline policy (opt back in via `SNAP_HUTAO_ALLOW_REMOTE_CONTENT_DELIVERY=1`).
  - Settings page `0x80070057` crash fix under Native AOT (`ItemsSourceHelper.Create(...)` + `LiquidGlassComboBox`), one-click `Update-Portable.cmd` with 2.5s launcher update prompt, standalone MIT-licensed `34736384/genshin-fps-unlock v3.6.1`, first-run guide skip, and removal of `MirrorChyan` startup telemetry and `AmIBannedAsync` remote kill checks.

## Setup & Upgrading

1. **Fresh install**: Fully extract the Full archive to a writable standalone directory and double-click **`Snap.Hutao.Portable.exe`**.
2. **Upgrade from `v0.1.0`–`v0.1.3`**: Replace or run **`Update-Portable.cmd`** in your portable root (or accept the launch update prompt) to download the incremental update package while preserving `Snap.Hutao.Data` and `App\OfflineContentDelivery`.
   - Note: If your existing `Update-Portable.cmd` still points to `Snap.Hutao.Remastered-Archive` or the former `QGhappyChenCheng` owner, replace it with the `Update-Portable.cmd` from `QGhappycc/Snap.Hutao.AGY` Releases first.
3. **Legacy 7.3 injection components**: If auto-scan does not find your files, copy `Snap.Hutao.Remastered.FullTrust.exe` and matching `UnlockerIsland_*.dll` into `Snap.Hutao.Data\Repository\Snap.ContentDelivery\` and launch again, or run `Prepare-OfflineContentDelivery.py`.

## Launch Error Troubleshooting

> Even after upgrading to `0.1.5.261226`, legacy injection errors may still occur if legacy switches remain enabled in your database/presets, files are missing or stored outside standard paths, or your game version is 7.4+. This portable build does not bundle or download legacy `FullTrust.exe` / `UnlockerIsland_*.dll`.

1. **Scenario 1 (Recommended for 7.3 & 7.4+): Normal Launch + FPS Unlock Only** — Open **Launch Game → Injection Features** (and check any active **Launch Preset**) and disable every legacy toggle except **Unlock Frame Rate** (check **Custom FOV** and **Disable Character Transparency** first). Only the master switch + Unlock Frame Rate (or master switch off) is needed for standalone `genshin-fps-unlock v3.6.1`.
2. **Scenario 2 (7.3 Legacy Injection, Auto-Scan Missed Files)** — Copy `Snap.Hutao.Remastered.FullTrust.exe` and `Snap.Hutao.Remastered.UnlockerIsland_<version>.dll` into `Snap.Hutao.Data\Repository\Snap.ContentDelivery\` and relaunch, or run:
   ```powershell
   python Prepare-OfflineContentDelivery.py --source "<legacy-dir>" --app-dir ".\App" --game-version "7.3.0" --confirm-authorized-source
   ```
3. **Scenario 3 (Offline Snapshot Checksum Failure)** — Delete `App\OfflineContentDelivery` and retry auto-merge, or rerun `Prepare-OfflineContentDelivery.py`.
4. **Scenario 4 (Unsupported Game Version, e.g., 7.4+)** — Upstream public Island DLL updates ended; follow Scenario 1 to keep only FPS unlocking enabled.
5. **Scenario 5 (Missing/Quarantined FPS Unlocker Files)** — Restore `App\FpsUnlocker\UnlockerStub.dll` or `Snap.Hutao.FpsUnlocker.exe` from Windows Security/antivirus quarantine and allowlist them, or run **`Update-Portable.cmd -Force`**.

## Notes

- Binaries are unsigned; SmartScreen may show an unknown publisher warning. Always verify downloads with `SHA256SUMS.txt`.
- Offline 15-locale metadata and 23 static icon categories in the Full package are reused from archived snapshots because the original upstream asset endpoint is offline (HTTP 404).
- `genshin-fps-unlock` is licensed under MIT (`© 34736384`); see `App\FpsUnlocker\LICENSE-genshin-fps-unlock.txt`.

---

# Snap Hutao Remastered 0.1.5.261226 · Windows x64 免安装便携版说明

本便携版基于 **`QGhappycc/Snap.Hutao.AGY`** 的 **`release/0.1.5.261226` 分支**构建（源自归档 `dev` 分支提交 `610bd9fa31`），采用 Windows x64 Native AOT 解包模式，解压即可使用。

## `0.1.5.261226` 核心更新

- **统一帧率默认值与 10–240 FPS 范围（同步自 GPTRefrash `0.2.5.261226`）**：
  - 新配置及缺失对应字段的启动预设，前台目标帧率默认设为 **120 FPS**；已保存的合法设置（如 60、144、165）会原样保留。
  - 前后台 `NumberBox` 输入框（新增 `ValidationMode="InvalidInputOverwritten"`）、悬浮窗两种滑块、启动预设、`FpsUnlockerStateFormatter` 及独立助手 `Snap.Hutao.FpsUnlocker.exe` 统一使用 **10–240 FPS** 范围；旧配置越界值会在读取、保存和应用时自动截断至边界。
  - **后台限帧**默认保持关闭，启用且未设值时默认使用 **10 FPS**。
  - 同步更新全部 **15 种随包语言**的 `ViewPageLaunchGameUnlockFpsDescription` 提示（移除过时的 `-1` 无限制说明），并更新启动页 `TargetFpsTeachingTip` 文案。
- **仓库与更新源对齐**：
  - `Snap.Hutao.Portable.exe`、`Update-Portable.cmd` 及 CI 发布工作流统一切换至 `QGhappycc/Snap.Hutao.AGY`，同时完整保留 `0.1.3` 本机旧版注入组件自动检测与合入能力。
- **延续 `0.1.3` / `0.1.2` / `0.1.1` / `0.1.0` 的改进**：
  - 启动前自动扫描本机常见目录中的旧版 `Snap.ContentDelivery` 组件（`FullTrust.exe` / `UnlockerIsland_*.dll`），经 x64 PE 与 SHA-256 校验后原子合入 `App\OfflineContentDelivery` 并动态生效。
  - 启动报错改为精确列出已开启旧版注入开关的中文引导弹窗，默认停止联网拉取已下线的 `Snap.ContentDelivery`（可设 `SNAP_HUTAO_ALLOW_REMOTE_CONTENT_DELIVERY=1` 显式开启）。
  - 修复 Native AOT 下“设置”页崩溃（`0x80070057`）、内置 `Update-Portable.cmd` 一键更新与启动 2.5 秒更新提示、独立 `34736384/genshin-fps-unlock v3.6.1`（MIT）、跳过首次启动向导，以及移除 `MirrorChyan` 上报和 `AmIBannedAsync` 远程封禁强杀逻辑。

## 安装与升级

1. **首次使用**：将完整包**完整解压**到有写入权限的独立目录，双击 **`Snap.Hutao.Portable.exe`**。
2. **从 `v0.1.0`–`v0.1.3` 升级**：运行根目录 **`Update-Portable.cmd`**（或接受启动时的更新提示），自动下载增量包并保留 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery`。
   - 提示：如果旧版目录中的 `Update-Portable.cmd` 仍指向 `Snap.Hutao.Remastered-Archive` 或旧用户名 `QGhappyChenCheng`，请先用本仓库 Release 提供的 `Update-Portable.cmd` 替换后再运行。
3. **7.3 使用旧版注入组件**：若自动扫描未命中，可将 `Snap.Hutao.Remastered.FullTrust.exe` 与对应版本的 `UnlockerIsland_*.dll` 放入 `Snap.Hutao.Data\Repository\Snap.ContentDelivery\` 后重试启动，或执行根目录 `Prepare-OfflineContentDelivery.py`。

## 启动报错自助排查

> 即使升级到 `0.1.5.261226`，若数据库/启动预设中仍开启了旧版注入开关、本机缺少组件或路径自定义、或游戏版本为 7.4+，仍可能触发中文引导报错。本便携版不包含也不会联网下载旧版 `FullTrust.exe` / `UnlockerIsland_*.dll`。

1. **场景 1（推荐，7.3 与 7.4+ 通用）：仅正常启动游戏并解锁帧率** — 打开 **启动游戏 → 注入功能**（同步检查已启用的**启动预设**），关闭除 **「帧率限制解除」** 外的全部旧版开关（重点排查 **自定义视野 (FOV)** 和 **禁用角色虚化**）。仅保留总开关与帧率限制解除（或直接关闭总开关）即可走独立 `genshin-fps-unlock v3.6.1`。
2. **场景 2（7.3 旧版注入，自动扫描未命中）** — 复制 `Snap.Hutao.Remastered.FullTrust.exe` 与 `Snap.Hutao.Remastered.UnlockerIsland_<版本号>.dll` 到 `Snap.Hutao.Data\Repository\Snap.ContentDelivery\` 后重启启动流程，或执行：
   ```powershell
   python Prepare-OfflineContentDelivery.py --source "<旧组件目录>" --app-dir ".\App" --game-version "7.3.0" --confirm-authorized-source
   ```
3. **场景 3（离线注入快照校验失败）** — 删除 `App\OfflineContentDelivery` 后重试自动合入，或重新运行 `Prepare-OfflineContentDelivery.py`。
4. **场景 4（当前游戏版本不受旧版注入支持，如 7.4+）** — 上游公开 Island DLL 已停更，按场景 1 仅保留帧率限制解除即可。
5. **场景 5（独立帧率解锁器组件缺失/被拦截）** — 在 Windows 安全中心/杀毒软件中恢复并信任 `App\FpsUnlocker\UnlockerStub.dll` 或 `Snap.Hutao.FpsUnlocker.exe`，或运行 **`Update-Portable.cmd -Force`** 补全。

## 已知说明

- 本构建未进行代码签名，Windows SmartScreen 可能提示未知发布者，请使用 `SHA256SUMS.txt` 校验文件哈希。
- 原上游在线资源服务已下线（HTTP 404），完整包内置的 15 种语言元数据与 23 类静态图标复用自归档快照。
- `genshin-fps-unlock` 遵循 MIT 许可证（版权归 `34736384`），详见 `App\FpsUnlocker\LICENSE-genshin-fps-unlock.txt`。
