# Sony Media Go on Windows 11: System file handles grew only with UAC virtualization on in a single-PC test

[日本語で読む](README.ja.md) · [Measurements (CSV)](measurements.csv) · [Launcher notes](LAUNCHER.md)

If **System (PID 4)** keeps accumulating handles while Media Go is open, the player's own handle count may not tell the whole story. In one session, a subset of System file handles grew by **488**, stopped growing when we turned off virtualization for Media Go alone, and grew by **198** when we turned it back on.

This is a reproducible pattern on **one PC**, not a confirmed Windows defect. We welcome independent observations, including negative results. No installer or binary is provided.

## What changed

Windows 11 25H2, build 26200.10251, 64-bit OS; Sony Media Go 3.2 Build 191 (32-bit), running without elevation. Folder watching was off. Measurements were taken on 2026-12-18. Windows-wide UAC and virtualization policy stayed enabled throughout.

| Phase | Media Go virtualization | Seconds | Net handles | Net / second |
|:--|:--|--:|--:|--:|
| A1 | On | 41.584 | +488 | 11.74 |
| B | Off | 132.298 | 0 | 0.00 |
| A2 | Back on | 20.763 | +198 | 9.54 |
| C | Off (fresh launch) | 62.255 | 0 | 0.00 |

**A1 → B → A2** used the same running player. Only the player's virtualization flag was deliberately switched. Phase B included muted playback, so the workloads were not identical. **C** was a separate launch via a local helper. Seven samples during C all showed **603,760** matching handles; the same count was seen before launch and after normal exit. The helper did not reclaim previously accumulated handles.

## How we counted

We took system handle snapshots with `NtQuerySystemInformation` (class 64) and mapped object types with `NtQueryObject`. We counted entries with owner PID 4, type `File`, granted access `0x100001`, handle attributes 0 and creator backtrace index 0. Each row is **last count minus first count** over its own interval, not a cumulative total or a count of new handle creations. Rates are rounded to two decimals.

We checked the identity of the player and read its elevation and virtualization flags. We toggled `TokenVirtualizationEnabled` on that player only. This is Windows' legacy file/registry redirection feature, not CPU virtualization or a request for administrator access.

The filter is **not unique to Media Go**. It does not identify the underlying files or prove which component owns a leak. A flat count can hide turnover. We did not establish long-term behavior, a specific Windows update as the cause, or the same effect in other applications.

## Can you compare?

1. If you already use Media Go, note your Windows version/build, player version and whether it is playing or idle. No need to install old software or change security settings.
2. In Task Manager → Details, observe **Handles** for **System** before, during and after a short normal session. Note elapsed time and, if visible, the **UAC virtualization** status of MediaGo.exe. System totals are a rough screen, **not** the filtered count above.
3. Share just those numbers and conditions in an issue. A stable count is useful too. Do not post full logs, file paths, usernames, screenshots of your library or memory dumps. Stop if the PC is under pressure; do not close System handles.

[Optional source-only workaround and limitations](LAUNCHER.md). The report stands on its own; no workaround is needed to contribute.

## Background and credits

Microsoft: [UAC and legacy write redirection](https://learn.microsoft.com/en-us/windows/win32/dxtecharts/user-account-control-for-game-developers) · [Token information classes](https://learn.microsoft.com/en-us/windows/win32/api/winnt/ne-winnt-token_information_class). These describe mechanisms, not confirmation of this issue.

Independent user investigation with OpenAI Codex assisting in measurement, launcher development and writing. Not an official Sony or Microsoft publication.
