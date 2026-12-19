<img src="assets/A1Filament.png" alt="A1Filament spool" width="88" align="right">

# A1Filament

**English** · [Русский](README.ru.md)

A Windows tray app that tracks filament use on a Bambu Lab A1 with AMS Lite. See which spool is feeding, check estimated usage during a print and optionally update the remaining grams in Bambu Studio after the job finishes.

[Download the Windows installer](https://github.com/Econty/A1Filament/releases/latest/download/A1Filament-Setup-1.0.0.exe) · [Releases and checksums](https://github.com/Econty/A1Filament/releases)

## Get started

1. On Windows 10 or 11 (x64, .NET Framework 4.8), close any running copy via the tray menu, then run the installer. Choose English or Russian. Installation is per user. The build is unsigned.
2. Select **English** or **Русский** in the top right of the app. Your choice is saved independently of the installer language.
3. Enter the email linked to your international Bambu Lab account. Click **Send code**, enter the code from Bambu Lab in the app and click **Sign in and sync**. Google-linked accounts can try the same email. Never enter your Google password.
4. Check your spools and slots. The app expects one identifiable A1 on the account. A fresh installation reads the inventory without changing it. An upgrade retains your existing tracking settings.
5. To allow cloud writes, check the remaining weight in Studio, then click **Enable updates** between prints. The app uses those weights as the baseline. Only successful jobs started after that point are eligible. Enable **Start with Windows** if desired.

## Reading the display

| Field | Meaning |
| --- | --- |
| Studio | Last weight read from the cloud inventory |
| Deducted | Confirmed changes for this spool since enabling updates |
| Used / plan | Estimated consumption so far and the total planned grams for this job |
| Left ≈ | Estimated weight during printing. This already includes the live estimate |
| ▶ | Active AMS Lite slot reported by the printer |

A single-color print uses the printer's completion percentage. For multicolor jobs, the app can use extrusion commands, tool changes, purge moves and layer progress from the sliced file. If the file is unavailable, it estimates usage from the layers assigned to each color. Without reliable mapping, some estimates are hidden. A dash means unavailable. These values are estimates, not scale readings.

**Optional local file analysis** requires Python 3.11 or later with `python.exe` on PATH, Bambu Studio's printer certificates in the default installation directory, and local FTPS access to the printer. The embedded Python helper reads the matching job from `/cache` over TLS. It skips downloads over 48 MiB and archived G-code over 180 MiB. It never modifies the card.

## How cloud updates work

- The app listens for printer reports over MQTT and checks cloud history at startup and every five minutes. **Full history** fetches the available cloud records again. Local jobs missing from cloud history cannot be reconstructed from filenames.
- Live estimates never change the cloud weight. After a successful print the app uses the per-material slicer weights, checks the spool ID, printer, slot, material, color and previous weight, then requests an update in whole grams. It carries rounding differences to the next job and reads back the result.
- Cancelled jobs and ambiguous matches need manual review. If a write is unconfirmed, verify the library before making further changes. Use the circular refresh button in Studio to see updated weights.
- **Changing a spool:** disable updates between jobs, adjust the library in Studio, then enable updates again. This resets the tracking period for all slots. The history remains available.
- Closing the window while signed in minimizes to the tray. Right-click the tray icon and choose **Exit** to stop tracking.

## Privacy and limitations

This independent project uses unofficial Bambu Cloud interfaces. Bambu Lab does not endorse it. Service changes, limited history and printer firmware may affect results. Automatic writes can change your real cloud inventory.

The app contacts `api.bambulab.com` and `us.mqtt.bambulab.com`. The session is protected with Windows DPAPI for the current user. **Sign out** removes the local session. The ledger, backups and language setting are stored under `%LOCALAPPDATA%\A1Filament`. Uninstalling leaves this data in place. Sign out first on a shared PC. Do not post your session, printer access code, ledger or private print files in issues.

## Build from source

On Windows x64 with .NET Framework 4.8, run from the repository root in PowerShell:

```powershell
.\build.ps1 -Installer
```

The script verifies pinned NuGet downloads, builds the app, runs offline checks and compiles the bilingual Inno Setup installer into `dist\`. Omit `-Installer` to build just the app and tests. See [third-party notices](THIRD-PARTY-NOTICES.txt).
