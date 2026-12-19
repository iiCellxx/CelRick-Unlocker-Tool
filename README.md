# CelRick Unlocker Tool

**Professional Windows desktop application for Android device servicing, diagnostics, and authorized recovery.**

- **Platform:** Windows (WPF, .NET 8)
- **Category:** Android Device Servicing & Diagnostics
- **Focus:** Device detection, authorized FRP guidance, factory reset, ADB, Fastboot, drivers, compatibility, logs

---

## Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (recommended) or `dotnet` CLI
- Android Platform Tools (`adb` / `fastboot`) on PATH for device features

## Quick Start

```bash
cd CelRickUnlockerTool
dotnet restore
dotnet build
dotnet run --project CelRickUnlockerTool
```

Or open `CelRickUnlockerTool.sln` in Visual Studio and press F5.

## Project Structure

```
CelRickUnlockerTool/
├── CelRickUnlockerTool.sln
├── CelRickUnlockerTool/
│   ├── App.xaml / App.xaml.cs          # DI & startup
│   ├── MainWindow.xaml                 # Shell + sidebar
│   ├── Models/                         # DeviceInfo, OperationLog, DeviceProfile
│   ├── Services/                       # Detection, ADB, Fastboot, Drivers, Compatibility, History, Theme, Settings
│   ├── Views/                          # All feature pages
│   ├── ViewModels/                     # MVVM (MainViewModel + room for expansion)
│   ├── Resources/Styles.xaml           # Shared control styles (read colors from the active theme)
│   ├── Resources/Themes/               # Dark & Light palettes (colors/brushes only)
│   └── Converters/
└── docs/
```

## UI Layout

- **Top:** brand tiles (click one to filter the model list and open that brand's tools; `?` opens About)
- **Left:** searchable model list built from the compatibility profiles, with `adb` / `fastboot` tags
- **Center:** function bars (Dashboard, Device information, FRP guidance, Factory reset, Compatibility) and the selected model's profile
- **Right:** tabs (ADB, FASTBOOT, DRIVERS, LOGS, CONFIG), live USB/device rows, and the active page
- **Theme:** charcoal panels with an amber accent. Palettes live in `Resources/Themes`, styles in `Resources/Styles.xaml`

## Implemented (Foundation + Scaffold)

| Area | Status |
|------|--------|
| Project setup, branding, modular architecture | Done |
| Sidebar navigation (all 11 sections) | Done |
| Dark / Light themes | Done |
| Dashboard with connection overview | Done |
| Device Information reader | Done |
| FRP Management (official guidance only — no bypass) | Done |
| Hard Reset (confirmation + ADB path + history) | Done |
| ADB Tools (detect, list, console) | Done |
| Fastboot Tools (detect, list, console + safety prompts) | Done |
| Driver Management (status + official links) | Done |
| Device Compatibility (seed profiles) | Done |
| Logs & History (search, export, clear) | Done |
| Settings (theme, paths, safety) | Done |
| About | Done |

## Security Rules (enforced in design)

- No unauthorized FRP bypass or account takeover
- No credential collection
- Destructive operations require explicit confirmation
- Drivers are never installed automatically
- Only official recovery guidance is shown for FRP

## Next Development Steps

1. Expand device compatibility database with verified model entries
2. Harden ADB/Fastboot command validation
3. Add more manufacturer-specific recovery documentation
4. USB monitoring improvements (device arrival/removal events)
5. Service report templates and technician mode
6. Automatic update checker

## Repository

https://github.com/iiCellxx/CelRick-Unlocker-Tool

---

**Authorized use only.** Service only devices you own or are authorized to work on.
