using System.Collections.Generic;
using UnityEngine;

namespace PilotSimulator.Flight.Aircraft {
    /// <summary>
    /// Ordered aircraft list used by hangar and aircraft-selection UI.
    /// Add AircraftDefinition assets here; this class does not alter flight dynamics.
    /// </summary>
    [CreateAssetMenu(fileName = "AircraftCatalog", menuName = "Pilot Simulator/Aircraft Catalog")]
    public sealed class AircraftCatalog : ScriptableObject {
        [SerializeField] private List<AircraftDefinition> aircraft = new List<AircraftDefinition>();
        public IReadOnlyList<AircraftDefinition> Aircraft => aircraft;

        public bool TryGetById(string id, out AircraftDefinition definition) {
            definition = null;
            if (string.IsNullOrWhiteSpace(id)) return false;
            for (int i = 0; i < aircraft.Count; i++) {
                AircraftDefinition candidate = aircraft[i];
                if (candidate == null || string.IsNullOrWhiteSpace(candidate.aircraftId)) continue;
                if (string.Equals(candidate.aircraftId.Trim(), id.Trim(), System.StringComparison.OrdinalIgnoreCase)) {
                    definition = candidate;
                    return true;
                }
            }
            return false;
        }

        public AircraftDefinition GetAt(int index) {
            if (index < 0 || index >= aircraft.Count) return null;
            return aircraft[index];
        }

        public int CountValidEntries() {
            int count = 0;
            for (int i = 0; i < aircraft.Count; i++) if (aircraft[i] != null) count++;
            return count;
        }

#if UNITY_EDITOR
        private void OnValidate() {
            var ids = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            for (int i = aircraft.Count - 1; i >= 0; i--) {
                AircraftDefinition item = aircraft[i];
                if (item == null || string.IsNullOrWhiteSpace(item.aircraftId)) continue;
                string id = item.aircraftId.Trim();
                if (!ids.Add(id)) Debug.LogWarning("Duplicate aircraft ID in catalog: " + id, this);
            }
        }
#endif
    }
}