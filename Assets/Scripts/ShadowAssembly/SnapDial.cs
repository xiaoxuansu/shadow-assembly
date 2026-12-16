using UnityEngine;

namespace ShadowAssembly
{
    public sealed class SnapDial : MonoBehaviour
    {
        public enum Axis { X, Y, Z }

        [SerializeField] private Transform part;
        [SerializeField] private Axis axis = Axis.Y;
        [SerializeField, Range(5f, 90f)] private float stepDegrees = 15f;

        private int steps;

        public int Steps => steps;
        public float Angle => steps * stepDegrees;

        public void StepForward() => Apply(steps + 1);
        public void StepBack() => Apply(steps - 1);
        public void Reset() => Apply(0);

        private void Apply(int next)
        {
            steps = next;
            if (part == null) return;
            var euler = part.localEulerAngles;
            switch (axis)
            {
                case Axis.X: euler.x = Angle; break;
                case Axis.Y: euler.y = Angle; break;
                default: euler.z = Angle; break;
            }
            part.localEulerAngles = euler;
        }
    }
}
