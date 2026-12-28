using System;
using UnityEngine;

namespace PilotSimulator.Environment {
    /// <summary>
    /// Visual-only weather, fog and time-of-day controller.
    /// Does not modify aircraft, runway, ground or collision physics.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WeatherLightingController : MonoBehaviour {
        public enum WeatherPreset { Clear, FewClouds, Overcast, Fog, Rain, Snow, Storm }

        [Serializable]
        public sealed class WeatherVisuals {
            public WeatherPreset preset = WeatherPreset.Clear;
            [Range(0f, 1f)] public float cloudiness;
            [Range(0f, 1f)] public float fogDensity;
            [Range(0f, 1f)] public float precipitation;
            [Range(0f, 1f)] public float ambientMultiplier = 1f;
            [Range(0f, 1f)] public float sunIntensity = 1f;
            public Color fogColor = new Color(0.72f, 0.78f, 0.84f);
            public Color ambientColor = new Color(0.65f, 0.68f, 0.72f);
        }

        [Header("Scene references")]
        [SerializeField] private Light sun;
        [SerializeField] private Material optionalSkybox;
        [SerializeField] private GameObject cloudLayer;
        [SerializeField] private ParticleSystem rainParticles;
        [SerializeField] private ParticleSystem snowParticles;

        [Header("Time")]
        [SerializeField, Range(0f, 24f)] private float timeOfDay = 12f;
        [SerializeField] private bool animateTime;
        [SerializeField, Min(0f)] private float gameMinutesPerRealSecond = 1f;
        [SerializeField] private Vector3 sunAxis = new Vector3(1f, 0f, 0f);

        [Header("Weather")]
        [SerializeField] private WeatherPreset startingWeather = WeatherPreset.Clear;
        [SerializeField] private bool useLinearFog = true;
        [SerializeField, Min(0f)] private float maxFogDensity = 0.025f;

        public float TimeOfDay => timeOfDay;
        public WeatherPreset CurrentWeather { get; private set; }
        private float weatherSunIntensity = 1f;
        private float baseSunIntensity = 1f;

        private void Start() {
            if (sun != null) baseSunIntensity = sun.intensity;
            ApplyWeather(startingWeather);
            ApplyTimeOfDay(timeOfDay);
        }

        private void Update() {
            if (!animateTime || gameMinutesPerRealSecond <= 0f) return;
            SetTimeOfDay(timeOfDay + gameMinutesPerRealSecond * Time.deltaTime / 60f);
        }

        public void SetTimeOfDay(float hours) {
            timeOfDay = Mathf.Repeat(hours, 24f);
            ApplyTimeOfDay(timeOfDay);
        }

        public void SetTimeAnimation(bool enabled, float gameMinutesPerRealSecondValue = 1f) {
            animateTime = enabled;
            gameMinutesPerRealSecond = Mathf.Max(0f, gameMinutesPerRealSecondValue);
        }

        public void ApplyWeather(WeatherPreset preset) {
            CurrentWeather = preset;
            WeatherVisuals v = GetVisuals(preset);
            RenderSettings.fog = v.fogDensity > 0f;
            RenderSettings.fogMode = useLinearFog ? FogMode.Exponential : FogMode.ExponentialSquared;
            RenderSettings.fogDensity = Mathf.Clamp01(v.fogDensity) * maxFogDensity;
            RenderSettings.fogColor = v.fogColor;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = v.ambientColor * v.ambientMultiplier;
            weatherSunIntensity = v.sunIntensity;
            if (cloudLayer != null) cloudLayer.SetActive(v.cloudiness > 0.05f);
            SetParticleEmission(rainParticles, preset == WeatherPreset.Rain || preset == WeatherPreset.Storm, preset == WeatherPreset.Storm ? 900f : 350f);
            SetParticleEmission(snowParticles, preset == WeatherPreset.Snow, 220f);
            ApplyTimeOfDay(timeOfDay);
            DynamicGI.UpdateEnvironment();
        }

        private void ApplyTimeOfDay(float hours) {
            float daylight = Mathf.Clamp01(Mathf.Sin((hours - 6f) / 12f * Mathf.PI));
            if (sun != null) {
                float angle = (hours / 24f) * 360f - 90f;
                Vector3 axis = sunAxis.sqrMagnitude < 0.001f ? Vector3.right : sunAxis.normalized;
                sun.transform.rotation = Quaternion.AngleAxis(angle, axis);
                sun.intensity = baseSunIntensity * weatherSunIntensity * Mathf.Lerp(0.08f, 1f, daylight);
                sun.color = Color.Lerp(new Color(0.35f, 0.42f, 0.62f), new Color(1f, 0.88f, 0.72f), daylight);
            }
            if (optionalSkybox != null) {
                RenderSettings.skybox = optionalSkybox;
            }
        }

        private static void SetParticleEmission(ParticleSystem system, bool enabled, float rate) {
            if (system == null) return;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = enabled ? rate : 0f;
            if (enabled) { if (!system.isPlaying) system.Play(); }
            else if (system.isPlaying) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private static WeatherVisuals GetVisuals(WeatherPreset preset) {
            WeatherVisuals v = new WeatherVisuals();
            switch (preset) {
                case WeatherPreset.FewClouds:
                    v.cloudiness = 0.3f; v.ambientMultiplier = 0.95f; v.sunIntensity = 0.9f;
                    break;
                case WeatherPreset.Overcast:
                    v.cloudiness = 0.85f; v.ambientMultiplier = 0.75f; v.sunIntensity = 0.45f;
                    v.ambientColor = new Color(0.52f, 0.57f, 0.64f);
                    break;
                case WeatherPreset.Fog:
                    v.fogDensity = 0.75f; v.ambientMultiplier = 0.68f; v.sunIntensity = 0.35f;
                    v.fogColor = new Color(0.72f, 0.77f, 0.81f);
                    break;
                case WeatherPreset.Rain:
                    v.cloudiness = 0.9f; v.precipitation = 0.65f; v.fogDensity = 0.18f;
                    v.ambientMultiplier = 0.62f; v.sunIntensity = 0.28f;
                    v.ambientColor = new Color(0.48f, 0.53f, 0.6f);
                    break;
                case WeatherPreset.Snow:
                    v.cloudiness = 0.75f; v.precipitation = 0.5f; v.fogDensity = 0.22f;
                    v.ambientMultiplier = 0.82f; v.sunIntensity = 0.5f;
                    v.fogColor = new Color(0.82f, 0.86f, 0.9f);
                    break;
                case WeatherPreset.Storm:
                    v.cloudiness = 1f; v.precipitation = 1f; v.fogDensity = 0.3f;
                    v.ambientMultiplier = 0.38f; v.sunIntensity = 0.12f;
                    v.ambientColor = new Color(0.3f, 0.34f, 0.42f);
                    break;
                default:
                    v.cloudiness = 0.08f; v.ambientMultiplier = 1f; v.sunIntensity = 1f;
                    break;
            }
            return v;
        }
    }
}
