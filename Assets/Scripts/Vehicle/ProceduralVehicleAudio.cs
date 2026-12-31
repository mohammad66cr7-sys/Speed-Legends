using UnityEngine;

namespace SpeedLegends
{
    /// <summary>
    /// Lightweight generated engine and nitro audio. No external audio files are required.
    /// The clip is synthesized once per vehicle and reused by its two AudioSources.
    /// </summary>
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class ProceduralVehicleAudio : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float engineVolume = .22f;
        [SerializeField, Range(0f, 1f)] private float nitroVolume = .16f;
        private ArcadeVehicleController vehicle;
        private NitroController nitro;
        private AudioSource engine;
        private AudioSource boost;
        private AudioClip engineClip;
        private AudioClip boostClip;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            nitro = GetComponent<NitroController>();
            engineClip = CreateLoop("SL Engine", 110f, 0.22f, false);
            boostClip = CreateLoop("SL Nitro", 190f, 0.10f, true);
            engine = gameObject.AddComponent<AudioSource>();
            engine.clip = engineClip; engine.loop = true; engine.playOnAwake = false;
            engine.spatialBlend = 1f; engine.volume = engineVolume; engine.dopplerLevel = 0f;
            boost = gameObject.AddComponent<AudioSource>();
            boost.clip = boostClip; boost.loop = true; boost.playOnAwake = false;
            boost.spatialBlend = 1f; boost.volume = nitroVolume; boost.dopplerLevel = 0f;
            engine.Play();
        }

        private static AudioClip CreateLoop(string clipName, float baseHz, float noise, bool bright)
        {
            const int rate = 22050;
            const int samples = rate * 2;
            var data = new float[samples];
            uint seed = bright ? 0x9E3779B9u : 0x1234567u;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)rate;
                seed = 1664525u * seed + 1013904223u;
                float random = ((seed >> 8) / 16777216f) * 2f - 1f;
                float fundamental = Mathf.Sin(2f * Mathf.PI * baseHz * t);
                float harmonic = Mathf.Sin(2f * Mathf.PI * baseHz * 2.03f * t) * .34f;
                float texture = random * noise;
                float envelope = .78f + .22f * Mathf.Sin(2f * Mathf.PI * .5f * t);
                data[i] = Mathf.Clamp((fundamental * .62f + harmonic + texture) * envelope, -1f, 1f);
            }
            AudioClip clip = AudioClip.Create(clipName, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void Update()
        {
            if (vehicle == null) return;
            float speed = Mathf.Clamp01(vehicle.SpeedKph / 260f);
            if (engine != null) engine.pitch = Mathf.Lerp(.72f, 1.85f, speed);
            bool active = nitro != null && nitro.IsBoosting;
            if (boost != null && active && !boost.isPlaying) boost.Play();
            else if (boost != null && !active && boost.isPlaying) boost.Stop();
        }

        private void OnDisable()
        {
            if (engine != null && engine.isPlaying) engine.Stop();
            if (boost != null && boost.isPlaying) boost.Stop();
        }
    }
}
