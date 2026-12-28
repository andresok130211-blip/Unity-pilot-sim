using UnityEngine;

namespace PilotSimulator.Environment {
    /// <summary>
    /// Visual-only controller for airport lighting groups.
    /// Assign lights created by the airport scene; this component creates no physics
    /// and does not alter runway contact, aircraft movement or collision behavior.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AirportLightingController : MonoBehaviour {
        [Header("Light groups")]
        [SerializeField] private Light[] runwayEdgeLights;
        [SerializeField] private Light[] runwayCenterlineLights;
        [SerializeField] private Light[] taxiwayLights;
        [SerializeField] private Light[] approachLights;
        [SerializeField] private Light[] apronLights;

        [Header("Automatic night mode")]
        [SerializeField] private bool followEnvironmentTime = true;
        [SerializeField, Range(0f, 24f)] private float manualTimeOfDay = 12f;
        [SerializeField, Range(0f, 24f)] private float nightStartHour = 19f;
        [SerializeField, Range(0f, 24f)] private float nightEndHour = 6f;
        [SerializeField] private bool forceLightsOn;

        [Header("Intensity")]
        [SerializeField, Min(0f)] private float runwayIntensity = 2.2f;
        [SerializeField, Min(0f)] private float taxiwayIntensity = 1.1f;
        [SerializeField, Min(0f)] private float approachIntensity = 2.8f;
        [SerializeField, Min(0f)] private float apronIntensity = 1.5f;

        private WeatherLightingController weather;
        private bool hasApplied;
        private bool lastNightState;

        private void Awake() {
            weather = FindObjectOfType<WeatherLightingController>();
            Apply();
        }

        private void Update() {
            if (followEnvironmentTime && weather != null) Apply();
        }

        public void SetManualTime(float hours) {
            manualTimeOfDay = Mathf.Repeat(hours, 24f);
            Apply();
        }

        public void SetForceLightsOn(bool enabled) {
            forceLightsOn = enabled;
            Apply();
        }

        public void Refresh() {
            Apply();
        }

        private void Apply() {
            float hour = followEnvironmentTime && weather != null
                ? weather.TimeOfDay : manualTimeOfDay;
            bool isNight = forceLightsOn || IsNight(hour);
            if (hasApplied && isNight == lastNightState) return;
            hasApplied = true;
            lastNightState = isNight;
            SetGroup(runwayEdgeLights, isNight, runwayIntensity);
            SetGroup(runwayCenterlineLights, isNight, runwayIntensity);
            SetGroup(taxiwayLights, isNight, taxiwayIntensity);
            SetGroup(approachLights, isNight, approachIntensity);
            SetGroup(apronLights, isNight, apronIntensity);
        }

        private bool IsNight(float hour) {
            if (Mathf.Approximately(nightStartHour, nightEndHour)) return false;
            if (nightStartHour > nightEndHour)
                return hour >= nightStartHour || hour < nightEndHour;
            return hour >= nightStartHour && hour < nightEndHour;
        }

        private static void SetGroup(Light[] lights, bool enabled, float intensity) {
            if (lights == null) return;
            for (int i = 0; i < lights.Length; i++) {
                Light light = lights[i];
                if (light == null) continue;
                light.enabled = enabled;
                light.intensity = intensity;
            }
        }
    }
}