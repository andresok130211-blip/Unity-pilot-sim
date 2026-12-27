using UnityEngine;

namespace PilotSimulator.Core
{
    /// <summary>
    /// Initial Unity-side entry point for the Pilot Simulator migration.
    /// This deliberately does not recreate or modify the original Godot systems.
    /// </summary>
    public sealed class SimulatorBootstrap : MonoBehaviour
    {
        [SerializeField] private bool showStartupStatus = true;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;

            if (showStartupStatus)
            {
                Debug.Log("Pilot Simulator Unity workspace initialized. Flight systems are not migrated yet.");
            }
        }
    }
}
