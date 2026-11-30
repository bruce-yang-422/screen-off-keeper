<p align="center">
  <img src="assets/logo-full.svg" alt="螢幕熄燈守門員｜Screen Off Keeper" width="600">
</p>

<p align="center">
  <a href="README.md">繁體中文</a> ｜ <strong>English</strong> ｜ <a href="https://screenoff.stack-base.com/">Website</a>
</p>

<p align="center">
  <a href="https://screenoff.stack-base.com/"><img src="https://img.shields.io/badge/website-screenoff.stack--base.com-3B82F6" alt="Website"></a>
  <a href="https://github.com/bruce-yang-422/screen-off-keeper/releases/latest"><img src="https://img.shields.io/github/v/release/bruce-yang-422/screen-off-keeper?label=release&color=10B981" alt="Latest release"></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-0078D6" alt="Windows 10 / 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <img src="https://img.shields.io/badge/UI-WinForms-10B981" alt="WinForms">
</p>

**Screen Off Keeper** (螢幕熄燈守門員) is a small Windows tool that **keeps your computer running at full speed without going to sleep**, while making sure **the display actually turns off**. Use it while downloading files, compiling code, running AI workloads or leaving jobs running overnight: it saves power, extends the life of the panel, and keeps screen light out of your bedroom at night.

## Screenshots

| Idle | Guarding |
| :---: | :---: |
| ![Idle state](docs/images/screenshot-idle-en.png) | ![Guarding state](docs/images/screenshot-guarding-en.png) |

The interface is available in **English, Traditional Chinese and Japanese**, each written in the everyday wording of that language:

| 繁體中文 | 日本語 |
| :---: | :---: |
| ![Traditional Chinese interface](docs/images/screenshot-guarding-zh-TW.png) | ![Japanese interface](docs/images/screenshot-guarding-ja.png) |

## Why this tool

Relying only on Windows' built-in power settings often runs into these problems:

1. **Background apps keep the display on**: video sites, chat apps and download tools ask the system to keep the screen on, so it never turns off.
2. **Notifications wake the display**: chat messages or Windows Update turn an off display back on, and it then stays on.
3. **Mouse jitter counts as activity**: a high-sensitivity gaming mouse moving 1–2 pixels because the desk vibrates resets the system's idle timer.
4. **No one-click switch**: daytime and bedtime needs differ, so you need a one-click way to turn guarding on and off, plus a "turn the screen off now" button.

## Features

- **Computer stays awake, display still turns off**: the system is kept running, but the display is free to power off.
- **Jitter-resistant idle detection**: pressing a key or mouse button resets the idle timer immediately; mouse movement only counts once it **adds up to more than 300 pixels**. The accumulated distance resets after 3 seconds without movement, so desk vibration is ignored.
- **Display off after 5 minutes idle**: once guarding is on, the display turns off after 5 minutes of effective idle time.
- **Stays off after wake-ups**: if a notification wakes the display and nobody actually uses the computer, the off command is sent again every 5 minutes.
- **Turn off now**: a 3-second countdown lets you let go of the mouse, then the display turns off and guarding starts automatically.
- **Dark interface**: a dark slate theme with high-contrast status text that is easy on the eyes at night.
- **Multiple languages**: English, Traditional Chinese and Japanese. The language follows your Windows display language on first launch, and you can switch at any time from the language menu in the top-right corner.
- **Portable single executable**: the .NET runtime is bundled, so you just double-click it. No installation and no administrator rights needed.
- **Single instance**: only one copy runs at a time.

## Download

Download the latest `screen_off_keeper_v<version>.exe` from the [Releases page](https://github.com/bruce-yang-422/screen-off-keeper/releases/latest) and double-click it. For a full overview, visit the website at [screenoff.stack-base.com](https://screenoff.stack-base.com/) (in Traditional Chinese).

- Portable single executable with the .NET runtime bundled
- No administrator rights needed
- Each release's notes include a SHA-256 checksum so you can verify the download

> [!WARNING]
> The executable is not code-signed, so on first run Windows SmartScreen may show "Windows protected your PC". Click "More info" → "Run anyway".

## Usage

| Button | What it does |
| :--- | :--- |
| ▶ Start Guard | Keeps the computer awake and starts idle detection; turns the display off after 5 minutes idle |
| ⏹ Stop Guard | Releases all power requests and restores Windows' default power behavior |
| ⚡ Screen Off Now | Turns the display off after a 3-second countdown and starts guarding (press Stop Guard during the countdown to cancel) |

Typical day:

```text
[Daytime use] ──> Leave it idle; it does not interfere with work or play
       │
       ▼ (going to bed or stepping away)
[Click "Start Guard" or "Screen Off Now"]
       │
       ▼
[Guarding] ──> The computer keeps running (downloads and jobs continue)
       │
       ├──> 5 minutes of effective idle ──> Display turns off
       │
       ├──> A notification wakes the display at night ──> Nobody uses it ──> Turned off again 5 minutes later
       │
       └──> Next morning, press a key or move the mouse a lot ──> Display wakes ──> Click "Stop Guard"
```

> [!NOTE]
> Closing the app releases the power request automatically, so your normal sleep settings apply again.

## Changing the language

| Language | App name | Font |
| :--- | :--- | :--- |
| English | Screen Off Keeper | Segoe UI |
| 繁體中文 | 螢幕熄燈守門員 | Microsoft JhengHei UI |
| 日本語 | 画面消灯キーパー | Yu Gothic UI |

- **Automatic**: on first launch, a Chinese Windows display language selects Traditional Chinese, Japanese selects Japanese, and any other language selects English.
- **Manual**: click the language menu in the top-right corner; the change applies immediately. Your choice is saved to `%APPDATA%\screen_off_keeper\settings.ini` and used next time.
- **Command line**: start with `--lang=zh-TW`, `--lang=en` or `--lang=ja` to use a language for that run only, without changing the saved setting.

```powershell
screen_off_keeper.exe --lang=ja
```

## Requirements

- Windows 10 or Windows 11 (64-bit)
- The portable build needs no separate .NET install; building from source requires the [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Building from source

Regular build:

```powershell
dotnet build -c Release
```

Build a portable single executable (with the .NET runtime bundled):

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o publish
```

The output is `publish/screen_off_keeper.exe`, which you can copy to any other computer.

## How it works

### Windows APIs used

| API | Library | Purpose |
| :--- | :--- | :--- |
| `SetThreadExecutionState` | `kernel32.dll` | Called with `ES_CONTINUOUS \| ES_SYSTEM_REQUIRED` to keep the system awake without requiring the display to stay on |
| `SendMessage` | `user32.dll` | Sends `WM_SYSCOMMAND` + `SC_MONITORPOWER (2)` to turn the display off |
| `GetLastInputInfo` | `user32.dll` | Gets the time of the last keyboard or mouse input |
| `GetCursorPos` | `user32.dll` | Reads the cursor position to measure how far the mouse moved |

The display-off command is sent to the app's own window and handled by Windows' default window procedure, so an unresponsive app elsewhere cannot freeze this one.

### Jitter filtering

Once per second the app checks:

1. Whether the last-input time has changed, which means the system received input.
2. The distance between the previous and current cursor positions, $d = \sqrt{\Delta x^2 + \Delta y^2}$.
   - $d = 0$: the input came from the keyboard or a mouse click, so it counts as activity and the idle time resets.
   - $d > 0$: the distance is added to a running total; only a total of 300 pixels or more counts as activity.
3. If no new input arrives for 3 seconds, the running total resets.

## Project structure

```text
screen_off_keeper/
├── assets/
│   ├── app.ico              # App icon (16–256 px sizes)
│   ├── logo-icon.svg        # Square icon
│   ├── logo-full.svg        # Horizontal logo (icon + text)
│   ├── og-image.svg / .jpg  # Social sharing preview (SVG source and 1200×630 JPG)
│   └── apple-touch-icon.png # iOS home screen icon for the website
├── docs/images/             # App screenshots (all three languages)
├── index.html               # Website (GitHub Pages)
├── CNAME                    # Custom domain screenoff.stack-base.com
├── robots.txt / sitemap.xml # Search engine settings
├── Localization.cs          # UI text for each language, language detection and saved setting
├── MainForm.cs              # Main window, buttons and the monitoring loop
├── NativeMethods.cs         # Windows API declarations
├── Program.cs               # Entry point and single-instance check
├── ScreenOffKeeper.csproj   # Project settings
└── code_artifact.md         # Original design document (Traditional Chinese)
```

## Roadmap

- **V1.1 System tray**: minimize to the system tray, with a right-click menu for Start guarding, Turn off display now and Exit.
- **V1.2 Settings**: configurable idle time (1–30 minutes) and mouse jitter sensitivity.
- **V1.3 Scheduling**: start guarding automatically at a set time each day (for example 01:00).
