# Radiosonde Decoder (SDR# plugin) – phase 1: Vaisala RS41

Decodes the telemetry of Vaisala RS41 radiosondes (RS41-SG, RS41-SGP; RS41-SGM encrypted frames are detected only)
from the channel tuned in SDR#. Menu: Plugins -> `FFT : Radiosonde Decoder`.

## Use

1. Tune the VFO to the sonde (400–406 MHz), mode NFM, filter bandwidth at least 12.5 kHz. The plugin takes the IQ at
   `PreIF` (before the channel filter), so the filter only sets the rate; below 17,500 S/s the panel reads
   "Rate too low".
2. Tick **Enabled**. The status reads "Searching for sync", then "Synchronized".
3. Enter **My Latitude / Longitude / Altitude** (WGS84, altitude above the ellipsoid) for distance, azimuth and
   elevation. Latitude = longitude = 0 means "not set".
4. **CSV Log** writes one row per decoded frame; **Debug Log** writes one line per frame attempt. Both go to
   **Log Folder** (default `<SDR# folder>\Radiosonde`), named `Radiosonde_<UTC start>.csv` and
   `Radiosonde_<UTC start>_debug.txt`.
5. **Reset** (circular arrow) forgets the sonde: calibration, counts, values. **Export** (arrow into tray) saves a
   copy of the current CSV file.

The host's audio is not touched.

## Phase 2: map, tracks, exports, TCP output

- **Map** (toggle with the map icon in the plugin window): a front panel, docked or floating; SDR# remembers its
  place and size in its layout. Hiding it keeps the tracks; when it is shown again the whole track is drawn.
  WebView2 (Microsoft Edge WebView2 Runtime, installed with Windows 11) shows a Leaflet page embedded in the plugin.
  - Layers: OpenStreetMap, OpenTopoMap (no API key). Tiles are cached in `<SDR# folder>\Radiosonde\TileCache`, fetched
    only when in view, with the User-Agent `SDRSharp.Radiosonde/1.0`, 2 downloads at a time, cache lifetime from the
    server's `Cache-Control` / `Expires` (7 days without them), expired tiles revalidated with `If-None-Match` /
    `If-Modified-Since`. Offline: cached tiles are shown while their lifetime lasts; expired OpenTopoMap tiles are also
    shown, expired OpenStreetMap tiles are not (its tile policy does not permit offline use).
  - Sonde marker by flight phase (balloon = ascent / unknown, parachute = descent, cross = landed), ascent red,
    descent blue, launch (S, first position) and burst (B, highest point) markers, my position with a line to the
    active sonde and distance / azimuth / elevation in the corner, tooltip on the sonde, popup with the full telemetry
    on the sonde or any track point (and the ascent wind of its altitude layer). Several sondes: one track per serial,
    the active (heard last) one highlighted, the legend lists them. Buttons: Follow (a manual pan stops it), Me,
    Clear, GPX, KML.
- **Flight phase** (`FlightPhaseDetector`): ascent after 10 frames climbing >= 2 m/s; burst after 10 frames falling
  <= -2 m/s with the sonde 100 m below its highest point (the burst point is the highest point); landed after 30
  frames with |climb| < 1 m/s. Events are written to the debug log.
- **Wind profile** (phase 3 preparation): during the ascent, mean east / north GPS velocity per 250 m layer; each
  closed layer is written to the debug log (`wind 12000-12250 m: 24.8 m/s from 262 deg (12 frames)`) and shown in
  the popups. No prediction is computed.
- **Exports** (plugin window and map): GPX 1.1 (track with `ele` and `time`; waypoints launch, burst, last) and
  KML 2.2 (ascent and descent as separate styled lines, `altitudeMode` absolute, `extrude` 1; the same points).
  File name `<serial>_<yyyyMMdd>`, default folder `<SDR# folder>\Radiosonde\Export` (setting). Heights are the GPS
  heights above the WGS84 ellipsoid; KML `absolute` means above sea level, so the 3D track in Google Earth sits higher
  by the local geoid height (about 45-50 m in central Europe).
- **TCP output** (JSON Lines): one object per decoded frame, sent to host:port; reconnects every 5 s, keeps the last
  120 lines while disconnected. Fields: `serial, frame, time, lat, lon, alt, climb, speed, heading, temp, humidity,
  pressure, pressure_estimated, sats, battery` (`null` = no value).
- Tracks are kept in memory until Clear or the end of the SDR# session.

## Signal chain

`PreIF` IQ -> `IQResampler` to 48,000 S/s (DSP thread) -> ring of 100 ms blocks -> decoder worker:
channel filter 14 kHz -> FM discriminator (Hz) -> low-pass 3.6 kHz -> `BitSlicer` (envelope-midpoint threshold,
zero-crossing clock recovery, 4800 Bd) -> 64-bit sync search (up to 8 bit errors, either polarity) -> 320 / 518
bytes, de-whitening -> Reed-Solomon RS(255,231) x 2 -> blocks with CRC-16 -> `SondeFrame`.

Components: `ISondeDecoder` (one per sonde model; `Rs41Decoder` now), `ISondeFrameSink` (the "new frame" event:
`FrameDecoded` per decoded frame, `FrameAttempted` per attempt), `SondeFrame` (model-independent data), `DecoderStatus`,
`SondeLogger` (CSV + debug, own thread), `ProcessorPanel` (UI).

## CSV columns

`time_utc` (GPS time - 18 leap seconds), `frame`, `lat`, `lon` (deg), `alt_m` (WGS84 ellipsoid), `climb_m_s`,
`speed_m_s`, `heading_deg`, `temp_c`, `rh_pct`, `pressure_hpa`, `pressure_estimated` (1 = from the GPS altitude
through the standard atmosphere: RS41-SG without a pressure sensor), `sats`, `battery_v`. Empty = not in that frame
(PTU stays empty until all 51 calibration fragments are in).

## Debug log

One line per frame attempt: receive time (UTC), sync bit errors, polarity, standard / extended, frequency offset (Hz),
Reed-Solomon bytes corrected per codeword (`FAIL` = uncorrectable), frame number, then every block as
`type(length):OK|CRC`. Event lines: restart (rate change), input ring overflow, user reset.

## Sources and licences

No official specification of the RS41 exists. The plugin is a re-implementation in C# from these reverse-engineered
decoders; no source file was copied.

| Source | Licence | Used for |
|---|---|---|
| dbdexter-dev/sondedump, https://github.com/dbdexter-dev/sondedump (copied to `..\ref\sondedump`) | MIT, Copyright (c) 2023 dbdexter-dev | primary: frame layout, whitening sequence, Reed-Solomon parameters, block layouts, calibration offsets (credited there to einergehtnochrein/ra-firmware), T / RH / P formulas, ECEF conversion, standard atmosphere, dew point |
| rs1729/RS, `demod/mod/rs41mod.c`, https://github.com/rs1729/RS (copied to `..\ref\RS`) | GPL-3.0 | cross-check of the constants: header bytes, block positions, calibration fragment handling, subtype position, pressure polynomial; the offset of the pressure sensor temperature |
| projecthorus/radiosonde_auto_rx | GPL-3.0 (from the repository page; the LICENSE file was not read) | not used |

The plugin's code follows sondedump's algorithms and is therefore offered under the MIT licence terms of that source;
the MIT notice is:

> Copyright (c) 2023 dbdexter-dev. Permission is hereby granted, free of charge, to any person obtaining a copy of
> this software and associated documentation files (the "Software"), to deal in the Software without restriction,
> including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
> copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following
> conditions: The above copyright notice and this permission notice shall be included in all copies or substantial
> portions of the Software. THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND.

### Components of phase 2

| Component | Licence | Notes |
|---|---|---|
| Leaflet 1.9.4, https://leafletjs.com | BSD-2-Clause, Copyright (c) 2010-2023 Volodymyr Agafonkin, (c) 2010-2011 CloudMade | embedded (`Map\leaflet.js`, `leaflet.css`, `images\`); full text in `Map\LEAFLET-LICENSE.txt` |
| Microsoft.Web.WebView2 1.0.4370.26 (NuGet) | Microsoft BSD-3-Clause-style licence, Copyright (C) Microsoft Corporation | `Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` beside the plugin; `WebView2Loader.dll` embedded and written to `<SDR# folder>\Radiosonde\WebView2Loader` at run time |
| OpenStreetMap tiles | data ODbL, (c) OpenStreetMap contributors | tile usage policy: https://operations.osmfoundation.org/policies/tiles/ |
| OpenTopoMap tiles | CC-BY-SA 3.0, (c) OpenTopoMap; data (c) OpenStreetMap contributors, SRTM | https://opentopomap.org/about |

## Where the plugin differs from sondedump

- Pressure sensor temperature read at PTU payload offset 38 (rs41mod.c); sondedump reads 39. sondedump's PTU layout
  totals 44 bytes for a 42-byte block; rs41mod's fits it. Unverified on a recording of an RS41-SGP.
- UTC = GPS time - 18 s; sondedump shows GPS time (18 s later).
- PTU is not computed until all 51 calibration fragments are in; sondedump starts from built-in default calibration.
- A Reed-Solomon error located in the zero padding of a standard frame counts as uncorrectable.
- Standard atmosphere: the seventh layer starts at 71 km (US Standard Atmosphere 1976); sondedump has 77 km.
  No effect below 71 km.
- Demodulator: own design (above), not sondedump's Gardner loop.
