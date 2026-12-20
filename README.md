<p align="center"><img src="assets/pintop-logo.png" width="128" alt="PinTop logo"></p>

<h1 align="center">PinTop</h1>

<p align="center">A tiny Always on Top (Pin) tool for Windows. Win + Ctrl + T.</p>

A small tray app for Windows that does one thing: Always on Top (pin a window).
Press **Win + Ctrl + T** to pin or unpin the active window.
A short "Pinned" or "Unpinned" pill shows near the top of the window.
Right-click the tray icon to open the menu: pin/unpin, "Start with Windows", and "Exit".

## Requirements

- Windows 10 or Windows 11 (x64)
- Nothing else for `PinTop-standalone.exe` (the .NET runtime is inside the exe)
- For the small `PinTop.exe`: the .NET 10 Desktop Runtime (x64)

## Install on a new PC

1. Download **`PinTop-standalone.exe`** from the GitHub Releases page (recommended).
   It runs on a fresh PC with nothing installed. The small `PinTop.exe` is also there;
   use it only if the PC already has the .NET 10 Desktop Runtime (x64).
2. Put it in a permanent folder, for example `C:\Tools\PinTop\`. Do not move it later.
3. Run the exe. It starts in the tray with no window.
4. Right-click the tray icon and turn on **Start with Windows**.
   PinTop saves the path of the exe at the moment you turn this on, so move the exe first.
5. Click a window and press **Win + Ctrl + T** to pin it. Press again to unpin.

## Which download should I use?

- **`PinTop-standalone.exe`** (about 47 MB): recommended. No install needed, works on a fresh PC.
- **`PinTop.exe`** (about 250 KB): small download. It needs the .NET 10 Desktop Runtime (x64) already installed,
  for example on a PC used for .NET development. It will not start without that runtime.

## Build from source

1. Install the .NET 10 SDK on Windows.
2. Open a terminal in the PinTop project folder.

Standalone build (recommended download, no runtime needed on the target PC):

```bat
dotnet publish -c Release -p:PublishProfile=Standalone
```

Output:

```
bin\Release\net10.0-windows\win-x64\publish-standalone\PinTop-standalone.exe
```

Small framework-dependent build (needs the .NET 10 Desktop Runtime):

```bat
dotnet publish -c Release
```

Output:

```
bin\Release\net10.0-windows\win-x64\publish\PinTop.exe
```

Both are single file, win-x64, with no trimming. The standalone build is self-contained and compressed.

## Debug log

PinTop writes a short log to `%LOCALAPPDATA%\PinTop\pin.log`.
Each pin attempt records the window handle, class, title, the `SetWindowPos` result and the error code.
Send this file with a bug report.

## Known limitations

- Windows from apps that run as administrator (Task Manager, some installers) cannot be pinned unless PinTop also runs as administrator. PinTop shows "Can't pin" in that case.
- Fullscreen games and some apps that set their own topmost state can override the pin.
- If `Win + Ctrl + T` is already taken (PowerToys uses that shortcut by default for Always on Top), PinTop shows a message and exits. Close the other app or change its shortcut.
- Windows SmartScreen may show a warning because the exe is unsigned. Choose "More info" then "Run anyway".
- The pin lives on the window only. If the app closes or restarts, the pin is gone.
- One instance runs at a time.

## License

MIT. See `LICENSE`.
