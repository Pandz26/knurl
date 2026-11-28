# Wheel-building theory, for someone who's never built one

This explains the mechanics behind what Spoke Tension calculates and why,
aimed at someone comfortable with tools but new to wheels. It shows the
maths where there is maths, and says plainly where a figure is a
**convention** - a widely used rule of thumb - rather than a physical law.
None of this replaces your rim or hub manufacturer's own specification;
where they disagree with anything here, follow them.

## Why a wheel is a pre-tensioned structure

A spoke can only pull - it has no meaningful resistance to being pushed
(it would just buckle). So every spoke in a wheel is tightened well before
the wheel ever takes a load. That matters because of what happens when you
sit on the bike.

The intuitive guess is that the hub "hangs" from the spokes above it, the
way a basket hangs from the strings holding it - so the top spokes should
gain tension under load and the bottom ones go slack. That guess is wrong,
and it matters that it's wrong.

What actually happens: the rim is a stiff compression ring. When the wheel
supports a load at the contact patch, the rim carries that load around
almost entirely as a small local *reduction* in compression near the
ground, which shows up as a small tension **loss** in the handful of spokes
nearest the bottom of the wheel - not a tension gain at the top. In careful
measurements (spokes instrumented and read through a full wheel rotation
under a static rider load), the top spokes' tension doesn't move
detectably; only the bottom few change, and even they stay in tension
throughout - they just have less of it while they're near the bottom.
As an illustrative real measurement: one such test used a spoke
pre-tensioned to about 350 lbf; under load, the tension in the spoke
passing through the bottom of the wheel dropped to about 250 lbf - a loss
of roughly the load being carried through that one spoke, not a large
multiple of it. This is a single measured example, not a universal formula
- the exact split of load between all the spokes on the ground side has
been modelled since (finite-element studies, and Jobst Brandt's own
analysis in *The Bicycle Wheel*), but no simple closed-form expression
captures it precisely, so treat any number here as an order-of-magnitude
guide, not a spec.

The practical consequence is the whole reason pre-tension exists: **if a
spoke's static tension is lower than the amount it's asked to shed under
load, it reaches zero tension - goes slack - every time it passes the
bottom of the wheel.** That's the failure mode everything below is guarding
against.

### Too little tension

- **Cyclic slackening.** A spoke that hits zero tension once per wheel
  revolution is being flexed back and forth at its most stressed point -
  the elbow bend at the hub flange - on every single rotation. Metal
  fatigues fastest under *repeated* stress reversals, not steady load, so
  this is the single biggest cause of spokes breaking at the elbow.
- **Nipples unwinding.** A nipple is held in place mostly by friction -
  spoke tension clamps it against the rim bed (and thread friction resists
  rotation). A spoke that's slack, even briefly, momentarily loses that
  clamping force, and vibration on a slack thread lets the nipple rotate
  and back itself off over time. This is why an undertensioned wheel
  "detunes" itself on the road.
- **Going out of true under load.** True (straightness) depends on every
  spoke pulling its share. A spoke too loose to resist load contributes
  little lateral or radial stiffness right when it's needed, so the wheel
  can flex measurably out of true under a rider's weight even if it looks
  fine on the stand.

### Too much tension

- **Rim cracking at the spoke holes.** Each spoke hole is a stress
  concentration in the rim wall. Push tension past what the rim section was
  designed for and cracks initiate there first - this is a fatigue failure,
  so it can take miles to show up even when the wheel was over-tensioned
  from day one.
- **Nipple stripping.** The nipple's threads are small and take the full
  spoke tension in shear. Past the nipple's rated tension the threads can
  strip (round out) rather than the spoke breaking - you'll feel the nipple
  spin free with no resistance and no corresponding tension change.
- **Rim deformation.** Every spoke pulls the rim slightly inward; that's
  fine and expected. Enough total tension, spread unevenly enough, can pull
  the rim out of round (commonly seen as a rim that won't true up - pulling
  one spot in makes another pop out) even before any single spoke hole
  fails.

## Dish: why the two sides run different tensions

A note on terminology before the maths: this document uses "left"/"right" purely
as generic algebra subscripts for "the two sides" - they carry no claim about
which physical side of the bike is meant. Spoke Tension's own UI never labels a
side "Left" or "Right" either, since a wheelbuilder orients by what's attached
to the hub, not by which way they happen to be facing the truing stand. It
labels the two sides by role instead - drive/non-drive for a rear wheel,
rotor/non-rotor for a front disc wheel, or side A/side B (with a note that
equal tension is expected) for a symmetric front rim-brake wheel - while
leaving the underlying data model (and everything below) entirely agnostic to
which is which.

Most hubs aren't centred between their flanges. A rear hub is pushed
sideways to leave room for the cassette; a disc-brake hub (front or rear)
is pushed sideways to leave room for the rotor. Either way, the **rim**
still has to sit centred between the frame's dropouts - so the two flanges
end up sitting at different distances from that centreline. That offset is
called dish.

Here's the consequence for tension, derived from a simple force balance.
Each spoke pulls the rim both radially (inward, toward the hub) and
axially (sideways, toward its own flange). For the rim to actually sit
centred - no net sideways pull - the *total* sideways pull from the left
spokes has to exactly cancel the total sideways pull from the right
spokes.

For a spoke of tension `T` running to a flange offset `s` sideways from the
rim's centreline, over a spoke of length `L`, the sideways (axial)
component of its pull is approximately:

```
axial force ≈ T × (s / L)
```

(this is just resolving the tension vector - for the small angles involved
in a real wheel, `sin θ ≈ s / L` is an accurate approximation). With `n`
spokes evenly split across two sides, the sideways-force balance is:

```
n × T_left × (offset_left / L_left) = n × T_right × (offset_right / L_right)
```

The spoke count cancels, and - this is the point where we take a
convention rather than a fully rigorous step - if you treat the two sides'
spoke lengths as approximately equal (true enough for the purpose; they
usually differ by only a few millimetres), `L_left` and `L_right` cancel
too, leaving:

```
T_left × offset_left = T_right × offset_right

T_left / T_right = offset_right / offset_left
```

That's the ratio Spoke Tension computes from your hub's centre-to-flange
measurements and compares against your actual measured tensions. **This is
a standard simplified model used throughout wheelbuilding, not a
first-principles structural analysis** - a fully rigorous version would
account for the small difference in actual spoke length and bracing angle
between the two sides. Treat the geometric prediction as "roughly here,"
and the measured ratio as ground truth.

The side with the smaller flange offset (usually the drive side on a rear
wheel, or the rotor side on a disc hub) always needs to run at
**noticeably higher tension** than the other side to hold the wheel
centred - that's not a flaw to correct, it's what dish requires.

This is also why Spoke Tension gives each side its **own target window**.
Published tension ranges (a rim manufacturer's figure, or the shipped
presets) describe the high-tension side - Mavic's, for instance, is stated
"on the free wheel side". Judging the low-tension side against that same
range would flag a correctly dished wheel as under-tensioned and suggest
tightening it to drive-side tension, which would pull the rim off-centre.
So a preset lands on the drive (or rotor) side only, and the other side's
window is, by default, *derived* from it by the ratio above - the drive-side
window multiplied by `offset_drive / offset_non-drive`. Without hub flange
offsets there's nothing to derive from, so that side simply has no window
(its corrections only even it out around its own mean) until you either
enter the offsets or type a window for it directly. On a symmetric front
rim-brake hub the ratio is 1, so a preset applies to both sides.

## Why tension evenness is judged within a side, never across sides

Because of dish, the two sides are *supposed* to sit at different absolute
tensions - that's the entire content of the section above. Averaging left
and right readings together produces a number that doesn't describe either
side's actual target, and it can hide a real problem: a wheel can have a
perfectly reasonable-looking pooled average while one side is dangerously
uneven and the other is dead flat. Evenness - the standard deviation that
tells you how consistent the build is - only means something when it's
computed against spokes that are all supposed to be at roughly the same
tension as each other, which is only true within one side.

## Why meter readings need a conversion table, not a formula

A deflection-style tension meter doesn't measure tension directly - it
measures how far a spoke bows sideways under a fixed test force, then
reports that deflection as a unitless number. How much a spoke bows for a
given force depends on its bending stiffness, which depends on its gauge,
its cross-section (round vs. bladed), and exactly where along its length
the meter's jaws sit - all of which vary by spoke type in ways that don't
reduce to one clean equation. Meter manufacturers handle this the same way
you should: empirically, by tensioning a sample spoke of each known type on
a calibrated rig and recording the reading at known tensions, producing a
lookup table (a calibration chart) rather than a formula. Spoke Tension
follows the same approach - see [`docs/spoke-tension.md`](./spoke-tension.md)
for the calibration-table format and how to enter your own meter's chart.

## Nipple rotation and the correction estimate

Turning a nipple effectively shortens or lengthens the spoke by drawing it
further into (or backing it out of) the threaded section, and a spoke under
tension behaves - to a good approximation - like a simple elastic rod. That
gives Hooke's law:

```
ΔT ≈ (A · E / L) · Δx
```

where `A` is the spoke's cross-sectional area at its thinnest point (the
"thin section" - its stated gauge for a plain spoke, or the middle butted
gauge for a butted one, since that's the most compliant part and dominates
how much the spoke stretches for a given force), `E` is steel's Young's
modulus (taken as 200 GPa here, standard for stainless spoke wire), `L` is
the spoke's length, and `Δx` is the axial length change from turning the
nipple. One full turn moves the nipple along the thread by one thread
pitch - for the common 56 TPI (threads per inch) spoke nipple thread, that's
`25.4 mm ÷ 56 ≈ 0.454 mm` per turn (thread pitch is configurable, since not
every nipple uses 56 TPI).

**The real-world change is smaller than this predicts**, consistently. A
turn of the nipple doesn't convert entirely into spoke stretch, because
some of that motion is absorbed elsewhere first:

- **Spoke bedding** - a new or recently-adjusted spoke's contact points
  haven't fully seated yet, so early turns take up slack rather than
  stretching the spoke.
- **Elbow seating** - the spoke elbow beds further into the hub flange hole
  under increasing tension.
- **Rim deflection** - the rim itself flexes locally at the nipple under
  the new force, absorbing some of the intended displacement as rim
  movement instead of spoke stretch.
- **Thread compliance** - the threaded joint between nipple and spoke (and
  nipple and rim bed) has its own small elastic give.

Spoke Tension accounts for this with a single **efficiency factor**
(default 0.65 - meaning real tension change is modelled as roughly 65% of
the ideal-elastic prediction), applied to scale up the estimated turns
needed. **This factor is a convention, not a derived constant** - it's
tuned by feel across typical builds, not measured for your specific wheel,
so treat every correction estimate as a starting point to check with your
tension meter after turning, not a number to trust blindly. The estimate is
always rounded to the nearest eighth-turn, because that's what you can
actually feel and count at the spoke wrench.

Which way is "tighten" trips up almost everyone the first time. Viewed from
outside the rim (the tyre side, looking at the nipple head), turning the
nipple clockwise tightens it. On a truing stand you're usually working from
the hub side, where the nipple is effectively upside down, so the same
tightening turn looks anticlockwise
([Park Tool, *Wheel Truing*](https://www.parktool.com/en-us/blog/repair-help/wheel-and-rim-truing)).

## What this tool does not do

Spoke Tension measures and analyses **tension only**. Building a wheel also
requires:

- **Lateral true** - the rim running straight side-to-side.
- **Radial true** - the rim running round, without high or low spots.
- **Dish** (as a physical centring check, not just the tension-ratio
  prediction above) - the rim actually sitting centred between the
  dropouts, checked with a dish tool or against the frame.

These are separate physical measurements this tool doesn't take, and they
are not independent of tension or of each other: tightening any one spoke
to fix tension also pulls the rim slightly toward that spoke, which moves
true and dish. Building a wheel is an iterative process of adjusting all of
these together, not tension-then-true-then-dish in strict sequence. Use
this tool for what it's good at - telling you which spokes are off-tension
and by roughly how much - alongside a truing stand and dish gauge, not
instead of them.
