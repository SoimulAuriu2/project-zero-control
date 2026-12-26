# Project Zero Control

Standalone Windows companion app and in-place updater for [Project Zero](https://github.com/SoimulAuriu2/project-zero) Windows 11 builds.

## What it does

- **In-place updates (zero data loss)**: Detects your installed Project Zero build (including legacy `v1.4.7` installs), downloads `ProjectZero-UpdatePack-win-x64.zip` from [SoimulAuriu2/project-zero Releases](https://github.com/SoimulAuriu2/project-zero/releases), verifies SHA-256 against `SHA256SUMS.txt`, updates icons and recovery scripts, cleans up legacy policies (such as `AppPrivacy\LetAppsRunInBackground=2`), and stamps the new version without touching personal files or installed apps.
- **Update-resilient icon sync**: Registers the silent `ProjectZeroIconSync` scheduled task (`--sync-icons`, triggered at sign-in and after Windows Update Event ID 19) to restore any reverted folder, drive, CLSID, or Edge ProgID icons. Also supports re-tinting the 46 Titanium-Slate icons in place.
- **Staged Review & apply workflow**: Reads live system state for Appearance & Explorer, Privacy & Edge, Power & Performance tweaks, icon finishes, the sync task, and Winget starter apps. Stage changes across tabs, review every `From → To` diff in **Review & apply**, remove individual items or discard all, and apply them in one batch.
- **Apps & recovery**: Install starter apps via Microsoft Winget anytime, repair the Windows Settings app, or restore stock Windows icons and policies.

## Security

See [SECURITY.md](SECURITY.md) for release verification steps, supported versions, and private vulnerability reporting.

## Upgrading a v1.4.7 Project Zero PC to v1.5.0

1. Download `ProjectZeroControl.exe` from the [Releases](https://github.com/SoimulAuriu2/project-zero-control/releases) page (or from the main `project-zero` release).
2. Run it as Administrator.
3. Click **Check GitHub**, then **Update now (keep all data & apps)**.

## Verify download (SHA-256)

Every GitHub Release includes `SHA256SUMS.txt`:

```powershell
Get-FileHash .\ProjectZeroControl.exe -Algorithm SHA256
```

## Building from source

Requires the .NET SDK with Windows Desktop / .NET Framework 4.7.2 targeting pack:

```powershell
dotnet build "src\ProjectZeroControl\ProjectZeroControl.csproj" -c Release --nologo
```

## License

GNU General Public License v3.0. See [LICENSE](LICENSE).
