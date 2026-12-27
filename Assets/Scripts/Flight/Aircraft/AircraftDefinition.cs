using UnityEngine;
namespace PilotSimulator.Flight.Aircraft {
 [CreateAssetMenu(fileName="AircraftDefinition",menuName="Pilot Simulator/Aircraft Definition")]
 public sealed class AircraftDefinition : ScriptableObject {
  [Header("Identity")] public string aircraftId; public string displayName; public string manufacturer;
  [Header("Visual assets")] public GameObject exteriorPrefab; public GameObject cockpitPrefab;
  [Header("Reference data")] [Min(0f)] public float wingspanMeters; [Min(0f)] public float lengthMeters;
  [Min(0f)] public float maximumTakeoffMassKg; [Min(0f)] public float cruiseSpeedMetersPerSecond;
  [Min(0f)] public float serviceCeilingMeters; [TextArea] public string migrationNotes;
 }
}