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

            // Do not allocate silent AudioSources when optional audio assets are absent.
            if (engineLoop != null)
            {
                engineSource = CreateLoopSource(engineLoop, .45f);
                engineSource.Play();
            }

            if (nitroLoop != null)
                nitroSource = CreateLoopSource(nitroLoop, .35f);
        }

        private AudioSource CreateLoopSource(AudioClip clip, float volume)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 4f;
            source.maxDistance = 45f;
            source.volume = volume;
            return source;
        }

        private void Update()
        {
            if (vehicle == null) return;

            if (engineSource != null)
            {
                float speed01 = Mathf.Clamp01(vehicle.SpeedKph / 240f);
                engineSource.pitch = Mathf.Lerp(minimumPitch, maximumPitch, speed01);
            }

            if (nitroSource == null) return;
            bool boosting = nitro != null && nitro.IsBoosting;
            if (boosting && !nitroSource.isPlaying) nitroSource.Play();
            else if (!boosting && nitroSource.isPlaying) nitroSource.Stop();
        }

        private void OnDisable()
        {
            if (nitroSource != null && nitroSource.isPlaying)
                nitroSource.Stop();
        }
    }
}