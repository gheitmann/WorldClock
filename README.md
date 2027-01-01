# World Clock for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/other/world-clock
- Original author(s): Micropolis
- Licence: No licence information was published in the original extension listing; the MediaPortal 1.39 port is released under GNU GPL v3 (see LICENSE).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Window layouts are maintained by the MediaPortal 1.39 skin projects; the plugin package ships no skin files.

A clean-room AnyCPU world clock plugin for MediaPortal 1. It renders the clock
faces itself, so the same plugin works with every skin that provides a
`WorldClock.xml`. Seven face types, a main clock and up to six additional
clocks, astronomy data, profiles and an hourly chime are included.

## Features

- **Seven clock faces:** Analog, Digital (seven segment), Text/word clock,
  Binary (BCD), Dice, Enigma rotor and Tron neon.
- **Main clock plus up to six additional clocks.** Every location has its own
  Windows time zone, latitude and longitude.
- **Astronomy:** sunrise, sunset, moon phase, moon age, moon illumination and
  daylight-saving transitions for the main location.
- **Profiles:** any number of named profiles with their own locations, face
  type, 12/24-hour format and options.
- **Hourly chime** (optional, generated bell sound, no external audio files).
- **Original properties:** `#WorldClock.MainClock*` and
  `#WorldClock.AdditionalClock1..6*` are populated exactly as the original
  WorldClock skin expects.
- **Broad skin support:** DefaultWideHD, Backdrop, Titan and the other
  maintained MediaPortal 1.39 skins ship `WorldClock.xml` layouts.
- Settings are stored in `MediaPortal.xml` under the `WorldClock` section as a
  base64-encoded XML document. Old 1.x settings are migrated automatically.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual
installation.

1. Close MediaPortal.
2. Copy `Plugins\Windows\WorldClock.dll` to
   `<MediaPortal>\plugins\windows\WorldClock.dll`.
3. Use a skin that provides `WorldClock.xml` (Titan, DefaultWideHD and the
   other maintained MediaPortal 1.39 skins do).
4. Enable **World Clock** in the MediaPortal plugins list and open it from the
   home or plugins menu.

## Keys

- `LEFT` / `RIGHT` (also `UP` / `DOWN`, `PAGE UP` / `PAGE DOWN`): previous or
  next profile
- `INFO`: cycle the clock face
- `OK` / `SELECT`: toggle seconds
- `MENU` / `CONTEXT MENU`: open the profile and location setup
- `BACK`: leave the window

## Properties

Main clock:

- `#WorldClock.MainClockTime`, `MainClockDate`, `MainClockWeekNumber`
- `MainClockLocation`, `MainClockCoordinatesDegree`, `MainClockTimeZone`
- `MainClockSunriseTime`, `MainClockSunsetTime`, `MainClockMoonPhase`,
  `MainClockMoonAge`, `MainClockMoonIllumination`
- `MainClockDaylightStartDateTime`, `MainClockDaylightEndDateTime`
- `MainClockFaceType`, `MainClockTime24`, `MainClockTime12`

Additional clocks:

- `#WorldClock.AdditionalClock1Enabled` … `AdditionalClock6Enabled`
- `#WorldClock.AdditionalClock1Date` … `AdditionalClock6Date`
- `#WorldClock.AdditionalClock1Location` … `AdditionalClock6Location`
- `#WorldClock.AdditionalClock1TimezoneDescription` …
  `AdditionalClock6TimezoneDescription`

Translations and profile information:

- `#WorldClock.TranslationWeek`, `TranslationSunrise`, `TranslationSunset`,
  `TranslationMoonPhase`
- `#WorldClock.ProfileName`, `ProfileIndex`, `ProfileCount`

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

Requires Windows, .NET Framework 4.x and MediaPortal 1.39.

## Scope

This is a clean-room implementation. It is functionally complete for the
documented WorldClock feature set, but it is not a pixel-identical port of the
original Micropolis plugin: the Enigma and Tron faces are original designs, and
the word clock uses generated English/German phrases rather than the original
bitmap assets. No Micropolis code or binaries are used.

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (WorldClock, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![WorldClock - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![WorldClock - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![WorldClock - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![WorldClock - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
