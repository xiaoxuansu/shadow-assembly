# STATUS

Single source of truth for this project. Newest entry first.

## Decision log

- 2026-12-16 Project scaffolded from the PICO `picospatial` Unity template (Unity 6000.3.25f1). Direction fixed after three consult rounds: shadow-assembly puzzle (Codex round 2, "影子装配厂"), chosen over mail-delivery golf because it answers "why must this be spatial" and has a judge-recognizable 2026 reference. Fallback if the shadow pipeline fails in the first two days: pinball-style mail delivery on an architectural miniature.

## Scope, v1 (3 weeks)

- Six puzzles, one lamp, three-axis rotation on snapping dials, hint system.
- Projected-silhouette matching against a target shape; a solved shadow animates into the key for the next room.
- Out: hand tracking, procedurally generated puzzles, multiple lights, networking.

## Hero clip (first 10 s of the video)

Three scrap objects spin into place; the wall shadow snaps into a complete bird; the bird turns into a key and the door opens.

## Open risks

- Shadow aliasing and mouse-driven rotation in the emulator. Validate projection quality and angle snapping before anything else.
- Unity Editor not yet installed (needs `unity auth login` by the owner).
- Hackathon setup doc names Unity 6000.6.x; the PICO template pins 6000.3.25f1. Confirm which the judges' emulator build path expects before upgrading.

## Done

- Scaffold plus first runtime scripts in `Assets/Scripts/ShadowAssembly` (PICO runtime probe, silhouette IoU matcher, snapping dial). Not yet compiled in an editor.
- Added to the PICO Space portal (2026-12-16); repo public; spike plan in `docs/SHADOW-SPIKE.md`.

## Next

1. Owner runs `unity auth login`; install 6000.3.25f1 with the Android module.
2. Open project, confirm the picospatial sample builds and runs in the emulator.
3. Two-day shadow spike: projector/light, silhouette capture, match scoring.
4. Then locked-reference research and builder/critic rounds.

## Deadlines

- Internal: start after Massing Table ships (target 2027-01-10); submittable build by 2027-01-28.
- Hackathon: 2027-02-01 12:00 PT.
