using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(NitroController))]
    public sealed class NitroVisualEffects : MonoBehaviour
    {
        [SerializeField] private Transform exhaustLeft;
        [SerializeField] private Transform exhaustRight;
        [SerializeField] private Color boostColor = new Color(0.2f, 0.75f, 1f, 1f);
        private NitroController nitro;
        private ParticleSystem leftParticles;
        private ParticleSystem rightParticles;
        private Light boostLight;

        private void Awake()
        {
            nitro = GetComponent<NitroController>();
            leftParticles = CreateExhaust(exhaustLeft != null ? exhaustLeft : transform, "Nitro Exhaust L");
            rightParticles = CreateExhaust(exhaustRight != null ? exhaustRight : transform, "Nitro Exhaust R");
            var lightObject = new GameObject("Nitro Glow");
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.localPosition = new Vector3(0f, .65f, -2.1f);
            boostLight = lightObject.AddComponent<Light>();
            boostLight.type = LightType.Point;
            boostLight.color = boostColor;
            boostLight.range = 3.5f;
            boostLight.intensity = 0f;
        }

        private ParticleSystem CreateExhaust(Transform parent, string objectName)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, .45f, -1.9f);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true; main.playOnAwake = false;
            main.startLifetime = .28f; main.startSpeed = 9f;
            main.startSize = .22f; main.startColor = boostColor;
            main.maxParticles = 24;
            var emission = ps.emission;
            emission.rateOverTime = 32f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 14f; shape.radius = .12f;
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        private void Update()
        {
            bool active = nitro != null && nitro.IsBoosting;
            SetPlaying(leftParticles, active);
            SetPlaying(rightParticles, active);
            if (boostLight != null)
                boostLight.intensity = Mathf.MoveTowards(boostLight.intensity, active ? 2.4f : 0f, Time.deltaTime * 9f);
        }

        private static void SetPlaying(ParticleSystem system, bool active)
        {
            if (system == null) return;
            if (active && !system.isPlaying) system.Play();
            else if (!active && system.isPlaying) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}