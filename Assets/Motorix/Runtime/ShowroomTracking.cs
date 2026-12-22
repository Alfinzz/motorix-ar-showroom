using UnityEngine;
using UnityEngine.UI;
#if MOTORIX_VUFORIA
using Vuforia;
#endif

namespace Motorix
{
    [DefaultExecutionOrder(-200)]
    public sealed class ShowroomTracking : MonoBehaviour
    {
        [SerializeField] private Transform car;
        [SerializeField] private GameObject imageTarget;
        [SerializeField] private GameObject scanGuide;
        [SerializeField] private Text status;
        [SerializeField] private Text instructions;
        [SerializeField] private Button[] modelControls;

        private Vector3 originalScale;
        private float zoom = 1f;
        private bool tracked;
#if MOTORIX_VUFORIA
        private ImageTargetBehaviour observer;
        private VuforiaApplication vuforia;
#endif

        public void Configure(Transform carModel, GameObject target, GameObject guide, Text statusLabel,
            Text help, Button[] controls)
        {
            car = carModel;
            imageTarget = target;
            scanGuide = guide;
            status = statusLabel;
            instructions = help;
            modelControls = controls;
        }

        private void Awake()
        {
            originalScale = car.localScale;
            SetTracking(false, "MEMULAI KAMERA", "Siapkan marker MOTORIX.");
#if MOTORIX_VUFORIA
            observer = imageTarget.GetComponent<ImageTargetBehaviour>();
            if (observer == null)
            {
                SetTracking(false, "IMAGE TARGET BELUM SIAP", "Jalankan Generate Project di Unity.");
                return;
            }

            observer.OnTargetStatusChanged += TargetStatusChanged;
            vuforia = VuforiaApplication.Instance;
            vuforia.OnVuforiaStarted += CameraStarted;
            vuforia.OnVuforiaStopped += CameraStopped;
            vuforia.OnVuforiaInitialized += CameraInitialized;
            vuforia.OnVuforiaError += CameraError;
            if (vuforia.IsRunning)
                CameraStarted();
#else
            SetTracking(false, "VUFORIA BELUM TERPASANG", "Pasang Vuforia Engine 11.4.4 untuk memindai marker.");
#endif
        }

#if MOTORIX_VUFORIA
        private void OnDestroy()
        {
            if (observer != null)
                observer.OnTargetStatusChanged -= TargetStatusChanged;
            if (vuforia == null)
                return;

            vuforia.OnVuforiaStarted -= CameraStarted;
            vuforia.OnVuforiaStopped -= CameraStopped;
            vuforia.OnVuforiaInitialized -= CameraInitialized;
            vuforia.OnVuforiaError -= CameraError;
        }

        private void CameraStarted() => TargetStatusChanged(observer, observer.TargetStatus);

        private void CameraStopped() =>
            SetTracking(false, "KAMERA DIJEDA", "Kembali ke kamera untuk melanjutkan pemindaian.");

        private void CameraInitialized(VuforiaInitError error)
        {
            if (error == VuforiaInitError.NONE)
                return;

            Debug.LogWarning($"MOTORIX Vuforia initialization failed ({error}).", this);
            SetTracking(false, "KAMERA TIDAK SIAP", "Periksa izin kamera dan lisensi Vuforia.");
        }

        private void CameraError(VuforiaEngineError error)
        {
            Debug.LogWarning($"MOTORIX Vuforia engine error ({error}).", this);
            SetTracking(false, "KAMERA TERGANGGU", "Kembali ke menu lalu buka kamera lagi.");
        }

        private void TargetStatusChanged(ObserverBehaviour source, TargetStatus targetStatus)
        {
            if (targetStatus.Status == Status.TRACKED)
                SetTracking(true, "MARKER TERDETEKSI", "Gunakan kontrol untuk melihat detail mobil.");
            else
                SetTracking(false, "MENCARI MARKER", "Arahkan kamera ke seluruh gambar marker.");
        }
#endif

        public void RotateCar()
        {
            if (tracked)
                car.Rotate(Vector3.up, 45f, Space.Self);
        }

        public void ZoomIn() => ChangeZoom(0.2f);
        public void ZoomOut() => ChangeZoom(-0.2f);

        private void ChangeZoom(float amount)
        {
            if (!tracked)
                return;
            zoom = Mathf.Clamp(zoom + amount, 0.6f, 1.8f);
            car.localScale = originalScale * zoom;
        }

        private void SetTracking(bool visible, string label, string message)
        {
            if (car == null || scanGuide == null)
                return;

            tracked = visible;
            car.gameObject.SetActive(visible);
            scanGuide.SetActive(!visible);
            status.text = label;
            status.color = visible ? new Color32(142, 237, 177, 255) : new Color32(255, 108, 77, 255);
            instructions.text = message;
            foreach (Button control in modelControls)
                control.interactable = visible;
        }
    }
}
