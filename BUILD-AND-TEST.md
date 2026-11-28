# Build and test path

This is the release / test path VEX asked for: how to turn this repo into a
verified Windows PC build and a 30-second gameplay video, and what has to
pass before the next feature is allowed in. Nothing in this file is claimed
as done — fill the results table in from a real run on a Windows PC.

## Scope freeze (VEX suggestion 795)

Until every check in the acceptance checklist passes on a real build,
do not add a car roster, shop, upgrades beyond launch RPM, unlocks, extra
tracks, a ghost car, or multiplayer. Those are the scope-creep items VEX
flagged; the core loop has to drive first, before the game gets bigger.

The freeze lifts only when **both** of these are true:

1. Every acceptance check below passes on a real Windows build (fill in
   the results table from that run).
2. A fresh Game Test Lab re-test confirms the slice is playable.

Only then is the next feature planned — and it is planned as one small
slice at a time, re-tested the same way, not as a batch of new systems.

## 1. Windows PC build

1. Open the project in Unity 2022.3 LTS (see README.md — the original
   Scofather/DragRacingGame project's exact version is still unverified;
   confirm it before a release build).
2. Open `Assets/Scenes/DragStrip.unity`.
3. Press Play in the editor first: the strip, car, Christmas tree, HUD and
   audio are built at runtime, so the scene should play with no setup.
4. File > Build Settings, add `Assets/Scenes/DragStrip.unity`.
5. Target Platform: **PC, Mac & Linux Standalone**, Target: **Windows**,
   Architecture: **x86_64**.
6. Build to `Builds/Windows/DragRacingGame.exe` and run it.

## 2. 30-second gameplay video

Record one continuous run with any screen recorder (Windows Game Bar:
Win + Alt + R, or OBS):

1. Show the strip view, the Christmas tree and the HUD.
2. Wait for the tree, launch on green, hold Space, shift with E at least
   once, cross the finish line.
3. Show the results screen (elapsed time, reaction time, win/lose, best
   time), then press R for an instant restart.
4. Save the clip and note the build it came from in the results table
   below (or link it here once it exists).

## 3. Acceptance checklist

| # | Check | Expected |
| - | ----- | -------- |
| 1 | Press Play in the editor | No errors; strip, car, tree and HUD visible |
| 2 | Christmas tree counts down | Three amber lights, one beep each, then green + higher beep |
| 3 | Hold Space on green | Car accelerates, RPM and speed rise, engine tone rises |
| 4 | Press E while running | Gear goes up, RPM drops |
| 5 | Cross the finish line | Results screen shows elapsed time, reaction time, win/lose, best time |
| 6 | Press Space before green | Red light, false-start buzz, "FALSE START" shown |
| 7 | Press R at any time | Instant restart, back to staging, no menu reload |
| 8 | Change launch RPM, run again | Elapsed time changes; best time records the tuning that set it |
| 9 | Quit and reopen the game | Best time is still shown (persisted on-device) |
| 10 | Windows build from section 1 | `DragRacingGame.exe` runs the same loop as the editor |
| 11 | Finish a run, press R | Instant rematch: same rival, same target, streak and records shown |
| 12 | Change difficulty tier, run, quit, reopen | Rival name and target change with the tier; best time per difficulty persists |
| 13 | Scope gate | No roster, shop, unlocks, extra tracks, ghost car or multiplayer in the build |

## 4. Results

Fill in from real runs — do not copy the target time here as a result.

| Date | Unity version | Build | Difficulty / Rival | Launch RPM | Elapsed | Reaction | Win / Lose | Notes |
| ---- | ------------- | ----- | ------------------ | ---------- | ------- | -------- | ---------- | ----- |
| | | | | | | | | |
