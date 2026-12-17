# STATUS

Single source of truth for this project. Newest entry first.

## Decision log

- 2026-12-17 First gameplay layer added after the portal reviewer flagged the repo as "still the starter template": `LevelDefinition` (ScriptableObject: target mask, parts, solve threshold 0.92, 15 degree steps, lamp pose), `ShadowCaptureRig` (orthographic camera under the lamp renders the `ShadowParts` layer black-on-white into a RenderTexture via a temporary unlit material swap), `PuzzleController` (spawns parts, snap-rotates them per axis, scores IoU at most once per frame, raises `Solved` once), EditMode tests for `SilhouetteMatcher`, and the `ShadowParts` layer (user layer 8). Deliberately not built yet: controller-ray selection, HUD, scene builder menu, mask baking tool. **Nothing has been compiled or run; no Unity Editor on this machine.**
  - No asmdefs on purpose: tests sit in `Assets/Tests/EditMode/Editor` so they compile into `Assembly-CSharp-Editor` and can see runtime code in `Assembly-CSharp`. The PICO runtime assembly is `ByteDance.PICO.XR` (checked in the SDK repo, `XR/Runtime/ByteDance.PICO.XR.asmdef`) for when asmdefs are added.
  - Unverified: `Camera.Render()` for the manual capture under URP 17 (alternative: `RenderPipeline.SubmitRenderRequest`); NUnit being visible to `Assembly-CSharp-Editor`; `Shader.Find("Universal Render Pipeline/Unlit")` in player builds (assign a black unlit material on the rig to be safe); target masks need Read/Write enabled.
- 2026-12-16 Project scaffolded from the PICO `picospatial` Unity template (Unity 6000.3.25f1). Direction fixed after three consult rounds: shadow-assembly puzzle (Codex round 2, "影子装配厂"), chosen over mail-delivery golf because it answers "why must this be spatial" and has a judge-recognizable 2026 reference. Fallback if the shadow pipeline fails in the first two days: pinball-style mail delivery on an architectural miniature.

## Scope, v1 (3 weeks)

- Six puzzles, one lamp, three-axis rotation on snapping dials, hint system.
- Projected-silhouette matching against a target shape; a solved shadow animates into the key for the next room.
- Out: hand tracking, procedurally generated puzzles, multiple lights, networking.

## Hero clip (first 10 s of the video)

Three scrap objects spin into place; the wall shadow snaps into a complete bird; the bird turns into a key and the door opens.

## Open risks

- PICO Spatial mode, per the local SDK 6.3 docs ("supported Unity features"): Unity cast/receive shadows are not supported (only PICO Grounding Shadow), controller buttons and joysticks are listed as unsupported (the controller-input page contradicts this), MaterialPropertyBlock is not supported, and runtime-created meshes are not synced automatically. Mitigations in code: `ShadowCaptureRig.silhouetteDisplay` can show the captured silhouette on the wall so the visible shadow does not depend on Unity shadows; `PartSpec.customPrefab` allows registered prefabs instead of `CreatePrimitive`. Verify this first in the emulator; it decides whether the core illusion works in Spatial mode.
- Shadow aliasing and mouse-driven rotation in the emulator. Validate projection quality and angle snapping before anything else.
- Unity Editor not yet installed (needs `unity auth login` by the owner).
- Hackathon setup doc names Unity 6000.6.x; the PICO template pins 6000.3.25f1. Confirm which the judges' emulator build path expects before upgrading.

## Done

- Scaffold plus runtime scripts in `Assets/Scripts/ShadowAssembly` (PICO runtime probe, silhouette IoU matcher, snapping dial, level definition, shadow capture rig, puzzle controller) and EditMode tests for the matcher. Not yet compiled in an editor.
- Added to the PICO Space portal (2026-12-16); repo public; spike plan in `docs/SHADOW-SPIKE.md`.

## Next

1. Owner runs `unity auth login`; install 6000.3.25f1 with the Android module.
2. Open project, confirm the picospatial sample builds and runs in the emulator.
3. Two-day shadow spike: projector/light, silhouette capture, match scoring.
4. Then locked-reference research and builder/critic rounds.

## Deadlines

- Internal: start after Massing Table ships (target 2027-01-10); submittable build by 2027-01-28.
- Hackathon: 2027-02-01 12:00 PT.
