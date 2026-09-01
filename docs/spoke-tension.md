# Spoke Tension: the conversion table, and using your own meter

Spoke Tension reads a bicycle wheel's spoke tension two ways: **direct kgf**
entry (for meters that already read in kgf, e.g. a DT Swiss Tensio), or
**meter reading** entry for deflection-style meters (e.g. a Park Tool TM-1),
whose unitless deflection number maps to kgf non-linearly and differently per
spoke gauge. This doc covers the second case — the conversion table — and how
to replace it with your own meter's calibration chart.

## Why a table, not a formula

A deflection meter measures how far a spoke bows under a fixed sideways
force. That deflection-to-tension relationship isn't linear, and it depends
on the spoke's gauge and shape (round vs. bladed, 1.8mm vs. 2.0mm, etc.) —
so there's no single formula. Meter manufacturers instead publish a
calibration chart per spoke type: a table of (reading, kgf) pairs. Everything
in between is found by interpolation.

## How Knurl models this

Three types in `src/Knurl.SpokeTension.Core`:

- **`Profiles/SpokeProfile.cs`** — one spoke type's calibration curve: an
  `Id`, `DisplayName`, `Description`, an ordered list of
  `CalibrationPoints` (`Reading`, `Kgf`), and an `Unverified` flag with a free
  -text `Comment`.
- **`Profiles/SpokeProfileCatalog.cs`** — parses and validates a JSON file of
  profiles (schema below).
- **`Conversion/TensionConverter.cs`** — `ToKgf(profile, reading)` and
  `ToReading(profile, kgf)`, both using monotonic piecewise-linear
  interpolation between calibration points. Neither ever extrapolates: a
  value outside the table's calibrated range comes back with
  `ConversionStatus.BelowRange` or `AboveRange` instead of a guessed number.
  Calibration points must be strictly ascending in `Reading` and monotonic
  (all non-decreasing or all non-increasing) in `Kgf` — `TensionConverter`
  validates this and throws a clear error if a profile is malformed.

All of this is unit-tested in `tests/Knurl.SpokeTension.Core.Tests` —
interpolation at/between/outside calibration points, round-trips, and
malformed-table rejection.

## The profile file

Profiles load from JSON rather than being hard-coded, so you can edit them
without touching C#. That file will ship at
`src/Knurl.SpokeTension/wwwroot/data/spoke-profiles.json` alongside the
calculator UI (still to come). Its shape — already enforced by
`SpokeProfileCatalog`:

```json
{
  "profiles": [
    {
      "id": "round-2.0",
      "displayName": "Round 2.0mm",
      "description": "Round 2.0mm plain-gauge spoke",
      "unverified": true,
      "comment": "Placeholder — replace calibrationPoints with the chart supplied with your meter before trusting this profile.",
      "calibrationPoints": [
        { "reading": 10, "kgf": 50 },
        { "reading": 15, "kgf": 75 },
        { "reading": 20, "kgf": 105 }
      ]
    }
  ]
}
```

The values above are illustrative only — **do not use them to build a
wheel.** Any profile shipped with `"unverified": true` is a placeholder, and
the app shows a visible warning banner whenever one is selected.

## Replacing a profile with your meter's real chart

1. Find your meter manufacturer's calibration chart for the spoke gauge
   you're using (usually a printed insert or a PDF on their site — for a
   Park Tool TM-1, this is the chart keyed by spoke gauge in the manual).
2. For that spoke gauge, list every (reading, kgf) pair from the chart as a
   `calibrationPoints` entry, **in ascending order of `reading`**.
3. Check the `kgf` column is monotonic — all increasing or all decreasing as
   `reading` increases. If it isn't, you've transcribed something wrong;
   `TensionConverter` will refuse to load a table that isn't.
4. Set `"unverified": false` and update or remove the `comment` field once
   you've verified the numbers against the chart.
5. Give the profile a clear `id` and `displayName` per spoke gauge/type (e.g.
   `"round-1.8"`, `"bladed-0.9x2.0"`) — you'll pick between them per build.

Readings are entered to 0.5 precision (`TensionConverter.ReadingStep`); enter
your chart's readings at whatever precision it publishes and the calculator
rounds input to the nearest half.

## Direct kgf mode

If your meter already reads in kgf, switch the build's entry mode to
**direct kgf** — this bypasses `TensionConverter` and the profile table
entirely, so no calibration chart is needed.
