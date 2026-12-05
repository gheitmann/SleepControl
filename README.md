# SleepControl for MediaPortal 1.39

Sleep timer with sleep, hibernate, shutdown and restart.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\SleepControl.dll` to `<MediaPortal>\plugins\windows\SleepControl.dll`.
3. The MPE1 installs skin files for DefaultWideHD, Backdrop, Titan, Apollo and
   PureVisionHD plus a generic fallback for every other installed skin.
4. Enable **SleepControl** in the MediaPortal plugins list.

## Keys

- `OK`: start the selected timer
- `REC`: cancel the timer
- `MENU`: choose the action on expiry
- `BACK`: leave the window (a running timer continues)

## Skins

See `SKINNING.md` for control IDs. The generic fallback uses bundled panel/focus
PNGs and `font12`, so the plugin also runs on skins without a dedicated layout.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.
