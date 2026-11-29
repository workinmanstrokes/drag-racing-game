# Drag Racing Game

> One strip, one car, one perfect launch — beat your best time.

A Windows PC drag-racing game built in Unity (C#) with the Unity Input System.
This repo is the next update for the existing Unity drag-racing project
(Scofather/DragRacingGame): it turns the unverified skeleton into the smallest
drivable proof — one straight strip, one car, a Christmas-tree launch,
accelerate/shift driving and finish-line timing — then adds a target-time
rival, a persisted best time, and one tuning variable.

No car roster, shop or multiplayer until this loop works. The freeze is
written down in `SCOPE.md`, with a re-test gate: nothing new is planned
until the acceptance checklist passes on a real Windows build and the Game
Test Lab re-tests the slice.

## What it is

- One straight drag strip with a Christmas-tree launch sequence.
- One car: hold to accelerate, shift up manually, watch RPM and speed.
- Finish line with elapsed time, reaction time and false-start (red-light) handling.
- Instant restart after a run — no menu reload.
- A target time to beat, with a win/lose result and a persisted best time.
- One tuning variable: launch RPM, adjustable before a run.
- A replay hook: top-5 run records and a win streak vs the target, shown
  on the strip and results screen, with an instant rematch (R) to beat
  your own best time.
- A visible 3D Christmas tree beside the start line — three amber lights and
  a green light that follow the race state in the scene, not just in the HUD.
- Procedural audio, no audio assets shipped: tree beeps, a green beep, a
  false-start buzz, a finish note, and an engine tone that follows RPM
  (`Assets/Scripts/DragRacingAudio.cs`).

## Unity version

- **Unity 2022.3 LTS** (recommended; confirm against the original
  Scofather/DragRacingGame project — the original repo ships no README, so
  its exact version is still unverified).
- **Scene to open:** `Assets/Scenes/DragStrip.unity`
- **Packages required:** Input System (Project Settings > Player >
  Active Input Handler: Input System Package (New)).

## First run (no setup)

1. Open the project in Unity 2022.3 LTS.
2. Open `Assets/Scenes/DragStrip.unity`.
3. Press Play. The strip, start/finish lines, car body, Christmas tree, HUD
   and audio are built at runtime (`Assets/Scripts/DragStripBuilder.cs`,
   `Assets/Scripts/DragRacingHud.cs`, `Assets/Scripts/DragRacingAudio.cs`),
   so there is nothing to place by hand.
4. Wait for the Christmas tree, launch on green, hold Space to
   accelerate, press E to shift up, cross the finish line. Press UP / DOWN
   before a run to change the launch RPM and feel it in the elapsed time.
5. Press R at any time for an instant restart — including after a false
   start or a finished run.

Optional, one-time editor step: select the DragStrip object and assign
`Assets/InputActions/DragRacing.inputactions` to the DragRacingInput
component's **Actions** field to drive from the canonical asset. If it is
left unassigned, DragRacingInput builds the identical frozen bindings in
code and logs a warning, so a fresh checkout is drivable either way.

## Controls (frozen Input System map)

Defined in `Assets/InputActions/DragRacing.inputactions`, wired to
`RaceManager` by `Assets/Scripts/DragRacingInput.cs`.

| Action | Binding |
| ------ | ------- |
| Launch / Accelerate (hold) | Space (keyboard), Right Trigger (gamepad) |
| Shift Up | E (keyboard), Right Bumper / RB (gamepad) |
| Restart (instant) | R (keyboard), Y / Triangle (gamepad) |
| Launch RPM +250 | Up Arrow (keyboard), D-pad Up (gamepad) |
| Launch RPM −250 | Down Arrow (keyboard), D-pad Down (gamepad) |

Do not change these bindings without updating this README and the
`.inputactions` asset together.

## How to build (Windows PC)

1. File > Build Settings, add `Assets/Scenes/DragStrip.unity`.
2. Target Platform: **PC, Mac & Linux Standalone**, Target: **Windows**,
   Architecture: **x86_64**.
3. Build to `Builds/Windows/DragRacingGame.exe` and run it.

The full release / test path — build steps, the 30-second video, the
acceptance checklist and the results table — is in
`BUILD-AND-TEST.md`. Nothing there is claimed as done until a real run on
a Windows PC fills it in.

## Tuning: launch RPM

One tuning variable, `TuningSetup.launchRpm` (1,500–7,500 RPM, default
3,500). It sets the RPM the car leaves the line with — a higher launch RPM
launches harder. Change it in-game with UP / DOWN arrows (250 RPM per press,
also on the gamepad D-pad); the HUD shows it, and the best time records the
tuning that set it (`BestTimeStore`). Changing it mid-run only affects the
next run — the launch RPM is captured at the green light.

Test its effect on elapsed time — fill this in from real runs:

| Launch RPM | Elapsed time | Reaction time | Win / Lose |
| ---------- | ------------ | ------------- | ---------- |
| 1,500 | | | |
| 3,500 | | | |
| 7,500 | | | |

## Replay hook: beat your own best

Every finished run is recorded (`BestTimeStore.RecordRun`, called from
`RaceManager.FinishRun`), and the results screen shows the reason to run
again — no new cars, tracks or unlocks needed:

- **Top-5 run records** — the five fastest elapsed times with the tuning
  that set each one, persisted on-device and shown on the strip HUD.
- **Win streak** — consecutive finished runs that beat the target time.
  A loss resets it to 0; a false start leaves it alone, since no run
  was finished.
- **Instant rematch** — press R on the results screen and you are staging
  again immediately; the results screen names the time to beat, your
  best elapsed time.

Difficulty levels and unlockable content are deliberately not part of
this hook: under the scope freeze in `SCOPE.md` they stay out until the
core slice is playable and re-tested.

## Works

- Straight-strip scene with start line, Christmas tree and finish line,
  built visibly at runtime (placeholder primitive art).
- Visible 3D Christmas tree beside the start line: three amber lights and a
  green light that light in step with the race state
  (`Assets/Scripts/DragStripBuilder.cs`).
- Procedural audio: tree beeps, green beep, false-start buzz, finish note
  and an RPM-following engine tone, synthesized at runtime with no audio
  assets (`Assets/Scripts/DragRacingAudio.cs`).
- Car accelerate / shift-up / RPM / speed HUD
  (`Assets/Scripts/CarController.cs`, `Assets/Scripts/DragRacingHud.cs`).
- Christmas-tree sequence, elapsed-time and reaction-time timing, false-start
  detection, win/lose vs target time, instant restart
  (`Assets/Scripts/RaceManager.cs`).
- Frozen Input System map actually wired to the game — Space / E / R drive
  the run (`Assets/Scripts/DragRacingInput.cs`).
- Best elapsed time persisted on-device and shown on the strip and results
  screen, with the tuning that set it
  (`Assets/Scripts/BestTimeStore.cs`).
- Replay hook: top-5 run records and win streak persisted on-device and
  shown on the HUD and results screen, with an instant rematch (R) that
  names your best time as the time to beat
  (`Assets/Scripts/BestTimeStore.cs`, `Assets/Scripts/RaceManager.cs`,
  `Assets/Scripts/DragRacingHud.cs`).
- Launch-RPM tuning applied before a run (`Assets/Scripts/TuningSetup.cs`),
  changeable in-game with UP / DOWN (`Assets/Scripts/DragRacingInput.cs`).
- Chase camera, directional light and audio listener built at runtime
  (`Assets/Scripts/DragStripBuilder.cs`) — the shipped scene has no camera,
  so Play shows the strip from behind the car with no editor setup.
- RPM follows road speed in the current gear (`Assets/Scripts/CarController.cs`,
  1,200 kg car): you must shift to go faster — never shifting caps the car
  at 1st-gear speed — and a higher launch RPM launches harder.
- No crash on Play when start/finish markers are unassigned: the car, start
  and finish fall back to the car on the same object, the origin, and
  start + strip length.

## Does not work yet

- The original project's exact Unity version and main scene are unverified
  (no README shipped with it) — confirm before a release build.
- No 30-second gameplay video captured yet, and no verified Windows PC build
  produced from this update yet — both still need Unity on a Windows PC.
  The steps and acceptance checklist for both are in `BUILD-AND-TEST.md`.
- No ghost rival — the repeat-run opponent is a fixed target time only
  (default 12.5 s, `RaceManager.targetTimeSeconds`).
- No difficulty levels or unlockable content — deliberately deferred under
  the scope freeze in `SCOPE.md`; the replay hook is records, streak and
  rematch, not progression systems.
- Placeholder art only: the strip and car are runtime primitives, not
  finished models.
- No car roster, shop or multiplayer (deliberately out of scope until the
  core loop works — see `SCOPE.md`).

## Milestones

1. Verify the existing Unity project: Unity version, main scene, one car
   driving down a straight strip.
2. Playable loop: Christmas-tree launch, accelerate/shift, finish-line
   timing, false start, instant restart.
3. Frozen Input System map + this README.
4. Repeatability: target time, win/lose, persisted best-time display.
5. One tuning variable (launch RPM), test its effect on elapsed time.
6. 30-second gameplay video + verified Windows PC build, README updated
   with the proof.

## Tester update (Game Test Lab, VEX 1.2/10)

VEX scored the shipped build 1.2/10: "a Unity project skeleton, not a
playable drag racing game." This update answers that directly: the Play
crash from unassigned references is fixed, the frozen Input System map is
wired to the game, a HUD and results screen show the run, and the strip
and car are visible — so the smallest drivable proof can now be played,
not just read. The video and Windows build are still outstanding and are
listed above, not claimed.

Second round (VEX suggestions 283–293, same 1.2/10 score): the launch
lights are now visible in the scene as a 3D Christmas tree instead of HUD
text only, the game has sound for the first time (procedural tree beeps,
green beep, false-start buzz, finish note, RPM engine tone — no audio
assets needed), and the release/test path is written down in
`BUILD-AND-TEST.md` with a scope freeze: no roster, shop or multiplayer
until the acceptance checklist passes on a real Windows build. The video
and build themselves are still outstanding — this round writes the path to
prove the loop, it does not claim the proof.

Third round (VEX 1/10, suggestions 795–796): the scope freeze is now a
full gate in `SCOPE.md` — one strip, one car, one tuning variable, nothing
new planned until the checklist passes on a real Windows build and the Lab
re-tests the slice. And the missing replay hook is now real code, not a
promise: every finished run records the top-5 fastest runs and the win
streak vs the target (`BestTimeStore.RecordRun`), the HUD and results
screen show them, and R starts an instant rematch with your own best time
named as the time to beat. Difficulty levels and unlocks were considered
and deliberately left out under the freeze. The video and Windows build
are still outstanding — this round adds the reason to run again, it does
not claim the proof.
