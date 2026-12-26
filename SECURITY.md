# Security Policy

## Supported Versions

Only the latest release of Project Zero Control is actively maintained; check it before reporting an issue in an older build.

## Verifying Releases

Official releases contain `ProjectZeroControl.exe` and `SHA256SUMS.txt`.
They are currently unsigned, so Windows SmartScreen may warn on first run.

Before running a download:

1. Check the public [GitHub Actions release workflow](https://github.com/SoimulAuriu2/project-zero-control/actions/workflows/build.yml)
   run for the release tag and confirm it produced the release files.
2. Download `SHA256SUMS.txt`; its entry is a lowercase SHA-256 hash, two spaces, then `ProjectZeroControl.exe`.
3. Compare that hash with the output of:

   ```powershell
   Get-FileHash .\ProjectZeroControl.exe -Algorithm SHA256
   ```

4. Or compile from source using the build steps in the README.

Only bypass a SmartScreen warning when the download came from this repository and the checksum matches.

## Reporting a Vulnerability

Please report security issues privately with GitHub's **Report a vulnerability** button on the repository's Security tab. Do not open a public issue first.

Include the Project Zero Control version, your Windows 11 build, clear reproduction steps, expected and actual behavior, and useful logs or screenshots.
Remove passwords, product keys, personal files, and other private data first.

## Scope

Security issues include unsafe privilege escalation, unverified update downloads or archive path traversal (Zip Slip), unintended registry or file modification outside user-selected actions, or abuse of the `ProjectZeroIconSync` scheduled task.

Normal bugs, feature requests, and SmartScreen false positives belong in regular GitHub Issues instead.
