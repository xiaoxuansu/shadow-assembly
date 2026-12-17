using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace ShadowAssembly
{
    public sealed class PuzzleController : MonoBehaviour
    {
        [Serializable]
        public sealed class ScoreUnityEvent : UnityEvent<float> { }

        private sealed class SpawnedPart
        {
            public GameObject Root;
            public Vector3 StartEuler;
            public Vector3Int Steps;
        }

        [SerializeField] private List<LevelDefinition> levels = new List<LevelDefinition>();
        [SerializeField, Min(0)] private int startLevelIndex;
        [SerializeField] private ShadowCaptureRig captureRig;
        [SerializeField] private Transform lamp;
        [SerializeField] private Transform partsRoot;
        [SerializeField] private Material partMaterial;
        [SerializeField] private ScoreUnityEvent scoreChanged = new ScoreUnityEvent();
        [SerializeField] private UnityEvent solved = new UnityEvent();

        private readonly List<SpawnedPart> spawnedParts = new List<SpawnedPart>();
        private int levelIndex = -1;
        private bool captureRequested;

        public event Action<float> ScoreChanged;
        public event Action<LevelDefinition> Solved;

        public LevelDefinition CurrentLevel => levelIndex >= 0 && levelIndex < levels.Count ? levels[levelIndex] : null;
        public int LevelIndex => levelIndex;
        public int PartCount => spawnedParts.Count;
        public float Score { get; private set; }
        public bool IsSolved { get; private set; }

        private void Start()
        {
            if (levels.Count > 0) LoadLevel(startLevelIndex);
        }

        private void LateUpdate()
        {
            if (!captureRequested) return;
            captureRequested = false;
            EvaluateMatch();
        }

        public void LoadLevel(int index)
        {
            if (levels.Count == 0) return;
            levelIndex = Mathf.Clamp(index, 0, levels.Count - 1);
            var level = levels[levelIndex];

            if (lamp != null && level != null)
            {
                lamp.localPosition = level.LampPosition;
                lamp.localRotation = level.LampRotation;
            }

            SpawnParts(level);
            Score = 0f;
            IsSolved = false;
            RequestCapture();
        }

        public void NextLevel()
        {
            if (levels.Count == 0) return;
            LoadLevel((levelIndex + 1) % levels.Count);
        }

        public void ResetLevel()
        {
            foreach (var part in spawnedParts)
            {
                part.Steps = Vector3Int.zero;
                ApplyRotation(part);
            }
            Score = 0f;
            IsSolved = false;
            RequestCapture();
        }

        public void StepPart(int partIndex, SnapDial.Axis axis, int direction)
        {
            if (partIndex < 0 || partIndex >= spawnedParts.Count || direction == 0) return;
            var level = CurrentLevel;
            if (level == null) return;

            var part = spawnedParts[partIndex];
            int stepsPerTurn = Mathf.Max(1, Mathf.RoundToInt(360f / level.StepDegrees));
            int delta = Math.Sign(direction);
            var steps = part.Steps;
            switch (axis)
            {
                case SnapDial.Axis.X: steps.x = WrapStep(steps.x + delta, stepsPerTurn); break;
                case SnapDial.Axis.Y: steps.y = WrapStep(steps.y + delta, stepsPerTurn); break;
                default: steps.z = WrapStep(steps.z + delta, stepsPerTurn); break;
            }
            part.Steps = steps;

            ApplyRotation(part);
            RequestCapture();
        }

        public GameObject GetPart(int partIndex)
        {
            return partIndex >= 0 && partIndex < spawnedParts.Count ? spawnedParts[partIndex].Root : null;
        }

        public void RequestCapture()
        {
            captureRequested = true;
        }

        private void EvaluateMatch()
        {
            var level = CurrentLevel;
            if (level == null || captureRig == null || level.TargetMask == null) return;

            Score = captureRig.MeasureMatch(level.TargetMask);
            ScoreChanged?.Invoke(Score);
            scoreChanged.Invoke(Score);

            if (IsSolved || Score < level.SolveThreshold) return;
            IsSolved = true;
            Solved?.Invoke(level);
            solved.Invoke();
        }

        private void SpawnParts(LevelDefinition level)
        {
            ClearParts();
            if (level == null) return;

            var parent = partsRoot != null ? partsRoot : transform;
            int shadowLayer = captureRig != null ? captureRig.ShadowPartsLayer : -1;
            var silhouetteRenderers = new List<Renderer>();

            for (int i = 0; i < level.Parts.Count; i++)
            {
                var spec = level.Parts[i];
                var partObject = CreatePartObject(spec);
                if (partObject == null) continue;

                partObject.name = $"Part {i + 1} ({spec.Shape})";
                partObject.transform.SetParent(parent, false);
                partObject.transform.localPosition = spec.LocalPosition;
                partObject.transform.localScale = Vector3.one * spec.UniformScale;

                foreach (var partRenderer in partObject.GetComponentsInChildren<Renderer>())
                {
                    if (shadowLayer >= 0) partRenderer.gameObject.layer = shadowLayer;
                    if (partMaterial != null && spec.Shape != LevelDefinition.PartShape.Custom) partRenderer.sharedMaterial = partMaterial;
                    partRenderer.shadowCastingMode = ShadowCastingMode.On;
                    silhouetteRenderers.Add(partRenderer);
                }

                var spawned = new SpawnedPart { Root = partObject, StartEuler = spec.StartEuler, Steps = Vector3Int.zero };
                ApplyRotation(spawned);
                spawnedParts.Add(spawned);
            }

            if (captureRig != null) captureRig.SetSilhouetteRenderers(silhouetteRenderers);
        }

        private static GameObject CreatePartObject(LevelDefinition.PartSpec spec)
        {
            switch (spec.Shape)
            {
                case LevelDefinition.PartShape.Cube:
                    return GameObject.CreatePrimitive(PrimitiveType.Cube);
                case LevelDefinition.PartShape.Capsule:
                    return GameObject.CreatePrimitive(PrimitiveType.Capsule);
                case LevelDefinition.PartShape.Cylinder:
                    return GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            }

            if (spec.CustomPrefab != null) return Instantiate(spec.CustomPrefab);
            if (spec.CustomMesh == null)
            {
                Debug.LogWarning("[ShadowAssembly] Custom part has neither a prefab nor a mesh; skipped.");
                return null;
            }

            var meshObject = new GameObject();
            meshObject.AddComponent<MeshFilter>().sharedMesh = spec.CustomMesh;
            meshObject.AddComponent<MeshRenderer>();
            meshObject.AddComponent<MeshCollider>().sharedMesh = spec.CustomMesh;
            return meshObject;
        }

        private void ClearParts()
        {
            foreach (var part in spawnedParts)
            {
                if (part.Root == null) continue;
                part.Root.SetActive(false);
                Destroy(part.Root);
            }
            spawnedParts.Clear();
            if (captureRig != null) captureRig.SetSilhouetteRenderers(null);
        }

        private void ApplyRotation(SpawnedPart part)
        {
            if (part.Root == null) return;
            float stepDegrees = CurrentLevel != null ? CurrentLevel.StepDegrees : 15f;
            Vector3 dialEuler = part.Steps;
            part.Root.transform.localRotation = Quaternion.Euler(part.StartEuler + dialEuler * stepDegrees);
        }

        private static int WrapStep(int step, int stepsPerTurn)
        {
            return ((step % stepsPerTurn) + stepsPerTurn) % stepsPerTurn;
        }
    }
}
