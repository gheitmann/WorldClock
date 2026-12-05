# World Clock for MediaPortal 1.39

A clean-room AnyCPU world clock plugin for MediaPortal 1. It shows digital
clocks for up to ten configurable locations, with date and UTC offset.

## Features

- Up to ten locations from a predefined list (Berlin, London, Moscow, Dubai,
  New Delhi, Singapore, Tokyo, Sydney, New York, Chicago, Denver, Los Angeles,
  Sao Paulo)
- 24-hour or 12-hour format
- Optional seconds and date/UTC offset
- Updates once per second
- Settings in `MediaPortal.xml` under the `WorldClock` section
- DefaultWideHD, Backdrop, Titan, Apollo and PureVisionHD skins included; a generic fallback covers all other installed skins (see `SKINNING.md`)

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual installation.


1. Close MediaPortal.
2. Copy `Plugins\Windows\WorldClock.dll` to
   `<MediaPortal>\plugins\windows\WorldClock.dll`.
3. Copy `Skins\Backdrop\WorldClock.xml` to
   `<MediaPortal>\skin\Backdrop\WorldClock.xml`.
4. Enable **World Clock** in the MediaPortal plugins list and open it from the
   home or plugins menu.

## Keys

- `INFO`: toggle seconds
- `MENU`: open the location/format setup
- `REFRESH`: update immediately
- `BACK`: leave the window

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

Requires Windows, .NET Framework 4.x and MediaPortal 1.39.

## Scope

This is a digital world clock, not a pixel-identical port of the original
Micropolis WorldClock. Analog/binary/dice clock faces, sunrise/sunset and moon
phases are intentionally not included in 1.0.0.

## Licence

GNU GPL v3. See `LICENSE`.
