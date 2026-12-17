using System.Collections.Generic;
using UnityEngine;

namespace ShadowAssembly
{
    [CreateAssetMenu(fileName = "Level", menuName = "Shadow Assembly/Level Definition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        public enum PartShape { Cube, Capsule, Cylinder, Custom }

        [System.Serializable]
        public sealed class PartSpec
        {
            [SerializeField] private PartShape shape = PartShape.Cube;
            [SerializeField] private GameObject customPrefab;
            [SerializeField] private Mesh customMesh;
            [SerializeField] private Vector3 localPosition;
            [SerializeField] private Vector3 startEuler;
            [SerializeField] private Vector3 solutionEuler;
            [SerializeField, Min(0.01f)] private float uniformScale = 0.2f;

            public PartShape Shape => shape;
            public GameObject CustomPrefab => customPrefab;
            public Mesh CustomMesh => customMesh;
            public Vector3 LocalPosition => localPosition;
            public Vector3 StartEuler => startEuler;
            public Vector3 SolutionEuler => solutionEuler;
            public float UniformScale => uniformScale;
        }

        [SerializeField] private string levelId = "bird-01";
        [SerializeField] private string displayName = "Bird";
        [SerializeField] private Texture2D targetMask;
        [SerializeField, Range(0.5f, 1f)] private float solveThreshold = 0.92f;
        [SerializeField, Range(5f, 90f)] private float stepDegrees = 15f;
        [SerializeField] private Vector3 lampPosition = new Vector3(0f, 1.6f, -1.2f);
        [SerializeField] private Vector3 lampEuler = new Vector3(15f, 0f, 0f);
        [SerializeField] private List<PartSpec> parts = new List<PartSpec>();

        public string LevelId => levelId;
        public string DisplayName => displayName;
        public Texture2D TargetMask => targetMask;
        public float SolveThreshold => solveThreshold;
        public float StepDegrees => stepDegrees;
        public Vector3 LampPosition => lampPosition;
        public Quaternion LampRotation => Quaternion.Euler(lampEuler);
        public IReadOnlyList<PartSpec> Parts => parts;
    }
}
