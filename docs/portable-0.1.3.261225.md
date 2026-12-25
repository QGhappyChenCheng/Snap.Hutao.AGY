# Snap Hutao Remastered 0.1.3.261225 · Windows x64 免安装便携版

本便携版基于 `QGhappyChenCheng/Snap.Hutao.Remastered-Archive` 的 `release/0.1.3.261225` 分支构建（源自归档 `dev` 分支 `610bd9fa31`），面向 Windows x64，无需安装，解压即可使用。

## 0.1.3.261225 重点更新

### 1. 本机旧版注入组件自动检测与合入（`Snap.ContentDelivery`）

- 在启用除“帧率限制解除”外的旧版 Island 注入功能时，程序会在启动游戏前**自动扫描本机常见胡桃目录**（当前与历史 `DataDirectory\Repository\Snap.ContentDelivery`、`Documents\Hutao*`、`%LOCALAPPDATA%\SnapHutaoRemastered`、`%LOCALAPPDATA%\Packages\*Hutao*` 以及便携版同级兄弟目录），对发现的 `Snap.Hutao.Remastered.FullTrust.exe` 与 `Snap.Hutao.Remastered.UnlockerIsland_<ver>.dll` 进行 **x64 PE 架构校验 + SHA-256 校验**，并以原子方式合入 `App\OfflineContentDelivery`（自动生成 `SHA256SUMS.txt`）。
- **`OfflineContentDelivery.IsEnabled` 改为动态判定**：运行中完成合入后无需重启软件即可立即生效；若未检测到任何有效组件，绝不创建空目录。
- **`Update-Portable.cmd` 同步集成自动检测合入**：升级替换 `App` 后会自动扫描并合入本机旧版组件，且不会影响更新主流程。

### 2. 全面替换为中文功能引导报错

- 启动游戏时若因旧版注入组件缺失、快照校验失败、游戏版本冲突/不支持（如 7.4 及以上版本无对应旧版 Island DLL）或独立帧率解锁器缺失导致启动失败，**不再直接弹出英文 `GitRepositoryException` / `LibGit2SharpException` 堆栈**。
- 改为清晰的中文弹窗引导：**精确列出当前已开启的旧版注入开关名称**、本地已检测到的版本，并给出“仅保留总开关与「帧率限制解除」使用内置 `genshin-fps-unlock`”或“导入旧版组件”的明确步骤。
- 默认情况下，便携版不再尝试联网拉取已转私有/下线的 `Snap.ContentDelivery` 仓库（如需强制尝试远端同步，可显式设置环境变量 `SNAP_HUTAO_ALLOW_REMOTE_CONTENT_DELIVERY=1`）。

## 延续 0.1.2 / 0.1.1 / 0.1.0 的功能

- **修复打开“设置”页崩溃（`0x80070057`）**：`SettingPage.xaml` 两个资源选项下拉框统一使用 `ItemsSourceHelper.Create(...)` 与 `LiquidGlassComboBox`，CI 持续校验 AOT 绑定边界。
- **内置 `Update-Portable.cmd` 一键更新脚本与启动更新提示**：自动校验 `SHA256SUMS.txt`、原子替换 `App`、保留 `Snap.Hutao.Data` 与 `App\OfflineContentDelivery`；已有离线资源时自动选用轻量增量更新包。
- **独立替换“帧率限制解除”为开源 [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock)（v3.6.1，MIT 许可证）**：支持 **10–1000 FPS** 及后台帧率热切换；仅开帧率解锁时完全不加载 `FullTrust.exe`、`Snap.ContentDelivery` 或 `UnlockerIsland_*.dll`。
- **跳过首次启动向导 & 去云控与离线兼容**：直接进入主界面，在 **设置 → 存储空间 → 静态与离线资源** 管理随包资源；移除 `MirrorChyan` 启动统计与 `AmIBannedAsync` 远程封禁强杀逻辑，随附 15 种语言元数据包与 23 类静态图标资源。

## 使用方法

1. **首次使用**：将完整包**完整解压**到有写入权限的独立文件夹，双击 **`Snap.Hutao.Portable.exe`**。
2. **从旧版升级**：直接运行根目录 **`Update-Portable.cmd`**（或接受启动时的更新弹窗提示），会自动下载轻量增量更新包并保留 `Snap.Hutao.Data`。
3. 如需在 7.3 版本继续使用除帧率解除外的旧版注入功能，可将旧版 `Snap.Hutao.Remastered.FullTrust.exe` 与对应版本 `UnlockerIsland_*.dll` 放入 `Snap.Hutao.Data\Repository\Snap.ContentDelivery`（或使用根目录 `Prepare-OfflineContentDelivery.py` 导入），启动游戏时会自动检测校验并合入。

## 更新后仍可能遇到“启动游戏报错”的原因与自助修复

> **重要说明**：即使更新到 `0.1.3.261225`，**仍有可能遇到旧版注入相关的启动报错**。原因在于原上游 `Snap.ContentDelivery` 仓库已转私有/下线，本便携版不包含也不会联网下载旧版 `FullTrust.exe` / `UnlockerIsland_*.dll`；自动检测合入只能抓取本机常见目录中**已经存在**的合法旧版组件。若本机从未安装过旧版胡桃、文件放在非默认自定义路径、文件损坏或游戏版本不匹配（如升级至 7.4+），或者沿用了旧版 `Userdata.db` / 启动预设里已开启的旧版注入开关，仍会触发对应的中文引导报错。

请按报错提示对照以下场景自助修复：

1. **场景 1（推荐，7.3 与 7.4+ 通用）：仅需正常启动游戏 + 解锁帧率**
   - 对照报错弹窗列出的开关名，进入 **启动游戏 → 注入功能**（如果使用了**启动预设**，请一并编辑预设），关闭除 **「帧率限制解除」** 外的全部旧版注入开关（重点检查：**自定义视野 (FOV)**、**禁用角色虚化** 及下方列表开关）。
   - 仅保留 **注入总开关 + 帧率限制解除**（或直接关闭注入总开关），即可使用内置 `genshin-fps-unlock v3.6.1` 正常启动，完全不需要 `Snap.ContentDelivery`。
2. **场景 2（7.3 版本继续使用旧版注入功能，但自动扫描未找到文件）**
   - 将你本机留存的 `Snap.Hutao.Remastered.FullTrust.exe` 与对应游戏版本的 `Snap.Hutao.Remastered.UnlockerIsland_<版本号>.dll` 复制到 `Snap.Hutao.Data\Repository\Snap.ContentDelivery\` 后重新点击启动（程序会自动校验并合入）。
   - 或在根目录手动执行导入脚本：
     ```powershell
     python Prepare-OfflineContentDelivery.py --source "<旧组件目录>" --app-dir ".\App" --game-version "7.3.0" --confirm-authorized-source
     ```
3. **场景 3（提示“离线注入快照校验失败”）**
   - 删除损坏的 `App\OfflineContentDelivery` 目录后重新点击启动，让程序重新执行本机自动检测合入；或使用上方 `Prepare-OfflineContentDelivery.py` 重新生成校验清单。
4. **场景 4（提示“旧版注入不支持当前游戏版本”，如 7.4+）**
   - 原上游已停止公开更新，7.4 及以上版本已无对应旧版 Island DLL，仅「帧率限制解除」会随 `genshin-fps-unlock` 接力更新；按**场景 1**关闭其余旧版注入开关即可。
5. **场景 5（提示“独立帧率解锁器组件缺失”或加载异常）**
   - 检查 Windows 安全中心 / 杀毒软件是否误报隔离了 `App\FpsUnlocker\UnlockerStub.dll` 或 `Snap.Hutao.FpsUnlocker.exe`（若已隔离请恢复并添加信任）。
   - 或在根目录运行 **`Update-Portable.cmd -Force`** 重新校验补全组件。

## 已知说明

- 本构建未进行代码签名，Windows SmartScreen 可能提示“未知发布者”，请结合 `SHA256SUMS.txt` 校验文件完整性。
- 原上游在线资源服务已下线（HTTP 404），`Portable-Full` 包内随附的 15 种语言元数据与 23 类静态图标资源复用自本仓库 `v0.1.0.261224` 归档快照。
- `genshin-fps-unlock` 遵循 MIT 许可证，版权归 `34736384` 所有，原文见 `App\FpsUnlocker\LICENSE-genshin-fps-unlock.txt`。
