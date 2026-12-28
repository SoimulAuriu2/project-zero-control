# Changelog

All notable changes to **Project Zero Control** are documented in this file. Every released version is listed individually from newest to oldest.

## [1.6.1] - 2026-12-28

### Fixed
- **Startup crash handling:** Added global exception guards and safer startup initialization in `App.xaml.cs` and `MainWindow.xaml.cs`.
- **Self-update safety:** Hardened in-app self-update handling and verification in `ControlEngine.cs`.
- **Registry restore bugs:** Fixed registry restore behavior when reverting tweaks in `ControlEngine.cs`.
- Synchronized `CurrentAppVersion`, assembly versions, and fallback UI labels to `1.6.1`.

## [1.6] - 2026-12-27

### Changed
- **Ecosystem v1.6 release**: Synchronized `CurrentAppVersion`, assembly versions, and fallback UI labels to `1.6` alongside Project Zero `v1.6` and ZERO AURA `v1.6`.
- **Single-repo source of truth**: `ProjectZeroControl` source code now lives exclusively in `SoimulAuriu2/project-zero-control`; `project-zero` consumes the SHA-256-verified release binary.
- Added the unified **Project Zero Ecosystem** table and footer cross-links connecting all three repositories (`project-zero`, `project-zero-control`, `project-zero-aura`).

## [1.5.15] - 2026-12-27

### Fixed
- **Winget corner progress stuck at `10%` until completion**: Replaced blocking `RunProcess` during Winget installs with live `StandardOutput` streaming (`\r`/`\n`), real byte-ratio download percentage parsing (`X MB / Y MB`), silent-install heartbeat ticks up to `95%`, and immediate `taskkill` cancellation when clicking Cancel.
- Synchronized version labels and `CurrentAppVersion` to `1.5.15`.

## [1.5.14] - 2026-12-27

### Changed
- Synchronized version labels and `CurrentAppVersion` to `1.5.14` alongside the Project Zero `v1.5.14` first-boot Winget corner window fix.

## [1.5.13] - 2026-12-27

### Changed
- Synchronized version labels and `CurrentAppVersion` to `1.5.13` alongside the Project Zero `v1.5.13` Stage 2 stability fixes.

## [1.5.12] - 2026-12-27

### Changed
- Synchronized version labels and `CurrentAppVersion` to `1.5.12` alongside the Project Zero `v1.5.12` Stage 2 Windows Update stability release.

## [1.5.11] - 2026-12-27

### Added
- **Disable Windows Tips / Get Started toggle (`disable-getstarted`)**: Applies Microsoft's official `HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent\DisableGetStarted=1` policy (plus `DisableSoftLanding=1`, `DisableWindowsSpotlightWindowsWelcomeExperience=1`, `SoftLandingEnabled=0`, `SubscribedContent-310093Enabled=0`, and `ScoobeSystemSettingEnabled=0`) so Get Started never auto-launches, closes immediately if opened, and runs no background tasks on Windows 11 `24H2`/`25H2`/`26H2` without touching signed `MicrosoftWindows.Client.CBS`. Toggle OFF and `RestoreAllDefaults` revert these values cleanly.
- Synchronized version labels and `CurrentAppVersion` to `1.5.11`.

## [1.5.10] - 2026-12-27

### Fixed
- **Windows 11 `26H2` `Hide Widgets Button` OFF & `Diagnostic Data` OFF cleanup**: Windows 11 `26H2` denies `DeleteSubKeyTree` on `HKLM\SOFTWARE\Policies\Microsoft\Dsh` (`UnauthorizedAccessException`), leaving `AllowNewsAndInterests = 0` intact when toggling `hide-widgets` OFF. `ApplyTweak` (`hide-widgets`, `disable-telemetry`) and `RestoreAllDefaults` now explicitly delete `AllowNewsAndInterests` and `AllowTelemetry` values first before attempting best-effort subkey cleanup.
- Synchronized version labels and `CurrentAppVersion` to `1.5.10`.

## [1.5.9] - 2026-12-26

### Fixed
- **Winget corner installer cross-thread `IsLoaded` crash (caught in live VM testing)**: In `WingetCornerWindow.xaml.cs`, checking WPF's `IsLoaded` property inside the background `reportProgress` callback threw `InvalidOperationException` off the UI thread before `Dispatcher.BeginInvoke`, leaving the corner card stuck at `0%` (`Preparing Microsoft Winget...`). Marked `_closing` as `volatile`, removed the off-thread `IsLoaded` check (keeping it strictly inside `Dispatcher.BeginInvoke`), and updated `catch (Exception ex)` to display real error messages on the card.
- Synchronized version labels and `CurrentAppVersion` to `1.5.9`.

## [1.5.8] - 2026-12-26

### Security
- **Hardened GitHub updater & checksum verification**: Replaced ad-hoc JSON parsing with `DataContractJsonSerializer`, added `GetTrustedAsync` with manual redirect handling (up to 5 HTTPS hops validated against repo-scoped prefixes), anchored `SHA256SUMS.txt` matching, staged updates in an admin-only subfolder under `InstallDir`, extracted directly from `MemoryStream` to eliminate disk TOCTOU, and added self-update rollback on copy failure.
- **Medium-IL File Explorer relaunch**: `ClearAndRefreshIconCache` now duplicates an existing Explorer primary token (`OpenProcessToken` + `DuplicateTokenEx` + `CreateProcessWithTokenW`) so restarted `explorer.exe` remains at Medium Integrity Level instead of inheriting elevation.
- **Safe URL & task XML handling**: Validated release page URLs with `IsTrustedReleasePageUrl` before launching the browser, ensured `InstallIconSyncTask` copies itself into `InstallDir` before creating the `HighestAvailable` scheduled task, and wrote task XML to a `Guid`-named file inside `InstallDir` cleaned up in `finally`.

### Fixed
- **Symmetric tweak & restore cleanup**: Turning OFF `disable-telemetry`, `disable-ads`, `disable-bing-search`, `disable-copilot`, `disable-gamedvr`, `storage-sense`, and `disable-location` now clears companion keys cleanly; `RestoreAllDefaults` clears `AppPrivacy`, `LocationAndSensors`, Activity History, Remote Assistance, and `ConfigureStartPins`, resets `ConsentStore` values to `"Allow"`, and restores `edgeupdate` `Start = 2`.
- **Reliability & UI safety**: Added 32-bit unsigned overflow checking in `TintIcoBytes`, `try/catch` around `TaskbarDa`, `Kill()` on timed-out helper processes, `FinalReleaseComObject` for `WScript.Shell`, process handle disposal, navigation locking while `Review & apply` is running, and `WingetCornerWindow` closing/disposal guards.
- Synchronized version labels and `CurrentAppVersion` to `1.5.8`.

## [1.5.7] - 2026-12-26

### Fixed
- **Invalid `winget source update` flag (`0x8A150002`)**: Removed the unsupported `--accept-source-agreements` flag from `winget source update` in `ControlEngine.InstallWingetAppsAsync`.
- **Fallback version labels**: Synchronized `CurrentAppVersion` and `MainWindow.xaml` initial placeholder labels to `1.5.7`.

### Changed
- Added a **Supported Windows 11 versions** section to `README.md` documenting compatibility across `22H2`, `23H2`, `24H2`, `25H2`, `26H2`, and future `27H2+` builds, and linked `CHANGELOG.md` from the header navigation.

## [1.5.6] - 2026-12-26

### Fixed
- **Read-only UDF ISO file attribute bug caught in live VM testing**: Files copied from a read-only UDF ISO (`$OEM$`) kept `FileAttributes.ReadOnly` (`A R`), causing live in-place updates and icon tinting to fail with `Access to the path 'C:\Windows\Web\ProjectZero\Icons\app-default.ico' is denied`. Added `ClearReadOnly` before and after every file copy, write, move, and delete in `ControlEngine.cs`.
- Verified end-to-end inside VirtualBox on Windows 11 Pro 26H2 (build `26300`): live `v1.5.4` -> `v1.5.6` upgrade on untouched read-only ISO files, self-restart into green `Up to date`, Anodized Violet (`#8B5CF6`) tinting and revert to Default, live tweak state (`26 / 30 active`), and `VLC` detected as `Installed`.

## [1.5.5] - 2026-12-26

### Changed
- Refined the `Review & apply` sidebar counter badge so numbers sit cleanly without clipping.
- Upgraded native screenshots across all five tabs and added the 1080p walkthrough GIF (`docs/assets/control-demo.gif`).
- Synchronized version metadata with Project Zero `v1.5.5`.

## [1.5.4] - 2026-12-26

### Fixed
- Resolved a `CloudContent` tweak clash during live state reads.
- Tightened `voidtools.Everything` installed-app detection so it reports accurately on Program Files installs.
- Added an explicit **Restart Control now** button after in-place updates finish.
- Updated README with v1.5.4 screenshots and details.

## [1.5.3] - 2026-12-26

### Added
- **Full stock Windows 11 icon restoration**: Expanded `RestoreStockIcons` to restore stock `HKLM` ProgID `DefaultIcon` values changed by earlier builds (plus `Shell Icons` index 2 exclusion).
- **Live anodized icon tint preview**: Compare `Current` vs `Preview` across 8 icons before staging changes.
- **Installed starter app detection**: Checks Winget and common install paths to mark already-installed apps and prevent duplicate installs.
- **Floating Winget corner installer**: Dark Obsidian Graphite bottom-right progress window (`WingetCornerWindow`) with cancel and minimize controls.
- **30 live reversible tweaks** and automatic GitHub release check on startup.

## [1.5.2] - 2026-12-26

### Added
- Added **Google Chrome**, **OBS Studio**, and **WinRAR** to the starter apps list (15 curated Winget apps total).

## [1.5.1] - 2026-12-26

### Added
- **`Review & apply` tab**: Stages tweaks, icon finishes, sync task toggles, and Winget apps with `From -> To` diffs before applying asynchronously in one batch.
- **Obsidian Graphite UI redesign** with GPU-composited transitions (`MotionHelper`).
- **`SECURITY.md`**: Release verification checklist, host allowlist, Zip Slip protection notes, and vulnerability reporting instructions.
- Added native HiDPI screenshots and the `v1.4.0`-`v1.4.7` upgrade guide to `README.md`.

### Fixed
- Hardened update downloader host validation, Zip Slip path guards, async UI responsiveness, and the Updates navigation icon.

## [1.5.0] - 2026-12-26

### Added
- Initial standalone release of **Project Zero Control** (`ProjectZeroControl.exe`, x64 `.NET Framework 4.7.2`).
- Detects installed Project Zero builds (including legacy `v1.4.0`-`v1.4.7` installs without `version.json`), downloads SHA-256-verified `ProjectZero-UpdatePack-win-x64.zip` updates from GitHub in place, registers `ProjectZeroIconSync` (sign-in + Windows Update Event ID 19), provides one-click tweak toggles, repairs Windows Settings (`AppPrivacy\LetAppsRunInBackground=2` cleanup), and installs Winget starter apps.
