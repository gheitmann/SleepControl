# Skinning SleepControl

The plugin loads `GUIGraphicsContext.Skin + "\SleepControl.xml"`.

## Installation strategy

The plugin package ships only the plugin DLL and no `%Skin%` files. The
`SleepControl.xml` layouts are maintained by the skin projects; Titan,
DefaultWideHD, Backdrop, Apollo and the other maintained MediaPortal 1.39 skins
carry a layout.

Maintained layouts reference `SleepControl_panel.png` and
`SleepControl_focus.png` and use `font12`.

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

Start from the `SleepControl.xml` of a maintained skin project (or write a
layout that follows the control contract above), adjust positions, fonts and
textures, and keep the control IDs and types unchanged.
