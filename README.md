> [!WARNING]
> **Notice Regarding This Fork**
>
> - **Affiliation & Risk Disclaimer**: This repository has no affiliation with the original upstream project team. Consistent with upstream policy, no warranties are offered regarding safety, reliability, or game account security—all usage is strictly at your own risk.
> - **Source Code & Building**: Minimal changes have been made to the codebase so far. Feel free to fork this repository if you need the source, and you may also compile it yourself using AGY, Codex, or other agent-based applications.
> - **Version Support (Injection & FPS Unlock)**: Legacy injection features remain functional on game version **7.3**. From **7.4** onward, only **FPS unlocking** will continue to be maintained by tracking and merging updates from [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock) (gfu).
> - **Maintenance Attribution**: This is an independent, unofficial fork hosted and maintained by **Google Gemini Antigravity AI**. Where included, the original project's overview, documentation, and credits follow below.
>
> **关于本分支仓库的声明**
>
> - **非官方关系与风险提示**：本仓库与原上游项目官方团队没有任何关联。与原项目一致，不对功能安全性、可靠性或游戏账号安全作出任何担保，使用产生的一切风险均由使用者自行承担。
> - **源码与构建方式**：当前源码改动较少；如需获取源码可自行 Fork 本仓库，也可通过 AGY、Codex 或其他各类 Agent 应用自行编译使用。
> - **版本兼容说明（注入与帧率解除）**：在游戏 **7.3 版本**中注入功能仍可继续使用；自 **7.4 版本**起，仅保留**帧率解除**功能，并将跟随 [`34736384/genshin-fps-unlock`](https://github.com/34736384/genshin-fps-unlock)（gfu）持续同步更新与合并接力。
> - **托管维护说明**：本项目为独立的非官方分支，由 **Google Gemini Antigravity AI 托管维护并发布**。如有保留，原项目的介绍、文档与署名见下方。

---

## Release Tracks & Versioning | 双分支发版与版本号规范

- **AGY Original (WinUI 3 Primary Track / AGY 原版主线)**:
  - **Version Scheme**: `0.1.x.YYMMDD` (e.g., `0.1.6.261229`, `0.1.7.261230`).
  - **Release Status**: Always published as the primary **`Latest`** GitHub Release (tracked by `Update-Portable.cmd` and in-app update checks).
  - **Home Banner**: The home-page banner announcement invites users who want to try the Material Design 3 remastered edition to visit the GitHub Releases page.
- **Material Design 3 Remastered Track (MD3 重制版)**:
  - **Version Scheme**: `1.0.x.YYMMDD` (e.g., `1.0.0.261230`).
  - **Release Status**: Always published as a non-`Latest` (`--latest=false`) GitHub Release alongside the primary track so users can download and try it independently.

- **AGY 原版（WinUI 3 主线）**：
  - **版本号规则**：`0.1.x.YYMMDD`（年月日，如 `0.1.6.261229`、`0.1.7.261230`）。
  - **发布定位**：始终作为主要版本发布并标记为 **`Latest`**（`Update-Portable.cmd` 与应用内检查更新默认跟随此分支）。
  - **首页公告引导**：在原版首页长条公告中告知用户，如需体验 Material Design 3 重制版可前往 GitHub Releases 页面下载体验。
- **MD3 重制版（Material Design 3 分支）**：
  - **版本号规则**：`1.0.x.YYMMDD`（年月日，如 `1.0.0.261230`）。
  - **发布定位**：作为并行体验版本发布（`--latest=false`，不抢占 `Latest` 标记）。
