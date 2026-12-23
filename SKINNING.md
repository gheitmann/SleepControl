# Skinning SleepControl

The plugin loads `GUIGraphicsContext.Skin + "\SleepControl.xml"`.

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`; aMPed imports `aMPed.settings.xml`.

The generic fallback uses `font12`; missing fonts fall back to MediaPortal's
debug font. Bundled assets: `SleepControl_panel.png` and `SleepControl_focus.png`.

## Window ID

`3360`

## Controls

- `3` `listcontrol` – timer presets
- `4` `label` – header
- `5` `label` – status/countdown

## Skin properties

Properties are also initialized when the plugin loads, before the window is opened:

| Property | Value |
|---|---|
| `#SleepControl.Active` | `true` / `false` |
| `#SleepControl.Remaining` | remaining seconds |
| `#SleepControl.Action` | configured action (`Sleep`, `Hibernate`, `Shutdown`, `Restart`) |
| `#SleepControl.Method` | configured action (legacy name) |
| `#SleepControl.Counter` | `mm:ss` while active, empty otherwise |
| `#SleepControl.Start` | start time `HH:mm` while active, empty otherwise |
| `#SleepControl.End` | end time `HH:mm` while active, empty otherwise |
| `#SleepControl.Text` | countdown text while active, empty otherwise |
| `#SleepControl.Image` | empty |
| `#SleepControl.Activity` | `Active` / `Inactive` |
| `#SleepControl.Status` | `Timer active` / `No timer` |

## Customising

Copy `Skins\Generic\SleepControl.xml` to the skin folder, adjust positions/fonts/textures,
and keep the control IDs and types unchanged.
