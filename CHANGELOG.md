## v1.0.0.261230 — Hutao Material Disign 3 重制版（非 Latest）

- **【🎨重制】** 彻底采用 **Material Design 3** 设计规范重构 UI，全面移除 `WinUI.LiquidGlass` 与 `WinUI.Composition.Hlsl` 依赖及 20 个旧材质/预览窗口文件，70+ XAML 视图回归纯原生 WinUI 3 控件。
- **【🎉新增】** 纯 C# 动态取色引擎（`M3HctColorEngine`）+ 10 套主题种子色预设（胡桃绯红、跟随系统主题色、跟随当前壁纸取色、七元素色）+ **壁纸色调融合**与**可见度平衡滑块（55%–95%，默认 74%）**，完整保留 **Bing 每日壁纸 / 官方背景 / 自定义单张图片与文件夹**，通过极端纯白/纯黑壁纸叠加对比度测试（≥ 4.5:1）。
- **【✨优化】** 落地 MD3 五级 `SurfaceContainer` 色调层级、Shape 圆角体系（`16/12/20/28px`）、Type Scale（保留 `MiSans` + `Cascadia Mono`）、48×28 MD3 `ToggleSwitch`、`Filled/Tonal/Outlined/Text/Icon` 胶囊按钮、Rounded `ContentFrame` 画布及胶囊化顶栏状态按钮。
- **【💾备份】** 重构前原版 WinUI 3（`0.1.6.261229` @ `79719bc5d`）已永久备份至分支 `winui-backup-0.1.6.261229` 与标签 `backup-winui-0.1.6.261229`，`v0.1.6.261229` 仍保持为 `Latest`。

---

## v1.19.5 版本更新说明：

- **【🎉新增】** 支持 Unpackaged 模式 — 程序脱离 MSIX 可直接通过 .exe 运行  
- **【🎉新增】** 支持非 MSIX 安装版的自动更新（Inno Setup 安装器）  
- **【🎉新增】** 颂愿记录（千星奇域）云存储同步完善  
- **【🎉新增】** 切换账号后活动日历联动切换显示 #107  
- **【🎉新增】** 兼容所有 UIGF 版本导入/导出  

- **【✨优化】** 启动速度优化 — Release 跳过预构建校验、分阶段初始化  
- **【✨优化】** Cake 构建系统重构 — 统一 MSIX + Installer 构建，自动移除 onnxruntime.dll  
- **【✨优化】** 移除祈愿页面 Code-Behind 代码  
- **【✨优化】** 无插件时修改使用的图标  
- **【✨优化】** 移除不需要的静态资源（LoadingPic 等）  

- **【🔨修复】** Loopback 解锁实现错误  
- **【🔨修复】** 切换账号后抽数合并显示异常 #150  
- **【🔨修复】** Unpackaged 模式下无法以管理员身份重启  
- **【🔨修复】** 某些情况下第二个实例未正常退出  
- **【🔨修复】** 胡桃通行证 Token 刷新不重试  
- **【🔨修复】** 启动失败时提示报错信息  
- **【🔨修复】** 本地化字段命名错误  

---

## 1.19.5 Version Update

- **【🎉New】** Unpackaged mode support — Run directly via .exe without MSIX packaging  
- **【🎉New】** Auto-update for non-MSIX installations (Inno Setup installer)  
- **【🎉New】** Beyond Gacha Log (Thousand-Star Realm) cloud storage sync improvements  
- **【🎉New】** Activity calendar display switches with account selection #107  
- **【🎉New】** Full UIGF version compatibility for import/export  

- **【✨Optimization】** Startup speed optimization — Skip pre-build validation in Release, phased initialization  
- **【✨Optimization】** Cake build system refactoring — Unified MSIX + Installer build, auto-remove onnxruntime.dll  
- **【✨Optimization】** Remove code-behind from gacha wish page  
- **【✨Optimization】** Update icon when no plugins are loaded  
- **【✨Optimization】** Remove unused static resources (LoadingPic, etc.)  

- **【🔨Fix】** Loopback unlock implementation error  
- **【🔨Fix】** Gacha total pulls display anomaly after switching accounts #150  
- **【🔨Fix】** Unable to restart as administrator in Unpackaged mode  
- **【🔨Fix】** Second instance not exiting properly in certain cases  
- **【🔨Fix】** Hutao Passport token refresh not retrying  
- **【🔨Fix】** Error message now shown when startup fails  
- **【🔨Fix】** Incorrect localization field names  

---

> 建议使用 Snap.Hutao.Remastered.Deployment 自动更新工具进行安装  
> We recommend using Snap.Hutao.Remastered.Deployment for automatic installation  
