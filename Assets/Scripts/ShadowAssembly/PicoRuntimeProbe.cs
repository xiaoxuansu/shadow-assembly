using ByteDance.PICO.XR;
using UnityEngine;

namespace ShadowAssembly
{
    public sealed class PicoRuntimeProbe : MonoBehaviour
    {
        [SerializeField] private bool logOnStart = true;

        public bool PicoManagerPresent => PXR_Manager.Instance != null;

        private void Start()
        {
            if (!logOnStart) return;
            Debug.Log(PicoManagerPresent
                ? "[ShadowAssembly] PXR_Manager present; running on the PICO XR runtime."
                : "[ShadowAssembly] PXR_Manager not found; running without the PICO XR runtime.");
        }
    }
}
