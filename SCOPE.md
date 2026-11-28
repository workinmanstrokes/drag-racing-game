# Scope freeze — Drag Racing Game

Tester update (VEX, 1/10, suggestion 795): freeze scope until the smallest
drivable slice is playable — no multiplayer, car roster or extra tracks —
then re-test, and only then plan the next feature. This file is that freeze,
written down so a future change can be checked against it.

## In scope (the slice that must work first)

- One straight drag strip, one car, one Christmas-tree launch.
- Hold-to-accelerate, manual shift-up, RPM / speed HUD, finish-line timing.
- Elapsed time, reaction time, false-start / red-light handling.
- Instant restart after a run (R) — no menu reload.
- Target time (fixed, default 12.5 s) with win/lose, persisted best time.
- One tuning variable: launch RPM.
- Replay hook only: top-5 run records, win streak vs the target, and the
  instant rematch — the reason to run again is beating your own best, your
  records, or your streak.

## Out of scope until the re-test gate passes

- Multiplayer (any form).
- Car roster, car selection, car unlocks.
- Extra tracks, environments or race modes.
- Shop, currency, purchases.
- Upgrades beyond launch RPM.
- Difficulty levels and unlockable content — the replay hook is records,
  streak and rematch, not progression systems; those stay out until the
  slice is proven.

## Re-test gate — nothing new until all of this passes

1. Every check in `BUILD-AND-TEST.md` section 3 passes on a real Windows
   PC build (not just in the editor).
2. A 30-second gameplay video shows the full loop (section 2 of
   `BUILD-AND-TEST.md`), including the results screen with records and
   streak, and an instant rematch with R.
3. The Game Test Lab re-tests the build and the slice is playable.
4. The results are written into `BUILD-AND-TEST.md` section 4 and the
   README's Works list.

Only after the gate passes may the next feature be planned — and it is
planned as one small addition at a time, each re-tested the same way, not
as a batch of roster / shop / multiplayer work.
