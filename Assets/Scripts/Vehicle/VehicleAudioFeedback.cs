using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleAudioFeedback : MonoBehaviour
    {
        [SerializeField] private AudioClip engineLoop;
        [SerializeField] private AudioClip nitroLoop;
        [SerializeField] private float minimumPitch = .75f;
        [SerializeField] private float maximumPitch = 1.8f;
        private ArcadeVehicleController vehicle;
        private NitroController nitro;
        private AudioSource engineSource;
        private AudioSource nitroSource;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            nitro = GetComponent<NitroController>();
            engineSource = gameObject.AddComponent<AudioSource>();
            engineSource.loop = true; engineSource.playOnAwake = false;
            engineSource.spatialBlend = 1f; engineSource.volume = .45f;
            engineSource.clip = engineLoop;
            if (engineLoop != null) engineSource.Play();

            nitroSource = gameObject.AddComponent<AudioSource>();
            nitroSource.loop = true; nitroSource.playOnAwake = false;
            nitroSource.spatialBlend = 1f; nitroSource.volume = .35f;
            nitroSource.clip = nitroLoop;
        }

        private void Update()
        {
            float speed01 = Mathf.Clamp01(vehicle.SpeedKph / 240f);
            if (engineSource != null && engineLoop != null)
                engineSource.pitch = Mathf.Lerp(minimumPitch, maximumPitch, speed01);
            bool boosting = nitro != null && nitro.IsBoosting && nitroLoop != null;
            if (boosting && !nitroSource.isPlaying) nitroSource.Play();
            else if (!boosting && nitroSource.isPlaying) nitroSource.Stop();
        }
    }
}