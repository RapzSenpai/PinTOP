<p align="center"><img src="assets/pintop-logo.png" width="128" alt="PinTop logo"></p>

<h1 align="center">PinTop</h1>

<p align="center">Always on Top for Windows, via <code>Win + Ctrl + T</code>.</p>

Sits in your system tray and pins or unpins the active window. A brief "Pinned" / "Unpinned" pill flashes near the top when you toggle it. Right-click the tray icon to pin/unpin, toggle **Start with Windows**, or exit.

## Download

Grab a build from GitHub Releases (Windows 10/11, x64):

- **`PinTop-standalone.exe`** (~47 MB) — recommended. Includes the .NET runtime, so it runs on any PC.
- **`PinTop.exe`** (~250 KB) — requires the .NET 10 Desktop Runtime (x64).

## Setup

1. Put the exe in a folder you won't move (like `C:\Tools\PinTop\`).
2. Run it. It starts silently in the tray.
3. Optional: right-click the tray icon and enable **Start with Windows**. It saves the current exe path, so move the file first.
4. Focus any window and press **Win + Ctrl + T** to toggle pinning.

## Build from source

Requires the .NET 10 SDK on Windows.

```bat
:: Standalone (~47 MB, self-contained, compressed)
dotnet publish -c Release -p:PublishProfile=Standalone
:: -> bin\Release\net10.0-windows\win-x64\publish-standalone\PinTop-standalone.exe

:: Framework-dependent (~250 KB, needs .NET 10 Desktop Runtime)
dotnet publish -c Release
:: -> bin\Release\net10.0-windows\win-x64\publish\PinTop.exe
```

Both produce a single win-x64 exe with no trimming.

## Troubleshooting

Logs go to `%LOCALAPPDATA%\PinTop\pin.log` (window handle, class, title, `SetWindowPos` result, and error code). Attach it if you open an issue.

## Limitations

- Admin windows (Task Manager, some installers) need PinTop running as admin too. Otherwise it shows "Can't pin".
- Fullscreen games and apps that manage their own topmost state can override the pin.
- PowerToys binds `Win + Ctrl + T` to Always on Top by default. If the hotkey is taken, PinTop notifies you and exits.
- SmartScreen may warn because the exe is unsigned (**More info** -> **Run anyway**).
- Pins aren't saved if the target app closes or restarts.
- Single instance only.

## License

MIT — see [LICENSE](LICENSE).
