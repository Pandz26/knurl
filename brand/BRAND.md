# Knurl brand guide

**Positioning:** Precision-grip tools for people who work with their hands.

Knurl is the shared identity for every small tool in this repo. The mark is a
circular badge — a ring with a clipped diamond-grid texture, like the knurled
grip on a dial knob or tool handle. Flat geometry only: no gradients, no
illustration, no drop shadows on the mark itself.

All values below are sourced from [`tokens.json`](./tokens.json). That file is
the single source of truth — never hand-type a hex, px, or font name in a
component; consume the generated CSS custom properties instead.

## Logo

- `logo.svg` — full lockup (mark + "knurl" wordmark), for headers and READMEs.
- `logo-mark.svg` — mark only, for compact placements (nav bar, loading state).
- `favicon.svg` — coarser diamond pattern with an opaque dark background, tuned
  to stay legible at 16–32px in a browser tab.

**Do**

- Keep the mark's ring + diamond-grid pattern in `primary` orange (`#FF7A1A`),
  unchanged across light and dark theme.
- Let the wordmark inherit `currentColor` so it adapts to the surrounding
  theme's `text` color.
- Give the mark clear space of at least half its own width on every side.
- Scale the mark proportionally; never stretch it non-uniformly.

**Don't**

- Don't recolor the mark's ring or diamond pattern — orange is the one brand
  constant that never shifts between themes.
- Don't add a gradient, drop shadow, bevel, or outline glow to the mark.
- Don't place the mark on a busy photographic or textured background — it's
  designed to sit on a flat `surface` or `surface-alt` tone.
- Don't recreate the mark at a coarser or finer pattern density than the
  three shipped variants; add a new variant to `brand/` instead of improvising
  inline.

## Colour

- `primary` (orange) is for calls-to-action, focus rings, and the brand mark
  only — never as a large background fill, so it stays meaningful as "this is
  the actionable thing."
- `accent` (teal) is for secondary emphasis: links, active/selected states,
  gauge-needle highlights. Reserve it so it doesn't compete with `primary`.
- `pass` / `warn` / `fail` are reserved exclusively for tolerance/status
  states (e.g. a spoke-tension reading in/near/out of range). Don't reuse them
  for decoration or unrelated UI accents — their meaning has to stay reliable.
- `surface` / `surface-alt` give elevation via a flat tone shift, not shadows
  alone. Use `surface-alt` for anything raised one level above the page.

## Typography

- `IBM Plex Sans` for all UI text — labels, buttons, body copy, headings.
- `IBM Plex Mono` for **every** live numeric readout (tension values, gauge
  numbers, measurements) so digits don't jitter in width as they update.
- Never drop below `text-base` (16px) on a form input — smaller sizes trigger
  iOS Safari's auto-zoom on focus, which is disruptive on a phone screen.

## Spacing & shape

- Use the 4px spacing scale (`space-1`…`space-8`) for all margins, padding,
  and gaps — no arbitrary pixel values.
- Radii stay small (`radius-sm` 2px, `radius-md` 4px, `radius-lg` 8px).
  Knurl reads as a machined tool, not a soft consumer app — resist rounding
  things further than the scale allows.
- Elevation is a 1px border plus a tight shadow (see `tokens.json`), not a
  large diffuse drop shadow — diffuse shadows disappear on the near-black
  dark-theme surface.
