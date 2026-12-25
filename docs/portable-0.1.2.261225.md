# Snap Hutao Remastered 0.1.2.261225 · Windows x64 免安装便携版

本便携版基于 `QGhappyChenCheng/Snap.Hutao.Remastered-Archive` 的 `release/0.1.2.261225` 分支构建（源自归档 `dev` 分支 `610bd9fa31`），面向 Windows x64，无需安装，解压即可使用。

## 0.1.2.261225 重点更新

### 1. 修复打开“设置”页面直接崩溃（`0x80070057`）

- 修复了 `SettingPage.xaml` 中“静态与离线资源”下的两个下拉框（图片质量、包体选项）直接将 `ImmutableArray` 绑定到 `ItemsSource` 导致的 Native AOT 运行时异常（`System.ArgumentException: 参数错误。(0x80070057)`）。
- 现已统一改为与全项目一致的 `ItemsSourceHelper.Create(...)` 托管转换，并改用 `LiquidGlassComboBox` + `SizeRestrictedContentControl` 与设置页其余控件保持一致。
- CI 构建流程新增 `Test-ViewModelBindingDeclarations.ps1` 与 `Test-XamlCollectionBoundaries.ps1` 自动校验，防止后续版本再次出现同类回归。

### 2. 新增直连仓库 Release 的一键更新脚本与启动检查

- **内置 `Update-Portable.cmd`**：双击运行即可直连本仓库 GitHub Releases（`QGhappyChenCheng/Snap.Hutao.Remastered-Archive`）检查最新版本，自动校验 `SHA256SUMS.txt`、安全退出当前目录进程、原子替换 `App` 并**完整保留 `Snap.Hutao.Data`（以及 `App\OfflineContentDelivery`）**，支持失败自动回滚。
- **增量更新包支持**：若本地已包含离线元数据包与静态图标资源，更新脚本会自动选择轻量 **`Portable-Update`** 更新包（保留本地 `BundledMetadata` / `BundledImages`）；否则自动下载 **`Portable-Full`** 完整包。
- **启动器更新提示**：`Snap.Hutao.Portable.exe` 启动时会以 2.5 秒超时快速检测最新 Release tag（零阻塞、离线自动忽略）；检测到新版本时弹窗询问是否立即启动 `Update-Portable.cmd`。如需跳过检测，可传参 `--skip-update-check` 或设置环境变量 `SNAP_HUTAO_SKIP_UPDATE_CHECK=1`。
- 常用命令行参数：`Update-Portable.cmd -CheckOnly`（仅检查不下载）、`-Force`（强制重装当前版本）、`-Full`（强制下载完整包）、`-NoLaunch`（更新后不自动启动）、`-NonInteractive`（无交互确认）。

## 延续 0.1.1.261224 / 0.1.0.261224 的功能

- **独立替换“帧率限制解除”为开源 [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock)（v3.6.1，MIT 许可证）**，包含由源码实时编译的 `App\FpsUnlocker\UnlockerStub.dll` 与独立助手 `App\FpsUnlocker\Snap.Hutao.FpsUnlocker.exe`（支持 **10–1000 FPS** 及后台帧率热切换）。
- **风险隔离**：自定义视野（FOV）与禁用角色虚化默认关闭；仅开启帧率限制解除时完全不加载 `FullTrust.exe`、`Snap.ContentDelivery` 或 `UnlockerIsland_*.dll`；同时开启其他注入功能时，`GameIslandInterop` 会强制关闭 Island 内置帧率修改。
- **跳过首次启动向导与资源管理**：直接进入主界面，并在 **设置 → 存储空间 → 静态与离线资源** 中集中管理随包图片、离线元数据（15 种语言）及缺失分类下载。
- **去云控与离线兼容**：移除 `MirrorChyan` 启动统计上报与 `AmIBannedAsync` 远程封禁强杀逻辑，便携版关闭旧版更新弹窗，保留 `BundledMetadata` 离线回退与 `OfflineContentDelivery` 离线快照模式。

## 使用方法

1. 将压缩包**完整解压**到一个你有写入权限的独立文件夹（**不要**放在 `C:\Program Files` 等受保护目录，也不要只拖出单个 EXE）。
2. 双击运行 **`Snap.Hutao.Portable.exe`**。
3. 后续有新版本发布时，可直接接受启动弹窗提示，或手动双击目录内的 **`Update-Portable.cmd`** 更新到最新版本。
4. 个人配置、数据库与登录状态保存在同目录 **`Snap.Hutao.Data`** 文件夹中；备份或迁移时先退出程序再整体复制（请注意保密）。

## 已知说明

- 本构建未进行代码签名，Windows SmartScreen 可能提示“未知发布者”，可结合 `SHA256SUMS.txt` 核对文件完整性。
- 原上游在线资源服务已下线（HTTP 404），`Portable-Full` 包内随附的 15 种语言元数据与 23 类静态图标资源复用自本仓库 `v0.1.0.261224` 归档快照。
- `genshin-fps-unlock` 遵循 MIT 许可证，版权归 `34736384` 所有，原文见 `App\FpsUnlocker\LICENSE-genshin-fps-unlock.txt`。
