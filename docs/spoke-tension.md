# Spoke Tension: the conversion table, and using your own meter

Spoke Tension reads a bicycle wheel's spoke tension two ways: **direct kgf**
entry (for meters that already read in kgf, e.g. a DT Swiss Tensio), or
**meter reading** entry for deflection-style meters (e.g. a Park Tool TM-1),
whose unitless deflection number maps to kgf non-linearly and differently per
spoke gauge. This doc covers the second case - the conversion table - and how
to replace it with your own meter's calibration chart.

## Simple and Advanced modes

New builds start in **Simple mode**, for someone who just wants to balance a
wheel. It asks four things - which wheel, how many spokes, what the meter
shows, and (for a chart-style meter) the spoke type - then takes one reading
per spoke and answers in plain English: a one-line summary per side, and a
numbered list of which spokes to tighten or loosen, aiming at a number on
*your* meter where the conversion table covers it.

Simple mode balances each side around **its own average**. It deliberately
doesn't check target tension windows, so it can tell you a wheel is even but
not whether it's tight enough overall - the app says so. Turning on
**Advanced options** brings back everything else: target windows and
presets, the variance setting, hub/rim/lacing geometry, turn estimates, the
chart, and the detailed stats, with the trade terms shown in brackets next to
the plain ones. The mode is saved with each build. A build saved or exported
before modes existed opens in Advanced, so it keeps the checks it had.

Settings entered in Advanced keep applying when you switch back to Simple -
a rim tension limit still raises its warning, for example - and Simple mode
lists which ones are in use, so a hidden panel never quietly changes the
answer.

When there's no turn estimate (no hub and rim measurements), each step says
to turn at most a quarter turn before re-measuring
(`SpokeBuild.SuggestedTurnStep`, following
[Park Tool's truing guide](https://www.parktool.com/en-us/blog/repair-help/wheel-and-rim-truing)).

## Why a table, not a formula

A deflection meter measures how far a spoke bows under a fixed sideways
force. That deflection-to-tension relationship isn't linear, and it depends
on the spoke's gauge and shape (round vs. bladed, 1.8mm vs. 2.0mm, etc.) -
so there's no single formula. Meter manufacturers instead publish a
calibration chart per spoke type: a table of (reading, kgf) pairs. Everything
in between is found by interpolation.

## How Knurl models this

Three types in `src/Knurl.SpokeTension.Core`:

- **`Profiles/SpokeProfile.cs`** - one spoke type's calibration curve: an
  `Id`, `DisplayName`, `Description`, an optional `Meter` (which physical
  meter this table came from, so profiles stay unambiguous if you ever own
  a second one), an optional `Source` (where the numbers came from, e.g. a
  printed conversion card), an ordered list of `CalibrationPoints`
  (`Reading`, `Kgf`), and an `Unverified` flag with a free-text `Comment`.
- **`Profiles/SpokeProfileCatalog.cs`** - parses and validates a JSON file of
  profiles (schema below).
- **`Conversion/TensionConverter.cs`** - `ToKgf(profile, reading)` and
  `ToReading(profile, kgf)`, both using monotonic piecewise-linear
  interpolation between calibration points. Neither ever extrapolates: a
  value outside the table's calibrated range comes back with
  `ConversionStatus.BelowRange` or `AboveRange` instead of a guessed number.
  Calibration points must be strictly ascending in `Reading` and monotonic
  (all non-decreasing or all non-increasing) in `Kgf` - `TensionConverter`
  validates this and throws a clear error if a profile is malformed.

All of this is unit-tested in `tests/Knurl.SpokeTension.Core.Tests` -
interpolation at/between/outside calibration points, round-trips, and
malformed-table rejection.

## The profile file

Profiles load from JSON rather than being hard-coded, so you can edit them
without touching C#. That file ships at
`src/Knurl.SpokeTension/wwwroot/data/spoke-profiles.json`. Its shape -
already enforced by `SpokeProfileCatalog`:

```json
{
  "profiles": [
    {
      "id": "toopre-tlp03-round-2.0",
      "displayName": "TOOPRE TL-P03 - Round 2.0mm",
      "description": "Round 2.0mm plain-gauge spoke",
      "meter": "TOOPRE TL-P03",
      "source": "TOOPRE TL-P03 printed conversion card (Convertible Table)",
      "unverified": false,
      "calibrationPoints": [
        { "reading": 22, "kgf": 49 },
        { "reading": 23, "kgf": 56 },
        { "reading": 24, "kgf": 63 }
      ]
    }
  ]
}
```

`meter`, `source`, and `comment` are all optional - a placeholder profile
that isn't tied to a real meter typically omits `meter`/`source` and uses
`comment` instead to explain what's missing. Any profile shipped with
`"unverified": true` is a placeholder, and the app shows a visible warning
banner whenever one is selected.

The shipped file currently ships six real, verified profiles (round 1.5mm
through 2.3mm) transcribed from a TOOPRE TL-P03's printed conversion card,
plus one remaining placeholder (a bladed profile) still flagged
`"unverified": true` until its own real chart is entered.

## Replacing a profile with your meter's real chart

1. Find your meter manufacturer's calibration chart for the spoke gauge
   you're using (usually a printed insert or a PDF on their site - for a
   Park Tool TM-1, this is the chart keyed by spoke gauge in the manual).
2. For that spoke gauge, list every (reading, kgf) pair from the chart as a
   `calibrationPoints` entry, **in ascending order of `reading`**. A blank
   cell in the printed chart means that reading is outside what's
   measurable for that gauge - the table should simply start and end where
   the printed column does. Don't extrapolate or fill in a guessed value.
3. Check the `kgf` column is monotonic - all increasing or all decreasing as
   `reading` increases. If it isn't, you've transcribed something wrong;
   `TensionConverter` will refuse to load a table that isn't.
4. Set `"unverified": false`, set `meter` to the meter's name, set `source`
   to where the numbers came from (e.g. `"<Meter name> printed conversion
   card"`), and update or remove the `comment` field once you've verified
   the numbers against the chart.
5. Give the profile a clear `id` and `displayName` that includes the meter
   (e.g. `"toopre-tlp03-round-1.8"` / `"TOOPRE TL-P03 - Round 1.8mm"`), so
   profiles stay unambiguous if you ever own a second meter.

Readings are entered to 0.5 precision (`TensionConverter.ReadingStep`); enter
your chart's readings at whatever precision it publishes and the calculator
rounds input to the nearest half.

## Troubleshooting a reading outside the profile's range

`TensionConverter` never extrapolates - a reading outside the selected
profile's calibrated range always comes back as a clear "above range" or
"below range" status rather than a guessed number, and the calculator shows
the profile's valid reading range near the input tables before you enter
anything, so you can catch a mismatch before it happens. If a reading still
falls outside that range, the calculator's advisory lists the likely causes
in order of how often each one turns out to be it:

- **Falls above the range**: most likely the wrong gauge profile is
  selected (a thinner gauge reads higher for the same tension than a
  thicker one), then a butted spoke measured on the wrong column of the
  chart (some charts print separate columns per butted gauge), and only
  then genuinely excessive tension.
- **Falls below the range**: most likely a slack spoke, or the wrong gauge
  profile selected.

Re-check the selected profile and which column of your meter's chart you're
reading from before assuming the spoke itself is the problem.

## Direct kgf mode

If your meter already reads in kgf, switch the build's entry mode to
**direct kgf** - this bypasses `TensionConverter` and the profile table
entirely, so no calibration chart is needed.
