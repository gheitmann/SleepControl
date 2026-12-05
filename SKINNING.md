# Skinning SleepControl

The plugin loads `GUIGraphicsContext.Skin + "\SleepControl.xml"`.

## Installation strategy

The MPE1 installs polished files for DefaultWideHD, Backdrop, Titan, Apollo and
PureVisionHD 1080 (including the XMAS variant), and a generic fallback via
`GenericSkinFile` into every other installed skin. Generic files use
`NeverOverwrite`, so skin-specific files win.

The generic fallback uses `font12`; missing fonts fall back to MediaPortal's
debug font. Bundled assets: `SleepControl_panel.png` and `SleepControl_focus.png`.

## Window ID

`3360`

## Controls

- `3` `listcontrol` – timer presets
- `4` `label` – header
- `5` `label` – status/countdown

## Customising

Copy `Skins\Generic\SleepControl.xml` to the skin folder, adjust positions/fonts/textures,
and keep the control IDs and types unchanged.
