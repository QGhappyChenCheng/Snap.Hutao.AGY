# Snap Hutao Remastered 0.1.0.261224 · Windows x64 免安装便携版

本便携版基于 `QGhappyChenCheng/Snap.Hutao.Remastered-Archive` 的 `dev` 分支（原上游最后提交 `610bd9fa31`）构建，面向 Windows x64，无需安装，解压即可使用。

## 使用方法

1. 将压缩包完整解压到一个你有写入权限的独立文件夹（**不要**放在 `C:\Program Files` 等受保护目录，也不要只拖出单个 EXE）。
2. 双击运行 **`Snap.Hutao.Portable.exe`**。
3. 首次启动会自动在同目录创建 **`Snap.Hutao.Data`** 用于保存全部个人配置、数据库和登录状态。
4. 迁移或备份时，请先完全退出程序，再一并复制整个文件夹（或保留 `Snap.Hutao.Data`）。`Snap.Hutao.Data` 可能包含账号信息，请勿随意分享。

> 如直接双击 `App\Snap.Hutao.Remastered.exe`，程序会使用系统默认 `%LocalAppData%\SnapHutaoRemastered` 目录，与便携启动器的数据分开。

## 版本与兼容性说明

- 便携版运行显示版本号：**`0.1.0.261224`**（因 Windows PE / MSIX 清单修订号字段上限为 `65535`，底层清单 `Package.appxmanifest` 与启动器 PE 文件版本保持兼容值，插件宿主版本检查保持 `2.1.0`）。
- 完整版（`Portable-Full`）与轻量版（`Portable-Lite`）的区别：
  - **Portable-Full**：预置全部可公开获取的 **15 种语言 Proto 元数据包**（`App\BundledMetadata\<locale>\GenshinMetadata.hutaobin`）以及 **24 类静态图标/图片资源包**（`App\BundledImages\manifest.json`），首次启动无需联网下载图片包。
  - **Portable-Lite**：预置全部 **15 种语言 Proto 元数据包**，图片资源按需联网加载，体积更小。

## 跳过启动向导与资源管理

- **首次启动直接进入主界面**：已跳过 `GuideWindow` 全部向导步骤及启动前的静态资源下载拦截，并在启动时自动将安装包内随附的静态图片分类标记为已就绪。
- **资源下载状态已移至设置页**：打开 **设置 → 存储空间 → 静态与离线资源**，即可查看：
  - 内置图片资源数量与版本（`BundledImages`）
  - 内置离线元数据包语言数与体积（`BundledMetadata`）
  - 当前各分类就绪 / 已下载 / 待下载状态
  - 图片资源质量、包体偏好，以及**下载缺失资源 / 取消下载**实时进度卡片
- **重置图片资源不再跳转向导**：点击“重置图片资源”后会直接清理可写缓存并刷新状态（保留随包内置资源标记），不会再重启退回启动向导。

## 去云控与改动说明

- **移除 `MirrorChyan` 静默启动统计上报**（`AppActivation.cs`）。
- **移除注入运行期间 `AmIBannedAsync` 远程封禁检测及 `Process.Kill()` 强杀逻辑**（`GameIslandInterop.cs`）。
- **便携/解包版自动关闭更新检查提示**（`UpdateService.cs`），避免将 `0.1.0.261224` 误判为旧版本提示覆盖更新。
- **优先读取本地预置元数据包**（`HttpMetadataBundleSource.cs`），本地已有或离线无网络时可正常加载元数据。
- **集成 `OfflineContentDelivery` 离线快照模式**：当 `App\OfflineContentDelivery` 存在或设置了 `SNAP_HUTAO_OFFLINE_CONTENT_DELIVERY=1` 时，启动注入仅校验并使用本地快照，不发起仓库同步请求。

## 关于 `Snap.ContentDelivery`（注入组件）的说明

原上游 `Snap.ContentDelivery` 仓库目前已转私有/不可匿名访问（GitHub 返回 404，Gitcode/CTCC 镜像返回 401），本公开构建**不包含** `Snap.Hutao.Remastered.FullTrust.exe` 或 `Snap.Hutao.Remastered.UnlockerIsland_*.dll`。如你拥有与当前游戏版本匹配的可信/获准组件，可使用附带的 `scripts/Prepare-OfflineContentDelivery.py`（或目录中的 `Prepare-OfflineContentDelivery.py`）将快照放入 `App\OfflineContentDelivery` 中。

本构建未进行代码签名，Windows SmartScreen 可能提示“未知发布者”，可结合 `SHA256SUMS.txt` 校验文件完整性。
