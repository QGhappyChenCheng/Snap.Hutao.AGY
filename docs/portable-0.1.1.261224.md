# Snap Hutao Remastered 0.1.1.261224 · Windows x64 免安装便携版

本便携版基于 `QGhappyChenCheng/Snap.Hutao.Remastered-Archive` 的 `release/0.1.1.261224` 分支构建（源自归档 `dev` 分支 `610bd9fa31`），面向 Windows x64，无需安装，解压即可使用。

## 0.1.1.261224 重点更新：独立替换“帧率限制解除”

- **整体替换为开源项目 [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock)（v3.6.1，MIT 许可证）**，包含由源码实时编译的 `App\FpsUnlocker\UnlockerStub.dll` 与独立轻量助手 `App\FpsUnlocker\Snap.Hutao.FpsUnlocker.exe`（附带 `LICENSE-genshin-fps-unlock.txt`）。
- **风险隔离设计**：
  - 将“自定义视野（FOV）”与“禁用角色虚化”默认值调整为 **关闭**，避免打开注入面板后误带出非帧率注入功能。
  - **仅开启“帧率限制解除”且关闭其他注入功能时**：程序会直接正常启动游戏，**完全不加载 `FullTrust.exe`、`Snap.ContentDelivery` 或 `UnlockerIsland_*.dll`**，仅由独立的 `genshin-fps-unlock` 机制（`WH_GETMESSAGE` + 共享内存）解锁帧率（支持 **10–1000 FPS** 及后台帧率热切换）。
  - **同时开启其他注入功能时**：其余功能仍沿用原 Island 注入机制；此时 `GameIslandInterop` 会强制关闭 Island 内的帧率修改（避免与 `genshin-fps-unlock` 冲突），帧率限制解除依然统一交由 `genshin-fps-unlock` 负责。
- 若胡桃本体未以管理员权限启动，开启帧率限制解除时仅需对 `Snap.Hutao.FpsUnlocker.exe` 提权一次（取消 UAC 仅弹窗提示，不会终止游戏进程）。

## 使用方法

1. 将压缩包**完整解压**到一个你有写入权限的独立文件夹（**不要**放在 `C:\Program Files` 等受保护目录，也不要只拖出单个 EXE）。
2. 双击运行 **`Snap.Hutao.Portable.exe`**。
3. 首次启动会自动在同目录创建 **`Snap.Hutao.Data`** 用于保存全部个人配置、数据库和登录状态。
4. 迁移或备份时，请先完全退出程序，再一并复制整个文件夹（或保留 `Snap.Hutao.Data`）。`Snap.Hutao.Data` 可能包含账号信息，请勿随意分享。

## 跳过启动向导与资源管理

- **首次启动直接进入主界面**：已跳过 `GuideWindow` 全部向导步骤及启动前的静态资源下载拦截，并在启动时自动将安装包内随附的静态图片分类标记为已就绪。
- **资源下载状态已移至设置页**：打开 **设置 → 存储空间 → 静态与离线资源**，即可查看随包图片、离线元数据包（15 种语言）、各分类就绪/待下载状态、质量/包体选项，并支持直接下载缺失资源、取消下载与实时进度卡片。
- **重置图片资源不再跳转向导**：直接清理可写缓存并刷新状态（保留随包内置资源标记），不会再重启退回启动向导。

## 去云控与已知说明

- **移除 `MirrorChyan` 静默启动统计上报**（`AppActivation.cs`）。
- **移除注入运行期间 `AmIBannedAsync` 远程封禁检测及 `Process.Kill()` 强杀逻辑**（`GameIslandInterop.cs`）。
- **便携/解包版自动关闭更新检查提示**（`UpdateService.cs`）。
- **优先读取本地预置元数据包**（`HttpMetadataBundleSource.cs`）。
- **集成 `OfflineContentDelivery` 离线快照模式**（仅在启用除帧率外的其他旧版 Island 注入功能时使用）。
- 本构建未进行代码签名，Windows SmartScreen 可能提示“未知发布者”，可结合 `SHA256SUMS.txt` 校验文件完整性。
- `genshin-fps-unlock` 遵循 MIT 许可证，版权归 `34736384` 所有，原文见 `App\FpsUnlocker\LICENSE-genshin-fps-unlock.txt`。
