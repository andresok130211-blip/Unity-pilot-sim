using UnityEngine;

namespace PilotSimulator.Flight.Aircraft {
    /// <summary>
    /// Lightweight hangar viewer for aircraft already registered in AircraftCatalog.
    /// It only instantiates and rotates a visual prefab; it never runs flight physics.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AircraftHangarPreview : MonoBehaviour {
        [SerializeField] private AircraftCatalog catalog;
        [SerializeField] private Transform displayAnchor;
        [SerializeField, Min(0f)] private float rotationDegreesPerSecond = 7f;
        [SerializeField] private bool rotateAutomatically = true;
        [SerializeField] private Vector3 modelLocalOffset = Vector3.zero;
        [SerializeField] private Vector3 modelLocalEulerAngles = Vector3.zero;
        [SerializeField] private bool preserveExistingScale = true;

        private GameObject currentInstance;
        private Vector3 initialScale = Vector3.one;

        public AircraftDefinition CurrentAircraft { get; private set; }

        private void Awake() {
            if (displayAnchor == null) displayAnchor = transform;
        }

        private void Update() {
            if (!rotateAutomatically || currentInstance == null || rotationDegreesPerSecond <= 0f) return;
            currentInstance.transform.Rotate(Vector3.up, rotationDegreesPerSecond * Time.deltaTime, Space.Self);
        }

        /// <summary>Selects an aircraft by its stable catalog ID and displays its exterior.</summary>
        public bool ShowAircraft(string aircraftId) {
            if (catalog == null || !catalog.TryGetById(aircraftId, out AircraftDefinition definition)) {
                Debug.LogWarning("Hangar preview could not find aircraft ID: " + aircraftId, this);
                return false;
            }
            return ShowAircraft(definition);
        }

        public bool ShowAircraft(AircraftDefinition definition) {
            if (definition == null || definition.exteriorPrefab == null) {
                Debug.LogWarning("Hangar preview requires an aircraft definition with an exterior prefab.", this);
                return false;
            }

            ClearPreview();
            CurrentAircraft = definition;
            currentInstance = Instantiate(definition.exteriorPrefab, displayAnchor, false);
            currentInstance.name = definition.aircraftId + "_HangarPreview";
            currentInstance.transform.localPosition = modelLocalOffset;
            currentInstance.transform.localRotation = Quaternion.Euler(modelLocalEulerAngles);
            if (preserveExistingScale) initialScale = currentInstance.transform.localScale;
            else currentInstance.transform.localScale = Vector3.one;
            return true;
        }

        public void SetAutomaticRotation(bool enabled) {
            rotateAutomatically = enabled;
        }

        public void SetRotationSpeed(float degreesPerSecond) {
            rotationDegreesPerSecond = Mathf.Max(0f, degreesPerSecond);
        }

        public void ClearPreview() {
            if (currentInstance != null) {
                if (Application.isPlaying) Destroy(currentInstance);
                else DestroyImmediate(currentInstance);
            }
            currentInstance = null;
            CurrentAircraft = null;
        }

        private void OnDestroy() {
            if (currentInstance == null) return;
            if (Application.isPlaying) Destroy(currentInstance);
            else DestroyImmediate(currentInstance);
        }
    }
}
