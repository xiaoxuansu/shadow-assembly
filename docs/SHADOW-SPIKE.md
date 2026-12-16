# Shadow spike (first two days in the editor)

Goal: prove the core illusion in the PICO emulator before any level design.

1. One directional light as the lamp, one quad as the wall, three placeholder meshes between them. URP shadow map at 2048, soft shadows on, bias tuned until edges read clean at the emulator's capture resolution.
2. Silhouette capture: an orthographic camera at the lamp position renders the parts to a RenderTexture (unlit black on white). Match score = IoU against a target mask texture.
3. Input: controller ray selects a part; three snapping dials (15 degree steps) rotate it. No free-hand rotation.
4. Pass criteria: a 3-part "bird" solves at IoU >= 0.92, the shadow is readable in a 1920x1080 spatial screenshot, and the whole loop runs at the emulator's frame rate without hitching.

If step 1 or 2 cannot be made to look good in two days, switch to the fallback (pinball mail delivery on an architectural miniature) and record the decision in STATUS.md.
