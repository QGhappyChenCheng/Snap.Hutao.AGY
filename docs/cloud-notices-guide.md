# Cloud Notice Push Guide | 云端公告推送指南

## 中文说明

只需编辑 `main` 分支的 [`res/notices.json`](../res/notices.json) 并提交（**不要加 `[skip ci]`**），GitHub Actions 会自动校验 JSON 并部署至 GitHub Pages：

- 首选源（GitHub Pages）：`https://qghappycc.github.io/Snap.Hutao.AGY/notices.json`
- 备用源（Raw）：`https://raw.githubusercontent.com/QGhappycc/Snap.Hutao.AGY/main/res/notices.json`
- 备用源（jsDelivr）：`https://cdn.jsdelivr.net/gh/QGhappycc/Snap.Hutao.AGY@main/res/notices.json`

### 字段说明（`notices` 数组）

| 字段 | 必填 | 说明 |
| :--- | :--- | :--- |
| `id` | 是 | 唯一正整数 ID（建议 `YYYYMMDDNN`）。修改文案想让已关闭旧公告的用户重新看到时，请使用更大的新 `id`。 |
| `enabled` | 否 | `true` / `false`，默认 `true`。设为 `false` 可一键下线该条公告。 |
| `scope` | 否 | `"all"`（全版本广播）/ `"primary"`（仅原版）/ `"md3"`（仅 MD3 重制版），默认 `"all"`。 |
| `severity` | 否 | `"info"`（默认，可关闭）/ `"success"`（可关闭）/ `"warning"`（高亮不可关闭）/ `"error"`（醒目不可关闭）。 |
| `unixTime` | 是 | 展示用的 Unix 时间戳（秒）。 |
| `title` | 是 | 公告标题。 |
| `content` | 是 | 公告正文。 |
| `link` | 否 | 详情跳转链接。 |
| `minVersion` / `maxVersion` | 否 | 按版本号定向投放（如 `"0.1.8.261231"`），留空/`null` 表示不限。 |
| `startTime` / `endTime` | 否 | 生效/过期时间（支持 Unix 秒数或 ISO-8601 字符串，如 `"2027-01-05T00:00:00+08:00"`；也兼容 `expiresAt`）。 |

> 兼容性提示：请保留顶层 `primary` 与 `md3` 对象，以便 `v0.1.8.261231` 和 `v1.0.100.261231` 继续正常读取。

### 示例：追加一条全版本紧急公告

```json
{
  "id": 2027010201,
  "enabled": true,
  "scope": "all",
  "severity": "warning",
  "unixTime": 1798777600,
  "title": "临时维护提示",
  "content": "当前部分数据源维护中，预计今日恢复。",
  "link": "https://github.com/QGhappycc/Snap.Hutao.AGY/releases",
  "minVersion": null,
  "maxVersion": null,
  "startTime": null,
  "endTime": "2027-01-03T00:00:00+08:00"
}
```

---

## English Guide

Edit [`res/notices.json`](../res/notices.json) on `main` and commit **without `[skip ci]`**. GitHub Actions validates the JSON and deploys it to GitHub Pages (`https://qghappycc.github.io/Snap.Hutao.AGY/notices.json`), with `raw.githubusercontent.com` and `cdn.jsdelivr.net` as automatic fallbacks.

- Supports multiple concurrent entries in `notices[]`.
- `scope`: `"all"` (broadcast), `"primary"`, or `"md3"`.
- `severity`: `"info"` / `"success"` (dismissible) or `"warning"` / `"error"` (pinned/non-dismissible).
- Optional targeting & scheduling: `enabled`, `minVersion`, `maxVersion`, `startTime`, `endTime` (or `expiresAt`), accepting Unix seconds or ISO-8601 timestamps.
- Keep top-level `primary` and `md3` objects intact for backward compatibility with `v0.1.8.261231` and `v1.0.100.261231`.
