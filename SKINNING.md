# Skinning WorldClock

The plugin loads `GUIGraphicsContext.Skin + "\WorldClock.xml"`. The plugin DLL
is skin-independent; every skin needs a window file with the ID and controls
below. The clock faces themselves are rendered by the plugin into memory
textures, so a skin only has to provide the image controls and labels.

## Window ID

`7978` (the original WorldClock window ID, kept for skin compatibility).

## Installation strategy

The MPE1 installs:

- polished files for **DefaultWideHD**, **Backdrop**, **Titan**, **Apollo** and
- **PureVisionHD 1080** (including the XMAS variant)
- a **generic fallback** via `GenericSkinFile` into every other installed skin,
  skipped for the skins above
- generic media assets into the fallback skins

The fallback files are installed with `NeverOverwrite`, so skin-specific files
always win. All included layouts use only `font10`, `font11`, `font12`,
`font13`, `font14` and `font16`, which are present in all supported skins.

## Controls

| ID | Type | Purpose |
| --- | --- | --- |
| 4 | `label` | header (plugin sets it) |
| 5 | `label` | footer/status (plugin sets it) |
| 6 | `label` | active profile name (plugin sets it) |
| 50 | `button` | hidden focus anchor (`defaultcontrol`) |
| 100 | `image` | main clock |
| 101 … 106 | `image` | additional clocks 1 … 6 |
| 0 | `label` | any label bound to `#WorldClock.*` properties |

### Original type-specific image IDs

For compatibility with the original WorldClock skin, the plugin also looks for
the original per-face image IDs:

```
main:        100 (analog), 110 (digital), 120 (text), 130 (binary),
             140 (dice), 150 (enigma), 160 (tron)
additional n: 100+n, 110+n, 120+n, 130+n, 140+n, 150+n, 160+n
```

If a type-specific control exists, it is used. Otherwise the plugin falls back
to the universal image ID `100 + clockIndex` (100 … 106), which is what the
included layouts use. The plugin sets the memory texture and hides the unused
face controls of the same clock.

## Properties

The complete original property set is populated:

```
#WorldClock.MainClockDate
#WorldClock.MainClockWeekNumber
#WorldClock.MainClockLocation
#WorldClock.MainClockCoordinatesDegree
#WorldClock.MainClockSunriseTime
#WorldClock.MainClockSunsetTime
#WorldClock.MainClockMoonPhase
#WorldClock.MainClockDaylightStartDateTime
#WorldClock.MainClockDaylightEndDateTime
#WorldClock.TranslationWeek
#WorldClock.TranslationSunrise
#WorldClock.TranslationSunset
#WorldClock.TranslationMoonPhase

#WorldClock.AdditionalClock1Enabled … 6Enabled
#WorldClock.AdditionalClock1Date … 6Date
#WorldClock.AdditionalClock1Location … 6Location
#WorldClock.AdditionalClock1TimezoneDescription … 6TimezoneDescription
```

Additional properties provided by this rebuild:

```
#WorldClock.MainClockTime
#WorldClock.MainClockTimeZone
#WorldClock.MainClockFaceType
#WorldClock.MainClockTime24
#WorldClock.MainClockTime12
#WorldClock.MainClockMoonAge
#WorldClock.MainClockMoonIllumination
#WorldClock.ProfileName
#WorldClock.ProfileIndex
#WorldClock.ProfileCount
```

## Customising

1. Copy `Skins\Generic\WorldClock.xml` into your skin folder as
   `WorldClock.xml`.
2. Adjust positions, fonts and textures.
3. Keep the control IDs and types unchanged.
4. Do not change the window ID.

The clock image controls use `texture>-</texture>` because the plugin supplies
the texture at runtime. A skin may size and position them freely; the plugin
renders at the control's current render size.
