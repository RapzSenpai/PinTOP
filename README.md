# PinTop

A small tray app for Windows that does one thing: Always on Top (pin a window).
Press **Win + Ctrl + T** to pin or unpin the active window.
A short "Pinned" or "Unpinned" pill shows near the top of the window.
Right-click the tray icon to open the menu: pin/unpin, "Start with Windows", and "Exit".

## Requirements

- Windows 10 or Windows 11 (x64)
- .NET 10 Desktop Runtime (x64)

## Install on a new PC

1. Download `PinTop.exe` from the GitHub Releases page.
2. Put it in a permanent folder, for example `C:\Tools\PinTop\`. Do not move it later.
3. Run `PinTop.exe`. It starts in the tray with no window.
4. Right-click the tray icon and turn on **Start with Windows**.
   PinTop saves the path of the exe at the moment you turn this on, so move the exe first.
5. Click a window and press **Win + Ctrl + T** to pin it. Press again to unpin.

## Build from source

1. Install the .NET 10 SDK on Windows.
2. Open a terminal in the PinTop project folder and run:

```bat
dotnet publish -c Release
```

The exe ends up here:

```
bin\Release\net10.0-windows\win-x64\publish\PinTop.exe
```

The publish is framework-dependent, single file, win-x64, with no trimming.
So the exe is small, and the PC needs the .NET 10 Desktop Runtime.

## Debug log

PinTop writes a short log to `%LOCALAPPDATA%\PinTop\pin.log`.
Each pin attempt records the window handle, class, title, the `SetWindowPos` result and the error code.
Send this file with a bug report.

## Known limitations

- Windows from apps that run as administrator (Task Manager, some installers) cannot be pinned unless PinTop also runs as administrator. PinTop shows "Can't pin" in that case.
- Fullscreen games and some apps that set their own topmost state can override the pin.
- If `Win + Ctrl + T` is already taken (PowerToys uses that shortcut by default for Always on Top), PinTop shows a message and exits. Close the other app or change its shortcut.
- Windows SmartScreen may show a warning because the exe is not signed. Choose "More info" then "Run anyway".
- The pin lives on the window only. If the app closes or restarts, the pin is gone.
- One instance runs at a time.

## License

MIT. See `LICENSE`.
