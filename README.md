# CelRick Unlocker Tool

**Professional Windows desktop application for Android device servicing, diagnostics, and authorized recovery.**

- **Platform:** Windows (WPF, .NET 8)
- **Category:** Android Device Servicing & Diagnostics
- **Focus:** Device detection, authorized FRP guidance, factory reset, ADB, Fastboot, drivers, compatibility, logs

---

## Supported Brands (top menu tiles)

Samsung · Xiaomi · Redmi · POCO · OPPO · Vivo · Realme · Huawei · Motorola · Tecno · Infinix · Itel · OnePlus · Google Pixel · Other

Each brand tile opens brand-specific tools based on verified compatibility profiles (Device Info, ADB, Fastboot, Hard Reset, FRP Management, Driver Management, Device Compatibility).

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
│   ├── MainWindow.xaml                 # Shell + top brand menu
│   ├── Models/                         # DeviceInfo, OperationLog, DeviceProfile
│   ├── Services/                       # Detection, ADB, Fastboot, Drivers, Compatibility, History, Theme, Settings, Samsung detection
│   ├── Views/                          # All feature pages
│   ├── ViewModels/                     # MVVM (MainViewModel + BrandToolsViewModel)
│   ├── Resources/Styles.xaml           # Shared control styles
│   ├── Resources/Themes/               # Dark & Light palettes
│   └── Converters/                     # XAML value converters
└── docs/
```

## UI Layout

- **Top:** brand tiles (click one to filter the model list and open that brand's tools; `?` opens About)
- **Left:** searchable model list built from the compatibility profiles, with `adb` / `fastboot` tags
- **Center:** function bars (Dashboard, Device information, FRP guidance, Factory reset, Compatibility) and the selected model's profile
- **Right:** tabs (ADB, FASTBOOT, DRIVERS, DRIVERS TO DOWNLOAD, LOGS, CONFIG), live USB/device rows, and the active page
- **Theme:** charcoal panels with an amber accent. Palettes live in `Resources/Themes`, styles in `Resources/Styles.xaml`

## Implemented Features

| Area | Status |
|------|--------|
| Project setup, branding, modular architecture | Done |
| Brand menu tiles (15 brands) | Done |
| Dark / Light themes | Done |
| Dashboard with connection overview | Done |
| Device Information reader | Done |
| FRP Management (official guidance only — no bypass) | Done |
| Hard Reset (double confirmation + ADB path + history) | Done |
| ADB Tools (detect, list, console + safety prompts) | Done |
| Fastboot Tools (detect, list, console + safety prompts) | Done |
| Driver Management (status + official links) | Done |
| Drivers to Download (one-click official download pages) | Done |
| Device Compatibility (verified model profiles) | Done |
| Logs & History (search, export, clear) | Done |
| Settings (theme, paths, safety) | Done |
| About | Done |
| Samsung device detection (ADB, MTP, Download/Odin, EDL modes) | Done |
| Samsung driver check (USB driver + VC++ 2015) | Done |

### Device Compatibility Profiles (verified)

**Samsung:** Galaxy S23, S22, A53, A14, Z Fold 4, Z Flip 4  
**Xiaomi:** Xiaomi 13, 12, Mi 11, Redmi Note 12, Redmi Note 11  
**Redmi:** Note 11, Note 10, 9, K50  
**POCO:** F4, F3, X4  
**OPPO:** Find X6, Find X5, Reno8, A57, A78 5G  
**Vivo:** X90, V27, Y22  
**Realme:** GT 3, GT 2, 9, C55  
**Huawei:** P50, P40, Mate 40  
**Motorola:** Moto G Power (2023), Moto G Stylus (2023), Edge 30  
**Tecno:** Spark 9, Pova 3, Camon 19  
**Infinix:** Hot 20, Note 11, Smart 6  
**Itel:** A60, A70, S23  
**OnePlus:** 11, 10, Nord 2, Nord CE 2  
**Google Pixel:** Pixel 7, Pixel 6, Pixel 6a  
**Other:** Generic Android

Each profile includes: Android version, chipset, connection modes, supported operations, required drivers, verified procedures, known limitations, and FRP guidance notes.

## Samsung Detection (SamFw-style multi-mode)

The Samsung menu includes two extra tools:

- **Detect Samsung Device** — scans ADB, MTP (Windows PnP), Download/Odin mode (COM ports), and EDL 9008 mode. Shows status, connection mode, model, and serial.
- **Check Samsung Drivers** — verifies Samsung USB driver and Visual C++ 2015 redistributable are installed; shows download links if missing.

To detect a Samsung device via ADB: enable **USB Debugging** on the phone (Developer Options), connect via USB, tap **OK** on "Allow USB debugging?", then run detection.

## Driver Downloads

Drivers are **never installed automatically**. Open **DRIVERS TO DOWNLOAD** → click **Download** next to any driver to open the official manufacturer download page in your browser, then install manually.

## Security Rules (enforced in design)

- No unauthorized FRP bypass or account takeover
- No credential collection
- Destructive operations require explicit confirmation
- Drivers are never installed automatically
- Only official recovery guidance is shown for FRP

---

## Repository

https://github.com/iiCellxx/CelRick-Unlocker-Tool

---

**Authorized use only.** Service only devices you own or are authorized to work on.
