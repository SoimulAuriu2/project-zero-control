<div align="center">

<img src="docs/assets/logo.svg" alt="Project Zero Control" width="68" height="68" />

# Project Zero Control

Companion updater, icon sync tool, and tweak manager for Project Zero Windows 11 builds.

<p>
  <img src="https://img.shields.io/badge/Platform-Windows_11_x64-18181B?style=flat-square&labelColor=111116" alt="Windows 11 x64" />
  <img src="https://img.shields.io/badge/Runtime-.NET_Framework_4.7.2-5B46D9?style=flat-square&labelColor=111116" alt=".NET Framework 4.7.2" />
  <img src="https://img.shields.io/badge/Updates-SHA--256_Verified-1F6F50?style=flat-square&labelColor=111116" alt="SHA-256 Verified" />
  <img src="https://img.shields.io/badge/License-GPL--3.0-2B2B36?style=flat-square&labelColor=111116" alt="GPL-3.0 License" />
</p>

<p>
  <a href="https://ko-fi.com/soimulauriu"><img src="docs/assets/kofi-button.png" alt="Support me on Ko-fi" height="36" /></a>
</p>

<p>
  <a href="#screenshots">Screenshots</a> &nbsp;&middot;&nbsp;
  <a href="#supported-windows-11-versions">Windows versions</a> &nbsp;&middot;&nbsp;
  <a href="#upgrading-from-v140--v147-or-v150">Upgrade guide</a> &nbsp;&middot;&nbsp;
  <a href="#what-you-can-control">Features</a> &nbsp;&middot;&nbsp;
  <a href="CHANGELOG.md">Changelog</a> &nbsp;&middot;&nbsp;
  <a href="#verify-download-sha-256">Verify download</a> &nbsp;&middot;&nbsp;
  <a href="#building-from-source">Build from source</a> &nbsp;&middot;&nbsp;
  <a href="SECURITY.md">Security</a>
</p>

</div>

---

Project Zero Control runs as a single portable executable on any Windows 11 x64 PC. It ships inside every [Project Zero](https://github.com/SoimulAuriu2/project-zero) v1.5+ ISO under **Start Menu -> Project Zero**, and you can also download it standalone to upgrade older `v1.4.0` through `v1.4.7` installs in place, keep the 46 Titanium-Slate icons consistent after Windows Updates, and review reversible system tweaks before applying them.

All system directories (`Windows`, `Program Files`, logs, and icons) are resolved at runtime, so it works on any Windows drive letter and on stock Windows 11 installs.

## Project Zero Ecosystem

| Repository | Role |
| :--- | :--- |
| **[Project Zero (Zero Builder)](https://github.com/SoimulAuriu2/project-zero)** | Builds clean, bootable Windows 11 x64 ISOs from official Microsoft media without the ADK, with a native WinPE installer and first-boot setup. |
| **[Project Zero Control](https://github.com/SoimulAuriu2/project-zero-control)** | Portable post-install companion for SHA-256 in-place updates, update-safe icon syncing/tinting, reversible system tweaks, and Winget starter apps. |
| **[ZERO AURA](https://github.com/SoimulAuriu2/project-zero-aura)** | Optional, per-user desktop companion with zero `explorer.exe` DLL injection, adding a frosted Floating Dock, optional Custom Start Menu, 9 widgets, and snapshot rollback. |

---

## Screenshots

<p align="center">
  <img src="docs/assets/control-demo.gif" alt="Project Zero Control 1080p walkthrough from Updates and live icon preview to Tweaks, Winget Apps, and Review & apply" width="880" />
</p>

<p align="center">
  <img src="docs/screenshots/control-updates.png" alt="Project Zero Control Updates screen showing SHA-256 verification badge and build metrics" width="880" />
</p>

<table>
  <tr>
    <td width="50%">
      <img src="docs/screenshots/control-review.png" alt="Project Zero Control Review and apply screen with staged changes" />
      <br />
      <sub><strong>Review &amp; apply</strong> stages tweaks, icon finishes, sync tasks, and Winget apps with <code>From &rarr; To</code> diffs before changing anything.</sub>
    </td>
    <td width="50%">
      <img src="docs/screenshots/control-icons.png" alt="Project Zero Control Icons screen with 8 preview icons and anodized color swatches" />
      <br />
      <sub><strong>Icons</strong> previews the installed pack, manages the silent update-safe sync task, and re-tints all 46 <code>.ico</code> files from preserved originals.</sub>
    </td>
  </tr>
  <tr>
    <td width="50%">
      <img src="docs/screenshots/control-tweaks.png" alt="Project Zero Control Tweaks and privacy screen with category filters and search" />
      <br />
      <sub><strong>Tweaks &amp; privacy</strong> reads live registry state across 30 toggles with category filters, instant search, and a jump button to Review &amp; apply.</sub>
    </td>
    <td width="50%">
      <img src="docs/screenshots/control-apps.png" alt="Project Zero Control Apps and recovery screen with Winget starter apps" />
      <br />
      <sub><strong>Apps &amp; recovery</strong> installs 15 curated starter apps via Microsoft Winget, resets Windows Settings, or restores stock Windows 11 defaults.</sub>
    </td>
  </tr>
</table>

---

## Supported Windows 11 versions

Project Zero Control runs on **Windows 11 22H2 (22621), 23H2 (22631), 24H2 (26100), 25H2 (26200), 26H2 (26300)**, and is built to carry forward to future feature updates (**27H2+**):

- Targets inbox `.NET Framework 4.7.2` with zero external runtime dependencies.
- Resolves `Windows`, `Program Files`, logs, and icon directories dynamically at runtime (works on any drive letter).
- Manages custom icons purely through Registry keys, CLSIDs, shortcuts, and `desktop.ini` (never patches `shell32.dll` or `imageres.dll`), so Windows Updates and `sfc /scannow` stay clean.
- Verified end-to-end on Windows 11 Pro 26H2 (build 26300), including live in-place upgrading from `v1.5.4` to `v1.5.6` on read-only ISO-copied files, icon tinting/reverting, live tweak toggles, and Winget installed-app detection.

If a future Windows 11 release changes a specific inbox ProgID or Group Policy key, that individual toggle skips safely without breaking the rest of the app.

---

## Upgrading from v1.4.0 – v1.4.7 (or v1.5.x)

Yes, **Project Zero Control works on every `v1.4.x` installation from `v1.4.0` through `v1.4.7`**, as well as older `v1.5.x` builds and stock Windows 11 PCs.

Builds from `v1.4.0` through `v1.4.7` did not write a `version.json` file. When Control opens on one of those PCs, it checks for `C:\Windows\Setup\ProjectZero\setup-plan.json` or installed `.ico` files in `C:\Windows\Web\ProjectZero\Icons`, marks the system as a legacy build (labeled `v1.4.7` until updated), and unlocks the in-place upgrade to the latest `v1.5.x` release.

### How to upgrade

1. Download `ProjectZeroControl.exe` from the [Releases](https://github.com/SoimulAuriu2/project-zero-control/releases/latest) page.
2. Right-click `ProjectZeroControl.exe` and choose **Run as administrator**.
3. On the **Updates** tab, click **Check GitHub**, then click **Update now (keep all data & apps)**.

### What the in-place update changes

- Downloads `ProjectZero-UpdatePack-win-x64.zip` over HTTPS from trusted GitHub hosts only.
- Verifies the archive against `SHA256SUMS.txt` and aborts if the checksum is missing or does not match.
- Extracts files through a path-checked extractor that blocks Zip Slip traversal entries.
- Updates all 46 Titanium-Slate icons and stores untouched originals under `Icons\Originals` so you can revert any tint back to Titanium-Slate.
- Registers the silent `ProjectZeroIconSync` scheduled task (`--sync-icons`, triggered at sign-in and on Windows Update Event ID 19).
- Removes the legacy `HKLM\SOFTWARE\Policies\Microsoft\Windows\AppPrivacy\LetAppsRunInBackground=2` value that could freeze Windows Settings during updates.
- Adds Edge first-run quiet policies if the Edge policy key is already enabled on the machine.
- Copies `ProjectZeroControl.exe` to `Program Files\Project Zero`, creates a Start Menu shortcut under **Project Zero**, and stamps `version.json` with the new version.

Your personal files, installed apps, drivers, Microsoft Defender, Windows Update, and Microsoft Store stay untouched.

---

## What you can control

| Tab | What it does |
| :--- | :--- |
| **Updates** | Detects the installed build (including legacy `v1.4.0`–`v1.4.7`), checks GitHub Releases, verifies `SHA256SUMS.txt`, and applies update packs in place with live progress. |
| **Icons** | Previews installed Titanium-Slate icons, toggles the `ProjectZeroIconSync` task, syncs and rebuilds the icon cache on demand, restores stock Windows icons, and re-tints all 46 `.ico` files from `Icons\Originals`. |
| **Tweaks & privacy** | Reads live state for 30 Appearance, Explorer, Privacy, Edge, Power, and Storage toggles. Changes stage instead of writing immediately, with category filters and instant search. |
| **Apps & recovery** | Queues 15 starter apps for silent installation via Microsoft Winget (with `PATH` and `WindowsApps` lookup), repairs the Windows Settings app, restores stock defaults, and opens the install and log folders. |
| **Review & apply** | Lists every staged tweak, icon finish, sync task change, and Winget app as a `From -> To` row. Remove individual rows, discard everything, or apply the batch asynchronously in one pass. |

---

## Unsigned build and SmartScreen

Release builds are currently unsigned, so Windows SmartScreen may show "Windows protected your PC" on first run. Click **More info**, then **Run anyway**, only when the download came from this repository's Releases page and its checksum matches.

### Verify download (SHA-256)

Every GitHub Release includes `SHA256SUMS.txt` and prints the hash in the release notes. Compare it with your download:

```powershell
Get-FileHash .\ProjectZeroControl.exe -Algorithm SHA256
```

See [SECURITY.md](SECURITY.md) for the full verification checklist and private vulnerability reporting instructions.

---

## Building from source

Requires the .NET SDK with Windows Desktop and the .NET Framework 4.7.2 targeting pack:

```powershell
dotnet build "src\ProjectZeroControl\ProjectZeroControl.csproj" -c Release --nologo
```

### Repository layout

```text
Project Zero Control/
├── .github/workflows/       # CI build, SHA-256 checksum & tagged release workflow
├── docs/
│   ├── assets/              # Shared Project Zero logo and Ko-fi badge
│   └── screenshots/         # Native HiDPI screenshots of all five tabs
├── src/ProjectZeroControl/  # x64 .NET Framework 4.7.2 WPF application
├── LICENSE                  # GNU General Public License v3.0
├── README.md
└── SECURITY.md              # Release verification & vulnerability reporting policy
```

---

<div align="center">
  <a href="https://ko-fi.com/soimulauriu">
    <img src="docs/assets/kofi-button.png" alt="Support me on Ko-fi" height="36" />
  </a>
  <br /><br />
  <sub>Made by <strong>SoimulAuriu</strong> &middot; <a href="https://github.com/SoimulAuriu2/project-zero">Project Zero</a> &middot; <a href="https://github.com/SoimulAuriu2/project-zero-control">Project Zero Control</a> &middot; <a href="https://github.com/SoimulAuriu2/project-zero-aura">ZERO AURA</a> &middot; Released under <a href="LICENSE">GPL-3.0</a></sub>
</div>
