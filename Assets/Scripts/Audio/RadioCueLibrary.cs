using System;
using System.Collections.Generic;
using UnityEngine;

namespace PilotSimulator.Audio {
    public enum RadioCueId {
        CopilotRotate,
        CopilotOneHundred,
        AtcLanding,
        PilotLanding,
        PilotTaxi,
        PilotTakeoff,
        CopilotPositiveClimb,
        AtcWaitRunway,
        AtcTakeoff,
        AtcGoAround,
        AtcApproach,
        AtcTaxi,
        AtcStop
    }

    [Serializable]
    public sealed class RadioCueEntry {
        public RadioCueId id;
        public string displayName;
        public AudioClip clip;
    }

    [CreateAssetMenu(fileName = "RadioCueLibrary", menuName = "Pilot Simulator/Audio/Radio Cue Library")]
    public sealed class RadioCueLibrary : ScriptableObject {
        [SerializeField] private List<RadioCueEntry> entries = new List<RadioCueEntry>();

        public IReadOnlyList<RadioCueEntry> Entries {
            get { return entries; }
        }

        public bool TryGetClip(RadioCueId id, out AudioClip clip) {
            for (int i = 0; i < entries.Count; i++) {
                RadioCueEntry entry = entries[i];
                if (entry != null && entry.id == id) {
                    clip = entry.clip;
                    return clip != null;
                }
            }

            clip = null;
            return false;
        }

        public void ReplaceEntries(List<RadioCueEntry> newEntries) {
            entries = newEntries ?? new List<RadioCueEntry>();
        }
    }
}
